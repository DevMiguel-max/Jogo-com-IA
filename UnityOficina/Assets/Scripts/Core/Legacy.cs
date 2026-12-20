using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
using Map = System.Collections.Generic.Dictionary<object, object>;

namespace Oficina
{
    // Leitor limitado aos tipos de dados da versão 0.5.0. Não instancia objetos do arquivo.
    public static class Legacy
    {
        public static State Decode(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length>5000000) return null;
            try
            {
                byte[] raw=Convert.FromBase64String(code);
                if(raw.Length<=38 || raw[32]!=120 || ((raw[32]<<8)+raw[33])%31!=0 || (raw[33]&32)!=0) return null;
                using(var hash=SHA256.Create()){
                    var digest=hash.ComputeHash(raw,32,raw.Length-32);
                    for(int i=0;i<32;i++) if(raw[i]!=digest[i]) return null;
                }
                using(var buffer=new MemoryStream())
                using(var input=new DeflateStream(new MemoryStream(raw,34,raw.Length-38),CompressionMode.Decompress))
                using(var reader=new BinaryReader(buffer))
                {
                    byte[] block=new byte[8192];
                    uint a=1,b=0,checksum=0;
                    int count;
                    while((count=input.Read(block,0,block.Length))>0){
                        if(buffer.Length+count>16000000) return null;
                        buffer.Write(block,0,count);
                        for(int i=0;i<count;i++){ a=(a+block[i])%65521; b=(b+a)%65521; }
                    }
                    for(int i=raw.Length-4;i<raw.Length;i++) checksum=(checksum<<8)|raw[i];
                    if(checksum!=(a|(b<<16))) return null;
                    buffer.Position=0;
                    var map=(Map)Read(reader,0);
                    if(buffer.Position!=buffer.Length || I(map,"version")!=1) return null;
                    return Restore(map);
                }
            }
            catch(Exception){return null;}
        }

        static int Length(BinaryReader r){
            int n=r.ReadInt32();
            if(n<0||n>65536)throw new InvalidDataException();
            return n;
        }
        static object Read(BinaryReader r,int depth)
        {
            if(depth>16)throw new InvalidDataException();
            switch(r.ReadInt32()){
                case 1:return r.ReadInt32()!=0;
                case 2:return r.ReadInt32();
                case 65538:return checked((int)r.ReadInt64());
                case 3:return (double)r.ReadSingle();
                case 65539:return r.ReadDouble();
                case 21: case 4:
                    int bytes=Length(r);
                    var text=new UTF8Encoding(false,true).GetString(r.ReadBytes(bytes));
                    r.BaseStream.Position+=(-bytes)&3;
                    return text;
                case 9:return new V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                case 17:
                    // S R S, S=diag(1,1,-1). Basis é serializada por linhas.
                    var m=new float[9];
                    for(int i=0;i<9;i++)m[i]=r.ReadSingle();
                    double det=m[0]*(m[4]*m[8]-m[7]*m[5])-m[1]*(m[3]*m[8]-m[5]*m[6])+m[2]*(m[3]*m[7]-m[4]*m[6]);
                    if(!(Math.Abs(det-1)<.01))throw new InvalidDataException();
                    double h=Math.Sqrt(m[2]*m[2]+m[8]*m[8]);
                    double yaw=h<1e-6?Math.Atan2(m[6],m[0]):Math.Atan2(-m[2],m[8]);
                    return new V((float)Math.Atan2(m[5],h),(float)yaw,h<1e-6?0:(float)Math.Atan2(m[3],m[4]))*Degrees;
                case 27:
                    int size=Length(r);
                    var map=new Map();
                    for(int i=0;i<size;i++){
                        var key=Read(r,depth+1);
                        if(!(key is string || key is int))throw new InvalidDataException();
                        map.Add(key,Read(r,depth+1));
                    }
                    return map;
                case 28:
                    var list=new List<object>();
                    int len=Length(r);
                    for(int i=0;i<len;i++)list.Add(Read(r,depth+1));
                    return list;
                default:throw new InvalidDataException();
            }
        }

        const float Degrees=(float)(180/Math.PI);
        static V Mirror(object value){var v=(V)value;v.Z=-v.Z;return v;}
        static int I(Map m,string k)=>(int)m[k];
        static double D(Map m,string k,double fallback=0)=>!m.ContainsKey(k)?fallback:m[k] is int i?i:(double)m[k];
        static bool B(Map m,string k)=>m.ContainsKey(k)&&(bool)m[k];
        static List<Stock> Stocks(object value){
            var result=new List<Stock>();
            foreach(var pair in (Map)value)result.Add(new Stock((string)pair.Key,(int)pair.Value));
            return result;
        }
        static Part Piece(int id,Map p)=>new Part{
            Id=id,Item=(string)p["item"],Pos=Mirror(p["pos"]),Rot=(V)p["rot"],Size=(V)p["size"],
            Cost=D(p,"cost"),Kg=D(p,"kg"),Heat=D(p,"heat"),Labor=D(p,"labor"),Quality=I(p,"quality"),Holes=I(p,"holes"),
            Used=Stocks(p["used"]),Repaired=B(p,"repaired"),Sanded=B(p,"liso"),Ground=B(p,"rebarba"),Polished=B(p,"polido"),
            Paint=p.ContainsKey("paint")?(string)p["paint"]:"",On=B(p,"on"),Setting=D(p,"setting",.5),
            Pulse=D(p,"pulse"),Voltage=D(p,"voltage")
        };
        static void Project(Map m,List<Part> parts,List<Link> links){
            foreach(var pair in (Map)m["parts"]) parts.Add(Piece((int)pair.Key,(Map)pair.Value));
            foreach(Map l in (List<object>)m["links"])
                links.Add(new Link{A=I(l,"a"),B=I(l,"b"),Pa=(int)D(l,"pa"),Pb=(int)D(l,"pb"),
                    Cost=D(l,"cost"),Used=Stocks(l["used"]),Type=(string)l["type"]});
        }

        static State Restore(Map m){
            var s=new State{
                Next=I(m,"next"),Cash=I(m,"cash"),Hp=D(m,"hp"),Food=D(m,"food"),Clock=D(m,"clock"),
                Tool=(string)m["tool"],Color=(string)m["color"],Pos=Mirror(m["pos"]),Yaw=-(float)D(m,"yaw")*Degrees,
                Pitch=-(float)D(m,"pitch")*Degrees,Sensitivity=(float)(D(m,"sens")/.004),Stick=(float)D(m,"radius"),
                Third=B(m,"view"),Intro=B(m,"intro"),Music=B(m,"music"),Shadows=B(m,"shadow"),
                Bag=Stocks(m["bag"]),Storage=Stocks(m["storage"]),Wear=Stocks(m["wear"])
            };
            foreach(string item in (List<object>)m["gear"])s.Gear.Add(item);
            foreach(string job in (List<object>)m["jobs"]){
                var mission=Story.All.Find(x=>x.Person==job);
                if(mission==null)return null;
                s.Jobs.Add(mission.Id);
            }
            Project(m,s.Parts,s.Links);
            if(m.ContainsKey("offcuts"))foreach(Map p in (List<object>)m["offcuts"])s.Offcuts.Add(Piece(0,p));
            foreach(var pair in (Map)m["plans"]){
                var data=(Map)pair.Value;
                var plan=new Plan{Name=(string)pair.Key,Needs=Stocks(data["needs"])};
                Project(data,plan.Parts,plan.Links);
                s.Plans.Add(plan);
            }
            return s;
        }
    }
}
