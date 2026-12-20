using System.Collections.Generic;
using UnityEngine;

namespace Oficina
{
    // Escala didática das peças. A origem local do suporte fica no centro
    // da caixa e as cotas de fabricação dos detalhes estão em milímetros.
    public static class Modules
    {
        const string Steel="c4cbd0",Gold="e0aa40",Black="151f29",Red="c4271e",Ivory="fff6df";
        static readonly Dictionary<string,Mesh> Shells=new Dictionary<string,Mesh>();
        static readonly Dictionary<string,string> Legends=new Dictionary<string,string>
        {
            ["LED"]="LED    2 V",["LED azul"]="LED   3,2 V",["LED verde"]="LED   2,2 V",
            ["Bateria"]="4 × AA   6 V",["Interruptor"]="I   /   O",["Motor"]="M   6 V",
            ["Resistor"]="220 Ω",["Resistor 470 Ω"]="470 Ω",["Resistor 1 kΩ"]="1 kΩ",
            ["Diodo"]="1N4007",["Fusível"]="250 mA",["Reostato"]="B1K",
            ["Capacitor"]="1000 µF 16 V",["Buzzer"]="6 V CC",["Lâmpada"]="6 V   0,6 W",
            ["LDR"]="GL5528",["Botão"]="NA",["Placa"]="PCB",["Conector"]="PONTE"
        };

        static Vector3 Mm(float x,float y,float z)=>new Vector3(x*.001f,y*.001f,z*.001f);
        static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString("#"+hex,out var c);
            return c;
        }

        // Malha compartilhada por tipo de módulo. As faces são planas, com
        // cores de vértice e normais individuais nas arestas mais acentuadas.
        sealed class Shape
        {
            readonly List<Vector3> points=new List<Vector3>();
            readonly List<Color32> colors=new List<Color32>();
            readonly List<int> indices=new List<int>();

            void Face(Color color,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
            {
                int i=points.Count;
                points.Add(a); points.Add(b); points.Add(c); points.Add(d);
                for (int j=0;j<4;j++) colors.Add(color);
                indices.Add(i); indices.Add(i+1); indices.Add(i+2);
                indices.Add(i); indices.Add(i+2); indices.Add(i+3);
            }

            public void Box(float x,float y,float z,float w,float h,float d,string hex,float yaw=0)
            {
                var color=Tint(hex);
                var center=Mm(x,y,z);
                var q=Quaternion.Euler(0,yaw,0);
                var a=q*Mm(w/2,0,0);
                var b=q*Mm(0,h/2,0);
                var c=q*Mm(0,0,d/2);
                for (int sign=-1;sign<=1;sign+=2)
                {
                    void Side(Vector3 u,Vector3 v,Vector3 n)
                    {
                        var p=center+n*sign;
                        u*=sign;
                        Face(color,p-u-v,p+u-v,p+u+v,p-u+v);
                    }
                    Side(a,b,c); Side(b,c,a); Side(c,a,b);
                }
            }

            public void Cyl(float x,float y,float z,float diameter,float height,string hex,char axis='Y')
            {
                var color=Tint(hex);
                var center=Mm(x,y,z);
                var q=axis=='X'? Quaternion.Euler(0,0,-90) :
                      axis=='Z'? Quaternion.Euler(90,0,0) : Quaternion.identity;
                var up=q*Mm(0,height/2,0);
                int sides=diameter<15?8:16;
                var v=q*Mm(diameter/2,0,0);
                for(int j=1;j<=sides;j++)
                {
                    float angle=j*Mathf.PI*2/sides;
                    var t=q*Mm(diameter/2*Mathf.Cos(angle),0,diameter/2*Mathf.Sin(angle));
                    Face(color,center+v-up,center+v+up,center+t+up,center+t-up);
                    int i=points.Count;
                    points.Add(center+up); points.Add(center+t+up); points.Add(center+v+up);
                    points.Add(center-up); points.Add(center+v-up); points.Add(center+t-up);
                    for(int k=0;k<6;k++) {colors.Add(color); indices.Add(i+k);}
                    v=t;
                }
            }

            public Mesh Bake(string name)
            {
                var mesh=new Mesh {name=name};
                mesh.SetVertices(points);
                mesh.SetColors(colors);
                mesh.SetTriangles(indices,0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        static Mesh Body(string item)
        {
            if(Shells.TryGetValue(item,out var cached) && cached) return cached;
            var g=new Shape();
            g.Box(0,1,-88,207,2,36,"112327");
            bool polar=Circuit.IsLed(item)||item=="Capacitor"||item=="Bateria"||item=="Buzzer"||item=="Motor";
            for(int sign=-1;sign<=1;sign+=2)
            {
                int x=sign*115;
                g.Cyl(x,14,0,46,28,sign<0?"ed3923":Black);
                g.Cyl(x,28,0,28,5,Steel);
                g.Cyl(x,31,0,13,2,Black);
                if(polar)
                {
                    g.Box(x,2,-40,24,3,6,Ivory);
                    if(sign<0)g.Box(x,2,-40,6,3,24,Ivory);
                }
                g.Box(sign*61,1,0,96,2,10,"ad753e");
                if(Circuit.IsLed(item)||item=="Fusível"||item=="Capacitor")
                    g.Cyl(16*sign,17,0,6,32,Steel);
            }
            if(Circuit.IsResistor(item)||item=="Diodo")
            {
                bool diode=item=="Diodo";
                g.Cyl(0,30,0,7,222,Steel,'X');
                g.Cyl(0,30,0,diode?48:58,143,diode?Black:"e4bf89",'X');
                if(diode)g.Cyl(52,30,0,50,14,"dedfe3",'X');
                else
                {
                    string[] colors=item=="Resistor"?new[]{Red,Red,"6d3119",Gold} :
                        item=="Resistor 470 Ω"?new[]{"f6c619","932986","6d3119",Gold} :
                        new[]{"6d3119",Black,Red,Gold};
                    int[] positions={-51,-24,3,50};
                    for(int i=0;i<4;i++) g.Cyl(positions[i],30,0,60,13,colors[i],'X');
                }
            }
            else if(Circuit.IsLed(item))
            {
                g.Cyl(0,32,0,83,9,LedColor(item));
                g.Box(37,32,0,10,10,41,Black);
                g.Cyl(0,50,0,29,36,Steel);
            }
            else switch(item)
            {
                case "Bateria":
                    g.Box(0,5,5,164,9,135,Black);
                    for(int i=0;i<4;i++)
                    {
                        float x=i*39-58.5f;
                        int sign=i%2==0?1:-1;
                        g.Cyl(x,26,5,36,118,"33424d",'Z');
                        g.Cyl(x,26,5+sign*44,37,31,"da823e",'Z');
                        g.Cyl(x,26,5+sign*61,14,6,Steel,'Z');
                    }
                    break;
                case "Fusível":
                    g.Cyl(0,59,0,83,23,"f5bb17",'Z');
                    break;
                case "LDR":
                    g.Cyl(0,16,0,102,27,"a85332");
                    g.Cyl(0,30,0,97,3,"eace98");
                    for(int i=0;i<5;i++)
                    {
                        int z=i*14-28;
                        g.Box(0,33,z,61,2,5,"a62f16");
                        if(i<4) g.Box(i%2==0?28:-28,33,z+7,5,2,10,"a62f16");
                    }
                    break;
                case "Reostato":
                    for(int i=-1;i<=1;i++) g.Box(i*25,7,-48,10,7,33,Steel);
                    g.Cyl(0,17,0,110,30,Steel); g.Cyl(0,50,0,80,38,Black);
                    break;
                case "Capacitor":
                    g.Cyl(0,68,0,81,106,"194778");
                    g.Box(35,68,0,12,105,34,"e2ecd7");
                    for(int y=40;y<=94;y+=27) g.Box(42,y,0,2,5,18,Black);
                    g.Cyl(0,122,0,71,3,Steel);
                    for(int a=-45;a<=45;a+=90)g.Box(0,124,0,4,1,61,"58646c",a);
                    break;
                case "Lâmpada":
                    g.Cyl(0,13,0,98,22,Ivory); g.Cyl(0,36,0,65,29,Black);
                    for(int i=26;i<=44;i+=9) g.Cyl(0,i,0,68,6,Steel);
                    for(int i=-1;i<=1;i+=2)g.Box(18*i,64,0,4,44,4,Steel);
                    break;
                case "Buzzer":
                    g.Cyl(0,34,0,115,66,Black);
                    g.Cyl(0,68,0,35,3,"4d5658"); g.Cyl(0,70,0,26,2,"040509");
                    g.Box(-36,68,0,20,2,5,Ivory); g.Box(-36,68,0,5,2,20,Ivory);
                    break;
                case "Interruptor": g.Box(0,14,0,107,24,134,Black); break;
                case "Botão":
                    g.Box(0,18,0,101,32,101,Black); g.Box(0,36,0,93,6,93,Steel);
                    break;
                case "Motor":
                    g.Cyl(0,23,0,128,40,Steel);
                    g.Cyl(0,45,0,95,8,"293c46"); g.Cyl(0,56,0,20,19,Gold);
                    break;
                case "Conector":
                    g.Box(0,19,0,153,34,91,"2675a7");
                    for(int i=-1;i<=1;i+=2)
                    {
                        g.Cyl(i*37,38,0,45,8,Steel);
                        g.Box(i*37,43,0,34,2,7,Black,23);
                    }
                    break;
                case "Placa":
                    for(int i=-1;i<=1;i+=2)
                    {
                        g.Box(0,3,43*i,159,4,18,Black);
                        for(int j=-3;j<=3;j++) g.Box(j*23,6,43*i,9,6,9,Gold);
                    }
                    for(int x=-65;x<=65;x+=65)g.Box(x,2,0,8,2,88,Gold);
                    break;
            }
            return Shells[item]=g.Bake(item);
        }

        static string LedColor(string item) => item=="LED azul"?"2489ff":item=="LED verde"?"32d752":"ffbb0b";

        static Material shell;
        static MaterialPropertyBlock light;
        public static void Build(Transform parent,Part p,Reading reading)
        {
            if(!Legends.ContainsKey(p.Item)) return;
            if(!shell) shell=new Material(Resources.Load<Shader>("Workshop")){enableInstancing=true};
            var m=Art.Visual(parent,"Modulo",new Vector3(0,p.Size.Y*.5f,0),Vector3.one,Body(p.Item),shell).transform;
            var tag=Art.Sign(m,Legends[p.Item],Mm(0,4,-88),0,.019f);
            tag.name="Tag";
            tag.transform.localRotation=Quaternion.Euler(90,0,0);
            GameObject part=null;
            switch(p.Item)
            {
                case "Motor":
                    part=Art.Box(m,Mm(0,72,0),Mm(177,8,27),"ff9425");
                    Art.Cylinder(m,Mm(0,72,0),Mm(32,19,32),Steel);
                    break;
                case "Botão": part=Art.Cylinder(m,Mm(0,57,0),Mm(60,37,60),Red); break;
                case "Interruptor": part=Art.Box(m,Mm(0,41,0),Mm(90,32,113),"32724c"); break;
                case "Reostato": part=Art.Box(m,Mm(0,71,0),Mm(7,4,33),Ivory); break;
                case "Lâmpada":
                    Art.Ball(m,Mm(0,87,0),Mm(107,112,107),"94d9e0");
                    part=Art.Box(m,Mm(0,86,0),Mm(42,6,7),"ffb24a");
                    break;
                default:
                    if(Circuit.IsLed(p.Item)) part=Art.Ball(m,Mm(0,60,0),Mm(80,82,80),LedColor(p.Item));
                    break;
            }
            if(part)part.name="Indicador";
            Update(parent,p,reading,0);
        }

        public static void Update(Transform parent,Part p,Reading reading,float dt)
        {
            var m=parent.Find("Modulo");
            if(!m)return;
            var t=m.Find("Indicador");
            var id=p.Item;
            if(id=="Motor"){
                if(reading.Active)t.Rotate(Vector3.up,dt*750*Mathf.Clamp01((float)reading.V/6));
            }
            else if(id=="Botão")t.localPosition=Mm(0,p.On?40:57,0);
            else if(id=="Interruptor")t.localRotation=Quaternion.Euler(p.On?17:-17,0,0);
            else if(id=="Reostato"){
                t.localRotation=Quaternion.Euler(0,Mathf.Lerp(-135,135,(float)p.Setting),0);
                t.localPosition=Mm(0,71,0)+t.localRotation*Mm(0,0,18);
            }
            else if(Circuit.IsLed(id)||id=="Lâmpada"){
                bool bulb=id=="Lâmpada";
                var color=Tint(bulb?"ffcd60":LedColor(id));
                float power=reading.Active?Mathf.Clamp01((float)(bulb?reading.V/6:reading.Ma/20)):0;
                if(light==null)light=new MaterialPropertyBlock();
                light.SetColor("_Color",color*(.3f+power));
                light.SetColor("_EmissionColor",color*Mathf.Sqrt(power)*1.6f);
                t.GetComponent<Renderer>().sharedMaterial.EnableKeyword("_EMISSION");
                t.GetComponent<Renderer>().SetPropertyBlock(light);
            }
            else if(id=="Buzzer"||id=="LDR"||id=="Capacitor"){
                var label=m.Find("Tag").GetComponent<TextMesh>();
                string text=id=="Buzzer"?(reading.Active?"SOM  6 V":"6 V CC"):
                     id=="LDR"?$"GL5528  {p.Setting:P0}":$"1000 µF {p.Voltage:0.0} V";
                if(label.text!=text)label.text=text;
            }
        }
    }
}
