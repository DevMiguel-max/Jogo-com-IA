using System;
using System.Collections.Generic;

namespace Oficina
{
    [Serializable]
    public struct V
    {
        public float X,Y,Z;
        public V(float x,float y,float z) { X=x; Y=y; Z=z; }
        public static V operator +(V a,V b)=>new V(a.X+b.X,a.Y+b.Y,a.Z+b.Z);
        public static V operator -(V a,V b)=>new V(a.X-b.X,a.Y-b.Y,a.Z-b.Z);
        public static V operator -(V a)=>a*(-1f);
        public static V operator *(V a,float k)=>new V(a.X*k,a.Y*k,a.Z*k);
        public float Length=>(float)Math.Sqrt(X*X+Y*Y+Z*Z);
        public float Dot(V b)=>X*b.X+Y*b.Y+Z*b.Z;
        // Euler intrínseco na ordem usada por Quaternion.Euler da Unity.
        V Turn(int axis,float angle)
        {
            double a=angle*Math.PI/180;
            float c=(float)Math.Cos(a),s=(float)Math.Sin(a);
            if(axis==0)return new V(X,c*Y-s*Z,s*Y+c*Z);
            if(axis==1)return new V(c*X+s*Z,Y,c*Z-s*X);
            return new V(c*X-s*Y,s*X+c*Y,Z);
        }
        public V Rot(V e)=>Turn(2,e.Z).Turn(0,e.X).Turn(1,e.Y);
        public V Inv(V e)=>Turn(1,-e.Y).Turn(0,-e.X).Turn(2,-e.Z);
    }
    [Serializable] public class Stock
    {
        public string Item; public int Count;
        public Stock(){}
        public Stock(string item,int count){Item=item;Count=count;}
    }
    [Serializable] public class Part
    {
        public int Id; public string Item="",Paint="";
        public V Pos,Rot,Size;
        public double Cost,Kg,Labor,Heat,Setting=.5,Voltage,Pulse;
        public int Quality,Holes;
        public bool On,Repaired,Sanded,Ground,Polished;
        public List<Stock> Used=new List<Stock>();
        public Part Copy(){var p=(Part)MemberwiseClone(); p.Used=Used.ConvertAll(x=>new Stock(x.Item,x.Count));return p;}
    }
    [Serializable] public class Link
    {
        public int A,B,Pa,Pb; public string Type="";
        public double Cost;
        public List<Stock> Used=new List<Stock>();
        public Link Copy(){var p=(Link)MemberwiseClone(); p.Used=Used.ConvertAll(x=>new Stock(x.Item,x.Count));return p;}
    }
    [Serializable] public class Plan
    {
        public string Name="";
        public List<Part> Parts=new List<Part>();
        public List<Link> Links=new List<Link>();
        public List<Stock> Needs=new List<Stock>();
    }
    [Serializable] public class State
    {
        public int Version=1,Next=1,Cash=2800,Ending;
        public List<Part> Parts=new List<Part>(),Offcuts=new List<Part>();
        public List<Link> Links=new List<Link>();
        public List<Stock> Bag=new List<Stock>(),Storage=new List<Stock>(),Wear=new List<Stock>();
        public List<Plan> Plans=new List<Plan>();
        public List<string> Gear=new List<string>(),Jobs=new List<string>(),Done=new List<string>();
        public double Hp=100,Food=92,Clock=510;
        public string Tool="Trena",Color="227d88",Tracked="";
        public V Pos=new V(1,.05f,-2.1f);
        public float Yaw,Pitch=17.8f,Sensitivity=1,Stick=76;
        public bool Intro,Third,Music=true,Shadows,LeftHanded,LargeText,HighContrast,Inverted,Sound=true,ReducedMotion;
        public string[] Shortcuts={"Trena","Serrote","Furadeira","Chave"};
        public Building Grid=new Building();

        public Part Find(int id)=>Parts.Find(p=>p.Id==id);
        public List<Part> Group(int id)
        {
            var result=new List<Part>();
            var first=Find(id);
            if(first==null)return result;
            var seen=new HashSet<int>{id};
            result.Add(first);
            for(int i=0;i<result.Count;i++)
            {
                int k=result[i].Id;
                foreach(var l in Links)
                {
                    int j=l.A==k?l.B:l.B==k?l.A:0;
                    if(j>0 && seen.Add(j)){var p=Find(j);if(p!=null)result.Add(p);}
                }
            }
            return result;
        }
        public int Count(string item)=>Amount(Bag,item);
        public bool Take(string item,int quantity=1)
        {
            if(quantity<0||Count(item)<quantity)return false;
            Add(Bag,item,-quantity);return true;
        }
        public void Give(string item,int quantity=1)=>Add(Bag,item,quantity);
        public static int Amount(List<Stock> list,string item)=>list.Find(x=>x.Item==item)?.Count??0;
        public static void Add(List<Stock> list,string item,int count)
        {
            var row=list.Find(x=>x.Item==item);
            int n=checked((row?.Count??0)+count);
            if(n<0) throw new InvalidOperationException("Quantidade insuficiente de "+item);
            if(row!=null)row.Count=n;
            else if(n>0)list.Add(new Stock(item,n));
        }
    }
}
