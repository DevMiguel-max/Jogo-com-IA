using System.Collections.Generic;
using UnityEngine;
namespace Oficina
{
    public partial class Game
    {
        Dictionary<int,Reading> readings = new Dictionary<int,Reading>();
        readonly Dictionary<int,Transform> bodies = new Dictionary<int,Transform>();
        double stepSeconds;
        static Mesh pipeMesh;

        // Cilindro oco de diâmetro unitário ao longo de X, com parede de 5% do diâmetro.
        static Mesh PipeMesh()
        {
            if(pipeMesh) return pipeMesh;
            const int count=20;
            var vertices=new List<Vector3>();
            var indices=new List<int>();
            for(int k=0;k<4;k++)
            {
                int start=vertices.Count;
                for(int j=0;j<count;j++)
                {
                    float a=j*Mathf.PI*2/count;
                    var radial=new Vector3(0,Mathf.Cos(a),Mathf.Sin(a));
                    Vector3 End(int ring)
                    {
                        float x=ring==0||ring==3?-.5f:.5f;
                        return Vector3.right*x+radial*(ring<2?.5f:.45f);
                    }
                    vertices.Add(End(k));
                    vertices.Add(End((k+1)%4));
                    int i=start+2*j,t=start+2*((j+1)%count);
                    indices.AddRange(new[]{i,t,i+1,t,t+1,i+1});
                }
            }
            pipeMesh=new Mesh{name="Tubo de aço"};
            pipeMesh.SetVertices(vertices); pipeMesh.SetTriangles(indices,0);
            pipeMesh.RecalculateNormals();
            return pipeMesh;
        }

        static void Cord(Transform parent, Vector3[] points, string hex, float diameter)
        {
            var c=Art.Node(parent,"Condutor",Vector3.zero).AddComponent<LineRenderer>();
            c.useWorldSpace=false;
            c.sharedMaterial=Art.Paint(hex);
            c.startWidth=c.endWidth=diameter;
            c.generateLightingData=true;
            c.numCornerVertices=2;
            c.positionCount=points.Length;
            c.SetPositions(points);
        }

        void ShowLink(Link l)
        {
            if(!bodies.TryGetValue(l.A,out var t)||!bodies.ContainsKey(l.B))return;
            var a=s.Find(l.A);var b=s.Find(l.B);
            if(l.Type=="Fio")
            {
                var start=t.InverseTransformPoint(Workshop.Terminal(a,l.Pa).U());
                var end=t.InverseTransformPoint(Workshop.Terminal(b,l.Pb).U());
                bool hot=a.Item=="Bateria"&&l.Pa==0||b.Item=="Bateria"&&l.Pb==0;
                bool cold=a.Item=="Bateria"&&l.Pa==1||b.Item=="Bateria"&&l.Pb==1;
                var offset=Vector3.up*Mathf.Clamp((end-start).magnitude*.3f,.065f,.17f);
                if(Mathf.Abs(end.x-start.x)>.28f)offset.z=cold?-.31f:.22f;
                var points=new Vector3[17];
                for(int i=0;i<=16;i++){
                    float x=i/16f;
                    points[i]=Vector3.Lerp(start,end,x*x*(3-2*x))+offset*(3*x*(1-x));
                }
                Cord(t,points,hot?"dc3125":cold?"161e25":"ffb026",.011f);
                return;
            }
            var half=a.Size.U()*.5f;
            var local=t.InverseTransformPoint(b.Pos.U());
            var contact=Vector3.Min(half,Vector3.Max(-half,local));
            Art.Cylinder(t,contact,new Vector3(.044f,.041f,.044f),l.Type=="Solda"?"c2975b":"4d575b");
        }

        static string PartFinish(Part p) => p.Heat>45?"ef6134":
            !string.IsNullOrEmpty(p.Paint)?p.Paint:p.Polished?"d4e4ed":
            p.Sanded?"f0c18b":Catalog.Items[p.Item].Color;

        static void ShapePart(Transform t,Part p)
        {
            var d=p.Size.U();
            string color=PartFinish(p);
            switch(Catalog.Items[p.Item].Shape)
            {
                case "cyl": Art.Cylinder(t,Vector3.zero,d,color);break;
                case "rod": Art.Visual(t,"Tubo",Vector3.zero,d,PipeMesh(),Art.Paint(color));break;
                default: Art.Box(t,Vector3.zero,d,color);break;
            }
            for(int i=0;i<p.Holes;i++)
                Art.Cylinder(t,new Vector3((i-2)*d.x/6,d.y/2,0),new Vector3(.023f,.003f,.023f),"221f20");
            if(p.Item=="Engrenagem")
                for(int i=0;i<12;i++){
                    var q=Quaternion.Euler(0,i*30,0);
                    Art.Box(t,q*Vector3.right*.09f,new Vector3(.03f,.07f,.027f),color).transform.localRotation=q;
                }
            if(p.Item=="Mola"){
                t.GetChild(0).gameObject.SetActive(false);
                var points=new Vector3[97];
                for(int i=0;i<=96;i++)
                    points[i]=new Vector3(Mathf.Sin(i*Mathf.PI/8)*.08f,(i/96f-.5f)*.08f,Mathf.Cos(i*Mathf.PI/8)*.08f);
                Cord(t,points,color,.009f);
            }
            if(p.Item=="Dobradiça")
                Art.Box(t,Vector3.up*.048f,new Vector3(.19f,.02f,.06f),"d1a24d");
            if(p.Item=="Banco")
                foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})
                    Art.Box(t,new Vector3(x*.18f,-.04f,z*.11f),new Vector3(.05f,.05f,.05f),"76472d");
            if(p.Item=="Rádio")
                Art.Box(t,new Vector3(0,.025f,-.11f),new Vector3(.28f,.09f,.01f),p.Repaired?"63d193":"223639");
            if(Catalog.Items[p.Item].Kind=="Consertos")
                Art.Sign(t,p.Repaired?"OK":"!",new Vector3(0,.01f,-d.z/2-.012f),0,.056f);
        }

        void Refresh()
        {
            foreach(var t in bodies.Values)if(t){t.gameObject.SetActive(false);Destroy(t.gameObject);}
            bodies.Clear();
            stepSeconds=0;
            readings=Circuit.Evaluate(s);
            foreach(var p in s.Parts){
                var obj=Art.Body(null,p.Pos.U(),p.Size.U(),p.Item);
                obj.layer=8;
                obj.GetComponent<Interact>().Id=p.Id;
                var t=obj.transform;
                bodies[p.Id]=t;
                t.rotation=Quaternion.Euler(p.Rot.U());
                ShapePart(t,p);
                if(Circuit.IsModule(p.Item)){
                    readings.TryGetValue(p.Id,out var r);
                    Modules.Build(t,p,r);
                }
            }
            foreach(var l in s.Links) ShowLink(l);
            Physics.SyncTransforms();
        }

        void ReadMeters()
        {
            readings=Circuit.Evaluate(s);
            foreach(var p in s.Parts)
                if(Circuit.IsModule(p.Item)&&bodies.TryGetValue(p.Id,out var t)){
                    readings.TryGetValue(p.Id,out var r);
                    Modules.Update(t,p,r,0);
                }
        }

        void TickParts(float dt)
        {
            bool dynamicCircuit=false;
            foreach(var p in s.Parts){
                if(p.Item=="Capacitor"||p.Item=="Botão"&&p.On)dynamicCircuit=true;
                if(p.Heat<=0)continue;
                double old=p.Heat;
                p.Heat=System.Math.Max(0,p.Heat-3*dt);
                if(old>45&&p.Heat<=45&&bodies.TryGetValue(p.Id,out var body))
                    body.GetChild(0).GetComponent<Renderer>().sharedMaterial=Art.Paint(PartFinish(p));
            }
            bool update=false;
            if(dynamicCircuit){
                stepSeconds+=Mathf.Min(dt,.25f);
                while(stepSeconds>=Circuit.Step){
                    stepSeconds-=Circuit.Step;
                    readings=Circuit.Evaluate(s,true);
                    update=true;
                }
            } else stepSeconds=0;
            foreach(var p in s.Parts)
                if((p.Item=="Motor"||update&&Circuit.IsModule(p.Item))&&bodies.TryGetValue(p.Id,out var t)){
                    readings.TryGetValue(p.Id,out var r);
                    Modules.Update(t,p,r,dt);
                }
        }
    }
}
