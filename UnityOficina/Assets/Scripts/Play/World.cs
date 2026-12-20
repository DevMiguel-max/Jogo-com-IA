using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Oficina
{
    public partial class Game
    {
        Neighborhood neighborhood;
        public string Weather => neighborhood?.Weather ?? "Sol";

        void BuildWorld()
        {
            if (neighborhood != null) return;
            neighborhood = new Neighborhood();
            neighborhood.Build();
            BuildBuilding(neighborhood.Root);
            OnBuildingChanged();
        }

        void TickWorld(float dt) => neighborhood?.Tick(s, cam, dt);
        void OnBuildingChanged() => neighborhood?.Tick(s, cam, 0f, true);

        public static GameObject Tool(Transform parent, string name)
            => Neighborhood.MakeTool(parent, name, true);
    }

    // As unidades são metros. A rua fica ao sul, na direção -Z.
    sealed class Neighborhood
    {
        public readonly Transform Root = new GameObject("Oficina 07 • Vale").transform;
        Transform fixedSet;
        readonly Dictionary<string, GameObject> tools = new Dictionary<string, GameObject>();
        readonly Dictionary<string, GameObject> memories = new Dictionary<string, GameObject>();
        readonly GameObject[] endings = new GameObject[4];
        readonly List<Fixture> lamps = new List<Fixture>();
        readonly List<Neighbor> residents = new List<Neighbor>();
        Light sun;
        ParticleSystem rain;
        float elapsed, refresh;
        public string Weather { get; private set; } = "Sol";

        const string Wood = "cf8953", Ink = "213f49", Wall = "e6dfc9", Teal = "336364";
        static Vector3 P(float x, float y, float z) => new Vector3(x,y,z);
        static Transform Group(Transform parent, string name, Vector3 position)
        {
            Transform t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = position;
            return t;
        }
        // Um modelo e um colisor são irmãos. Escalar a arte não altera o alcance da ação.
        GameObject ObjectAt(string path, Vector3 ground, Vector3 size, string action = "", float yaw = 0, float scale = 1)
        {
            var collider = Art.Body(fixedSet, ground + Vector3.up * (size.y / 2), size, action);
            collider.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            return Art.Model(fixedSet, path, ground, yaw, scale);
        }
        GameObject Furniture(string asset, Vector3 ground, Vector3 size, string act = "", float yaw = 0)
            => ObjectAt("moveis/" + asset, ground, size, act, yaw);
        void Block(Vector3 at, Vector3 size, string color, string act = "")
            => Art.Box(fixedSet, at, size, color, act);
        void Trim(Vector3 at, Vector3 size, string color)
            => Art.Box(fixedSet, at, size, color);
        void Sign(string text, Vector3 at, float yaw = 0, float height = .15f)
            => Art.Sign(fixedSet, text, at, yaw, height);

        public void Build()
        {
            fixedSet = Group(Root,"Cenário fixo",Vector3.zero);
            Block(P(0,-.17f,0), P(180,.3f,180), "72975c");
            House();
            Workshop();
            Rooms();
            Garage();
            Street();
            Garden();
            // Agrupar antes de instalar atores, luzes, lembranças e comandos móveis.
            Batch();
            Reminders();
            Sky();
        }

        void Section(Vector3 at, float width, bool alongX, bool window = false, bool door = false)
        {
            var footprint = alongX ? P(width,0,.16f) : P(.16f,0,width);
            Block(at + Vector3.up*3.09f, footprint+Vector3.up*.9f, Wall);
            if (door) return;
            Block(at+Vector3.up*.61f, footprint+Vector3.up*1.22f, Teal);
            if (!window)
            {
                Block(at+Vector3.up*1.93f, footprint+Vector3.up*1.42f, Wall);
                return;
            }
            Block(at+Vector3.up*1.93f,alongX ? P(width,1.42f,.025f) : P(.025f,1.42f,width),"94d9e0");
            for (int i=-1;i<=1;i++)
                Block(at + footprint*(i*.48f)+Vector3.up*1.93f, P(.17f,1.42f,.17f),"29464b");
            Trim(at + Vector3.up*1.94f, footprint + Vector3.up*.055f, Ink);
        }

        void House()
        {
            Block(P(-3,-.1f,0),P(20,.2f,12),"a09f94");
            Trim(P(-9,.002f,4),P(7.95f,.004f,3.9f),"aa8762");
            foreach (var z in new[]{-6,6})
            {
                Section(P(-9,0,z),8,true,true);
                Section(P(-1,0,z),4,true,true);
                Section(P(5,0,z),4,true,true);
                Section(P(-4,0,z),2,true,false,true);
                Section(P(2,0,z),2,true,false,true);
            }
            foreach (int x in new[]{-13,-3,7})
            {
                Section(P(x,0,3.5f),5,false,x==7);
                Section(P(x,0,-3.5f),5,false,x==7);
                Section(P(x,0,0),2,false,false,x==-3);
            }
            foreach (int z in new[]{-2,2}) Section(P(-9,0,z),8,true);
            Block(P(-3,3.65f,0),P(20.6f,.24f,12.6f),"334749");
            for (int x=-12;x<7;x+=3) Trim(P(x,3.4f,0),P(.19f,.23f,12),"8b5132");
            Trim(P(-3,3.53f,-6.25f),P(20.55f,.2f,.16f),"ca602d");
            foreach (int x in new[]{-4,2})
            {
                Trim(P(x,3.29f,-6.58f),P(2.68f,.12f,1.24f), Ink);
                Trim(P(x,3.22f,-7.18f),P(2.68f,.16f,.07f),"f5b243");
                Trim(P(x,2.94f,-6.1f),P(2.31f,.52f,.12f),Ink);
                Sign(x==2 ? "OFICINA   07" : "CASA", P(x,2.95f,-6.18f),0,.22f);
                foreach(int side in new[]{-1,1}) Block(P(x+side*1.07f,1.36f,-6.16f),P(.14f,2.72f,.19f),Wood);
                Art.Model(fixedSet,"bairro/path-stones-long",P(x,-.017f,-6.54f),-90,4.6f);
                Art.Model(fixedSet,"bairro/path-stones-long",P(x,-.017f,6.98f),0,5);
            }
            Sign("RUA   /   LOJA",P(2,2.95f,-5.89f),180,.19f);
            Sign("CASA",P(-2.9f,2.94f,0),-90,.23f);
            Sign("QUARTO",P(-6,2.25f,4.65f),-90);
            Sign("DEPÓSITO",P(-6,2.25f,0),-90);
            Sign("COZINHA",P(-6,2.25f,-4.7f),-90);
        }

        static readonly Dictionary<string,(string path,float rack,float hand)> equipment =
            new Dictionary<string,(string,float,float)> {
                {"Pincel",("paint_brush",1.67f,1.08f)}, {"Martelo",("wooden_hammer_01",1.58f,1.05f)},
                {"Martelo de chapa",("cross_pein_hammer",1.51f,1.03f)}, {"Serrote",("handsaw_wood",.92f,.72f)},
                {"Arco de serra",("rusted_hacksaw",1.1f,.86f)}, {"Furadeira",("drill_01",1.93f,1.48f)},
                {"Chave",("flathead_screwdriver",1.73f,1.04f)}, {"Chave de boca",("combination_wrench",1.38f,.93f)},
                {"Alicate",("pliers",2.07f,1.47f)}, {"Trena",("measuring_tape_01",2.6f,1.5f)},
                {"Multímetro",("retro_multimeter",1.25f,.82f)}, {"Soldador",("propane_torch_02",1.2f,.75f)},
                {"Prensa",("bench_vice_01",.95f,.65f)}, {"Cortadora",("bolt_cutters_01",.59f,.47f)}
            };

        public static GameObject MakeTool(Transform parent,string name,bool hand)
        {
            var t=Group(parent,name,Vector3.zero);
            if (equipment.TryGetValue(name,out var spec))
            {
                var model=Art.Model(t,"ferramentas/"+spec.path,Vector3.zero,0,hand?spec.hand:spec.rack).transform;
                if (hand)
                {
                    if (name=="Serrote" || name=="Arco de serra") model.localPosition=Vector3.forward*.16f;
                    else if (name=="Multímetro") model.localRotation=Quaternion.Euler(14,39,0);
                    else if (name=="Prensa") model.localPosition=Vector3.down*.13f;
                    else if (name!="Furadeira" && name!="Trena")
                    {
                        model.localRotation=Quaternion.Euler(41,0,16);
                        if (name=="Alicate" || name=="Chave de boca" || name=="Cortadora")
                            model.localRotation*=Quaternion.Euler(0,-90,0);
                    }
                }
                else if (name!="Multímetro") model.localRotation=Quaternion.Euler(0,-90,0);
            }
            else
            {
                var tool=Group(t,name,Vector3.zero);
                const string steel="a6bbc0",orange="e88c26",black="223038";
                Art.Box(tool,P(0,-.075f,0),P(.065f,.25f,.063f),black);
                switch(name)
                {
                    case "Serra elétrica":
                        Art.Box(tool,P(0,.04f,.08f),P(.15f,.17f,.25f),orange);
                        Art.Model(tool,"ferramentas/saw_blade",P(.065f,.01f,.24f),0,1.4f);
                        Art.Box(tool,P(0,-.04f,.19f),P(.19f,.013f,.33f),black);
                        break;
                    case "Estilete":
                        Art.Box(tool,P(0,.015f,0),P(.04f,.22f,.05f),orange);
                        Art.Box(tool,P(0,.148f,0),P(.008f,.085f,.035f),steel);
                        tool.localRotation=Quaternion.Euler(55,0,0);
                        break;
                    case "Esmeril": case "Lixadeira": case "Politriz":
                        Art.Box(tool,P(0,.07f,.044f),P(.12f,.13f,.23f),"258381");
                        Art.Cylinder(tool,P(0,.07f,.18f),P(.07f,.08f,.07f),black).transform.localRotation=Quaternion.Euler(90,0,0);
                        Art.Box(tool,P(0,.07f,.25f),P(.02f,.02f,.17f),steel);
                        if(name=="Lixadeira") Art.Box(tool,P(0,.045f,.28f),P(.15f,.064f,.19f),"b87845");
                        else Art.Cylinder(tool,P(0,.07f,.3f),P(.2f,.034f,.2f),name=="Politriz"?"e8e1cc":"43525a");
                        break;
                    default:
                        Art.Box(tool,P(0,.02f,0),P(.08f,.12f,.075f),orange);
                        Art.Box(tool,P(0,.19f,0),P(.024f,.26f,.024f),steel);
                        tool.localRotation=Quaternion.Euler(63,0,0);
                        break;
                }
                if(hand) tool.localScale=Vector3.one*.74f;
                else tool.localRotation=Quaternion.Euler(0,-90,0)*tool.localRotation;
            }
            return t.gameObject;
        }

        void Bench(float x,float z,string title,params string[] rack)
        {
            Block(P(x,.9f,z),P(3.2f,.14f,1.35f),Wood,title);
            foreach(int side in new[]{-1,1})
                foreach(int leg in new[]{-1,1})
                    Block(P(x+side*1.42f,.41f,z+leg*.52f),P(.13f,.82f,.13f),"233941",title);
            Block(P(x,.7f,z),P(3.05f,.28f,1.23f),"265258",title);
            if (rack.Length==0) return;
            int dir=Math.Sign(z);
            float yaw=dir==1 ? 0 : 180;
            Block(P(x,2,z+dir*.78f),P(3.2f,1.23f,.1f),"293e46",title);
            Sign(title.ToUpperInvariant(),P(x,2.34f,z+dir*.71f),yaw,.19f);
            for(int i=0;i<rack.Length;i++)
            {
                string key=rack[i];
                var point=P(x-1.08f+i*.72f,1.79f,z+dir*.54f);
                Art.Body(fixedSet,point,P(.56f,.55f,.32f),key);
                var visual=MakeTool(Root,key,false);
                float shift=equipment.ContainsKey(key) ? 0 : dir*.16f;
                visual.transform.localPosition=point+P(shift,-.055f,0);
                visual.transform.localRotation=Quaternion.Euler(0,yaw,0);
                tools[key]=visual;
                Trim(point+P(0,-.36f,0),P(.64f,.038f,.31f),Wood);
                Trim(point+P(0,.06f,.077f*dir),P(.034f,.028f,.18f),"a6bbc0");
                Sign(key,point+P(0,-.27f,-dir*.09f),yaw,.056f);
            }
            for(int i=-1;i<=1;i++) Trim(P(x+i*1.1f,.69f,z-dir*.63f),P(.25f,.044f,.042f),"a6bbc0");
        }

        void Workshop()
        {
            Bench(0,4.9f,"Madeira","Martelo","Serrote","Furadeira","Chave");
            Bench(0,-4.9f,"Eletrônica","Alicate","Multímetro","Ferro de solda","Trena");
            Bench(4.8f,4.9f,"Metal","Esmeril","Martelo de chapa","Arco de serra","Politriz");
            Bench(4.8f,-4.9f,"Soldagem","Soldador","Cortadora","Lixadeira","Chave de boca");
            Bench(1,0,"Montagem");
            for(int i=0;i<2;i++) Furniture("bookcaseClosedDoors",P(-2.56f,0,3.5f-.9f*i),P(.8f,1.7f,.5f),"Armário",-90);
            ObjectAt("ferramentas/tool_cart",P(6.3f,0,.3f),P(1.27f,.96f,.75f),"Armário",90);
            ObjectAt("ferramentas/metal_tool_chest",P(6.35f,0,-1.32f),P(.69f,.65f,.41f),"Armário",90);
            ObjectAt("ferramentas/metal_toolbox",P(6.3f,.967f,.43f),P(.4f,.31f,.27f),"Ferramentas",82);
            ObjectAt("ferramentas/drill_press_01",P(6.15f,.97f,4.67f),P(.35f,.9f,.59f),"Furadeira",18);
            ObjectAt("ferramentas/bench_vice_01",P(1.28f,.97f,4.44f),P(.2f,.29f,.39f),"Prensa",-29);
            ObjectAt("ferramentas/adjustable_wrench",P(-2.65f,1.68f,-2.4f),P(.24f,.48f,.42f),"Chave de boca",0,1.85f);
            Sign("ESTOQUE",P(-2.2f,2.14f,3),-90,.17f);
            for(int x=-3;x<=7;x+=2) Trim(P(x,.001f,0),P(.012f,.002f,12),"837f79");
            for(int z=-6;z<=6;z+=2) Trim(P(2,.001f,z),P(10,.002f,.012f),"837f79");
            foreach(int side in new[]{-1,1})
            {
                for(int x=-1;x<=3;x++) Trim(P(x,.005f,side*1.37f),P(.77f,.008f,.042f),"edb347");
                foreach(float x in new[]{-2.68f,6.55f})
                {
                    Block(P(x,.85f,side*5.5f),P(.4f,1.7f,.38f),"24555a","Depósito");
                    for(int i=0;i<3;i++) Trim(P(x,1.75f+i*.07f,side*5.5f),P(.53f,.055f,.4f),Wood);
                }
                for(int x=-2;x<=5;x+=3)
                {
                    Trim(P(x,3.25f,side*2.2f),P(1.78f,.1f,.38f),Ink);
                    Lamp("workshop",P(x,3.19f,side*2.2f),P(1.61f,.05f,.27f),x==1 ? 5.5f : 0);
                }
            }
        }

        void Decor(string name,float x,float y,float z,float yaw=0,float scale=1)
            => Art.Model(fixedSet,"moveis/"+name,P(x,y,z),yaw,scale);

        void Rooms()
        {
            Furniture("bedDouble",P(-11.57f,0,4),P(1.91f,.75f,2.25f),"Dormir",-90);
            foreach (float z in new[]{5.43f,2.57f})
            {
                Furniture("cabinetBedDrawer",P(-12.5f,0,z),P(.53f,.53f,.43f),"Depósito",-90);
                Decor("lampRoundTable",-12.5f,.53f,z,-90,.8f);
            }
            Decor("rugRectangle",-8.65f,.004f,4.1f);
            Furniture("desk",P(-8.35f,0,5.4f),P(1.47f,.77f,.79f),"Modelos");
            Furniture("computerScreen",P(-8.35f,.77f,5.57f),P(.78f,.59f,.2f),"Modelos");
            Decor("computerKeyboard",-8.39f,.77f,5.23f);
            Decor("computerMouse",-7.96f,.77f,5.24f);
            Furniture("chair",P(-8.3f,0,4.68f),P(.42f,.9f,.4f),"Modelos",170);
            Block(P(-8.87f,.799f,5.26f),P(.30f,.055f,.37f),"c15428","Caderno");
            Trim(P(-8.87f,.809f,5.26f),P(.293f,.022f,.374f),"ffecc5");
            Trim(P(-8.81f,.828f,5.26f),P(.027f,.005f,.37f),Ink);
            Sign("CADERNO",P(-8.35f,1.69f,5.83f),0,.12f);
            Furniture("sideTableDrawers",P(-8.36f,0,2.38f),P(1.06f,.77f,.45f),"Depósito",180);
            Decor("radio",-8.53f,.77f,2.4f,180);
            Decor("books",-7.99f,.77f,2.4f,180);
            Furniture("loungeSofa",P(-6.05f,0,5.43f),P(1.96f,.88f,.82f),"Dormir");
            Furniture("pottedPlant",P(-4.81f,0,5.48f),P(.38f,.85f,.4f));
            Furniture("kitchenFridge",P(-12.23f,0,-5.42f),P(.86f,1.84f,.6f),"Cozinha",180);
            for(int i=0;i<4;i++)
            {
                float x=-11.34f+i*.86f;
                Furniture(i==1?"kitchenStove":i==2?"kitchenSink":"kitchenCabinet",P(x,0,-5.38f),P(.858f,.91f,.9f),"Cozinha",180);
                if(i!=1) Furniture("kitchenCabinetUpper",P(x,1.61f,-5.64f),P(.86f,.78f,.44f),"Cozinha",180);
            }
            Furniture("kitchenMicrowave",P(-11.35f,.902f,-5.48f),P(.58f,.36f,.46f),"Cozinha",180);
            Furniture("kitchenCoffeeMachine",P(-8.72f,.902f,-5.44f),P(.38f,.36f,.48f),"Cozinha",180);
            Furniture("trashcan",P(-8.01f,0,-5.45f),P(.42f,.86f,.46f));
            Furniture("table",P(-6.48f,0,-4.14f),P(1.68f,.75f,.9f),"Cozinha").transform.localScale=P(1,1.148f,1);
            foreach(float z in new[]{-3.36f,-4.91f})
                foreach(float x in new[]{-6.95f,-6.04f}) Furniture("chair",P(x,0,z),P(.4f,.88f,.4f),"Cozinha",z< -4?180:0);
            Decor("laptop",-6.85f,.75f,-4.1f,13);
            Furniture("pottedPlant",P(-5.1f,0,-5.48f),P(.34f,.82f,.37f));
            for(int i=0;i<5;i++)
            {
                float x=-9.2f+i*.84f;
                bool closed=i==0||i==4;
                Furniture(closed?"bookcaseClosedDoors":"bookcaseOpen",P(x,0,1.58f),P(.8f,1.7f,.5f),"Depósito");
                if (closed) continue;
                for(int level=0;level<3;level++)
                    foreach(int side in new[]{-1,1})
                    {
                        bool books=(i+level+side)%4==0;
                        Decor(books?"books":"cardboardBoxClosed",x+side*.17f,.26f+.48f*level,1.58f,0,books?1:.63f);
                    }
            }
            for(int i=0;i<3;i++)
            {
                Furniture("bookcaseClosedDoors",P(-8.8f+i*.85f,0,-1.57f),P(.8f,1.7f,.5f),"Depósito",180);
                Decor("cardboardBoxClosed",-8.8f+i*.85f,1.71f,-1.57f,0,.78f);
            }
            foreach(float z in new[]{-1.31f,1.31f}) Block(P(-9.92f,1.75f,z),P(.13f,3.5f,1.36f),Wall);
            Block(P(-9.92f,3,0),P(.13f,1,1.32f),Wall);
            Sign("BANHO",P(-9.83f,2.8f,0),-90);
            Furniture("shower",P(-12.24f,0,1.22f),P(1.12f,2.19f,1.16f),"Banho",-90);
            Furniture("bathroomSink",P(-12.55f,0,-.09f),P(.68f,1.1f,.58f),"Lavar",-90);
            Furniture("toilet",P(-12.32f,0,-1.27f),P(.62f,.88f,.95f),"",-90);
            Decor("rugRectangle",-11.29f,.003f,0,-90,.57f);
            foreach(int z in new[]{4,0,-4})
                foreach(int x in new[]{-11,-7})
                {
                    Decor("lampSquareCeiling",x,2.76f,z,0,1.22f);
                    Lamp(z==4?"bedroom":z==0?"storage":"kitchen",P(x,2.75f,z),P(.27f,.024f,.27f),4.1f);
                }
            Lamp("front",P(2,3.19f,-6.8f),P(.62f,.06f,.18f),3.9f);
        }

        void Garage()
        {
            foreach(int x in new[]{9,15}) Block(P(x,1.55f,1),P(.2f,3.1f,8),"9caaad");
            Block(P(12,1.55f,5),P(6,3.1f,.2f),"637779");
            Block(P(12,3.2f,1),P(6.4f,.25f,8.5f),"334749");
            Block(P(12,0,1),P(6,.05f,8),"9a958d");
            Furniture("kitchenStoveElectric",P(10.1f,.03f,1.55f),P(.86f,.9f,.9f),"Cozinha",-90);
            foreach(int x in new[]{10,14})
            {
                Block(P(x,.47f,3),P(1.32f,.92f,1.6f),"275860","Depósito");
                Trim(P(x,.94f,3),P(1.38f,.07f,1.68f),Wood);
                ObjectAt("bairro/construction-cone",P(x,-.017f,-4.2f),P(.38f,.54f,.38f),"",0,5.9f);
            }
            Sign("GARAGEM",P(12,2.5f,4.84f),0,.23f);
            Block(P(12,1.63f,4.78f),P(2.1f,1.1f,.16f),Ink,"Caderno");
            Sign("ENCONTRO  /  07",P(12,1.83f,4.68f));
            Sign("Caderno da tia",P(12,1.44f,4.68f),0,.11f);
            Lamp("garage",P(12,3.04f,-.68f),P(1.65f,.05f,.29f),6);
        }

        void Planter(float x,float z,float y)
        {
            ObjectAt("bairro/planter",P(x,y,z),P(1.02f,.45f,.77f),"",0,2.55f);
            Art.Model(fixedSet,"bairro/plant_bushLarge",P(x,y+.43f,z),0,2.56f);
            foreach(int side in new[]{-1,1})
                Art.Model(fixedSet,"bairro/flower_redB",P(x+side*.28f,y+.45f,z-.23f),side*57,1.8f);
        }

        void Street()
        {
            Block(P(0,0,-11.8f),P(166,.06f,5.4f),"515d64");
            foreach(float z in new[]{-8.1f,-15.5f}) Block(P(0,.02f,z),P(166,.08f,2.1f),"c9c5b8");
            for(int x=-79;x<80;x+=4) Trim(P(x,.035f,-11.8f),P(2,.01f,.085f),"f9e9be");
            for(int i=0;i<7;i++) Trim(P(6.5f,.036f,-9.64f-i*.7f),P(2.2f,.008f,.34f),"eee6cf");
            foreach(int x in new[]{9,15})
            {
                foreach(int z in new[]{17,22}) Block(P(x,1.7f,-z),P(.22f,3.4f,.22f),"28575a","Loja");
                Block(P(x,1.2f,-20),P(.2f,2.4f,4.2f),"e4bf7c","Loja");
            }
            Block(P(12,1.6f,-22),P(6,3.2f,.3f),"28575a","Loja");
            Block(P(12,3.3f,-19),P(7,.35f,7),"e89535","Loja");
            for(int i=0;i<10;i++) Trim(P(9.3f+i*.6f,2.95f,-15.52f),P(.6f,.4f,.1f),i%2==1?"fff4d8":"cc532c");
            Block(P(12,.6f,-17),P(5,1.2f,1),"27746c","Loja");
            Block(P(12,1.95f,-17.2f),P(5.1f,.65f,.13f),Ink,"Loja");
            Sign("CASA DO VALE   /   MATERIAIS",P(12,2,-17),180,.2f);
            Lamp("street",P(12,3.08f,-16.3f),P(2,.05f,.3f),4.5f);
            Planter(8.58f,-16.1f,.065f);
            Planter(15.5f,-16.1f,.065f);
            foreach(float x in new[]{-10.9f,-7.1f,-1.2f,5.3f}) Planter(x,-6.51f,-.017f);
            ObjectAt("bairro/road-sign-stop",P(-7.8f,.065f,-8.8f),P(.15f,2.45f,.15f),"",0,5);
            foreach(int x in new[]{-12,0,18,-26})
                ObjectAt("bairro/light-curved",P(x,.063f,-9),P(.19f,4.07f,.2f),"",180,6.4f);
            Residence(-19,"building-type-a","Lia","b5492b");
            Residence(-7,"building-type-c","Caio","3a758c");
            Residence(4,"building-type-h","Nina","c99029");
            Residence(24,"building-type-j","Rui","496643");
        }

        sealed class Neighbor
        {
            public float X;
            public Transform Actor;
            public readonly Transform[] Legs = new Transform[2];
        }
        void Residence(float x,string house,string name,string jacket)
        {
            Art.Model(fixedSet,"bairro/"+house,P(x,-.017f,-21.5f),0,6.05f);
            Art.Body(fixedSet,P(x,2,-21.5f),P(7.32f,4,5.28f));
            var t=Group(Root,name,P(x,.06f,-15.4f));
            var npc=new Neighbor { X=x, Actor=t };
            residents.Add(npc);
            Art.Body(t,P(0,.88f,0),P(.62f,1.76f,.56f),name);
            Art.Box(t,P(0,1.04f,0),P(.5f,.68f,.33f),jacket);
            Art.Box(t,P(0,1.55f,0),P(.39f,.41f,.36f),"c58458");
            Art.Box(t,P(0,1.73f,-.025f),P(.42f,.152f,.39f),"453226");
            Art.Box(t,P(0,1.19f,.175f),P(.055f,.38f,.016f),"efdfbc");
            for(int i=0;i<2;i++)
            {
                int side=2*i-1;
                Art.Model(fixedSet,"bairro/plant_bushLarge",P(x+side*3.2f,-.017f,-18.18f),side*57,2.6f);
                npc.Legs[i]=Group(t,"Perna",P(.14f*side,.72f,0));
                Art.Box(npc.Legs[i],P(0,-.34f,0),P(.21f,.68f,.24f),"233c4a");
                Art.Box(npc.Legs[i],P(0,-.669f,.04f),P(.22f,.1f,.35f),"493328");
                Art.Box(t,P(.326f*side,1.05f,0),P(.15f,.51f,.21f),jacket);
                Art.Box(t,P(.326f*side,.742f,0),P(.14f,.13f,.175f),"c58458");
                Art.Box(t,P(.077f*side,1.56f,.186f),P(.043f,.05f,.018f),Ink);
            }
            Art.Sign(t,name,P(0,2.04f,0),180,.16f);
        }
        void Garden()
        {
            foreach(int x in new[]{-10,-6,1,6})
            {
                Block(P(x,.24f,9),P(2.7f,.48f,1.4f),"925433");
                Trim(P(x,.5f,9),P(2.45f,.04f,1.17f),"583c2e");
                for(int j=0;j<4;j++)
                {
                    Art.Model(fixedSet,"bairro/plant_bushLarge",P(x+j*.58f-.85f,.50f,9.16f),j*57,1.9f);
                    Art.Model(fixedSet,j%2==1?"bairro/flower_redB":"bairro/flower_yellowA",P(x+j*.58f-.85f,.5f,8.71f),j*57,1.75f);
                }
            }
            foreach(int x in new[]{-16,17})
            {
                Art.Body(fixedSet,P(x,.8f,6.5f),P(.27f,1.64f,24));
                for(int z=-17;z<7;z+=3) Art.Model(fixedSet,"bairro/fence",P(x,-.02f,-z),-90,6.32f);
            }
            for(int x=-34;x<35;x+=5) { Tree(x,22-Mathf.Sin(x)*3); Tree(x,-28); }
            foreach(int x in new[]{-29,-22,21,28}) foreach(int z in new[]{10,2,-5}) Tree(x,z);
            foreach(int x in new[]{-14,-2,17,30}) Tree(x,-17);
            foreach(int x in new[]{-36,36}) Art.Body(fixedSet,P(x,3,0),P(1,6,66));
            foreach(int z in new[]{-32,32}) Art.Body(fixedSet,P(0,3,z),P(74,6,1));
        }

        void Tree(float x,float z)
        {
            var variant=Math.Abs((int)(x*7+z*3))%3;
            var name=variant==0?"tree_oak":variant==1?"tree_pineRoundC":"tree_default";
            Art.Body(fixedSet,P(x,.96f,z),P(.43f,1.97f,.43f));
            Art.Model(fixedSet,"bairro/"+name,P(x,-.02f,z),-57*x,variant==0?4.3f:variant==1?4.6f:3.1f);
        }

        sealed class Fixture
        {
            public string Id;
            public Light Source;
            public Renderer Surface;
        }

        void Lamp(string id, Vector3 position, Vector3 size, float range)
        {
            var obj=Art.Box(Root,position,size,"495359");
            var fixture=new Fixture { Id=id, Surface=obj.GetComponent<Renderer>() };
            if(range>0)
            {
                var l=Group(Root,id,position-Vector3.up*.26f).gameObject.AddComponent<Light>();
                l.type=LightType.Point;
                l.color=new Color(1,.86f,.65f);
                l.range=range;
                l.intensity=1.75f;
                l.shadows=LightShadows.None;
                fixture.Source=l;
            }
            lamps.Add(fixture);
        }

        void Batch()
        {
            // Combine somente as malhas fixas legíveis. Elementos interativos conservam seus volumes.
            var objects=new List<GameObject>();
            foreach(var f in fixedSet.GetComponentsInChildren<MeshFilter>())
                if(f.sharedMesh && f.sharedMesh.isReadable && f.GetComponent<MeshRenderer>())
                    objects.Add(f.gameObject);
            if(objects.Count>0) StaticBatchingUtility.Combine(objects.ToArray(),fixedSet.gameObject);
        }

        void Reminders()
        {
            string[] souvenirs={"books","cardboardBoxClosed","lampRoundTable","pottedPlant","chair","lampSquareCeiling",
                "radio","books","pottedPlant","radio","lampRoundTable","cardboardBoxClosed"};
            int i=0;
            foreach(var job in Story.All)
            {
                var p=P((i<6?10:14)+(i%3-1)*.39f,.986f,2.58f+(i%6/3)*.69f);
                var shelf=Group(Root,job.Id,p);
                Art.Model(shelf,"moveis/"+souvenirs[i%souvenirs.Length],Vector3.zero,0,.39f);
                Art.Sign(shelf,job.Id,P(0,.15f,-.18f),0,.062f);
                memories[job.Id]=shelf.gameObject;
                i++;
            }
            var names=new[]{"","SÁBADO NA GARAGEM","EXPOSIÇÃO DO VALE","MEU REFÚGIO"};
            for(i=1;i<=3;i++)
            {
                var ending=Group(Root,names[i],P(12,2.42f,4.56f));
                Art.Box(ending,Vector3.zero,P(3,.42f,.12f),i==1?"b35227":i==2?"246670":"563b6a");
                Art.Sign(ending,names[i],P(0,0,-.07f),0,.165f);
                endings[i]=ending.gameObject;
            }
        }

        void Sky()
        {
            sun=Group(Root,"Sol",Vector3.zero).gameObject.AddComponent<Light>();
            sun.type=LightType.Directional;
            RenderSettings.sun=sun;
            RenderSettings.ambientMode=AmbientMode.Flat;
            rain=Group(Root,"Chuva",Vector3.zero).gameObject.AddComponent<ParticleSystem>();
            rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=rain.main;
            main.playOnAwake=false;
            main.startLifetime=1.1f;
            main.startSpeed=11;
            main.startSize=.014f;
            main.maxParticles=400;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            var shape=rain.shape;
            shape.shapeType=ParticleSystemShapeType.Box;
            shape.scale=P(11,11,.15f);
            rain.transform.rotation=Quaternion.Euler(90,0,0);
            var emission=rain.emission;
            emission.rateOverTime=320;
            var renderer=rain.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial=Art.Paint("a8d3e7");
            renderer.renderMode=ParticleSystemRenderMode.Stretch;
            renderer.velocityScale=.024f;
        }

        public void Tick(State state, Camera camera, float dt, bool force=false)
        {
            if(state==null||camera==null) return;
            elapsed+=dt;
            var eye=camera.transform.position;
            float day=(float)(state.Clock%1440);
            float light=Mathf.Clamp01(Mathf.Sin((day-360)*Mathf.PI/720)*1.35f);
            foreach(var n in residents)
            {
                float phase=elapsed*.44f+n.X;
                float speed=light*Mathf.Cos(phase);
                n.Actor.localPosition=P(n.X+1.25f*light*Mathf.Sin(phase),.063f,-16.85f+1.45f*light);
                n.Actor.localRotation=Quaternion.Euler(0,speed*57,0);
                for(int i=0;i<2;i++)
                    n.Legs[i].localRotation=Quaternion.Euler(speed*Mathf.Sin(elapsed*6)*(i==0?17:-17),0,0);
            }
            refresh-=dt;
            if(!force && refresh>0) return;
            refresh=.2f;
            int period=(int)(state.Clock/240)%4;
            Weather=state.Clock<720?"Sol":period==1?"Nuvens":period==2?"Chuva":"Sol";
            bool roof=(eye.x>-13.3f&&eye.x<7.3f&&Mathf.Abs(eye.z)<6.3f)
                ||(Mathf.Abs(eye.x-12)<3.5f&&(Mathf.Abs(eye.z-1)<4.3f||Mathf.Abs(eye.z+19)<3.5f));
            rain.transform.position=eye+Vector3.up*8;
            bool raining=!roof && Weather=="Chuva";
            if(raining&&!rain.isPlaying) rain.Play();
            if(!raining&&rain.isPlaying) rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            sun.transform.rotation=Quaternion.Euler(12+54*light,(day-720)*.21f,0);
            sun.intensity=light*(Weather=="Sol"?1.05f:.45f);
            sun.shadows=state.Shadows?LightShadows.Hard:LightShadows.None;
            RenderSettings.ambientLight=Color.Lerp(new Color(.21f,.24f,.32f),new Color(.79f,.81f,.83f),light);
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=Color.Lerp(new Color(.055f,.093f,.2f),Weather=="Sol"?new Color(.51f,.76f,.95f):new Color(.61f,.69f,.75f),light);
            foreach(var f in lamps)
            {
                bool on=f.Id=="street"?light<.48f:state.Grid.Lit(f.Id);
                if(f.Source) f.Source.enabled=on;
                f.Surface.sharedMaterial=Art.Paint(on?"fff1ad":"495359");
            }
            foreach(var pair in tools) pair.Value.SetActive(pair.Key!=state.Tool && state.Count(pair.Key)>0);
            foreach(var pair in memories) pair.Value.SetActive(state.Done.Contains(pair.Key));
            for(int i=1;i<=3;i++) endings[i].SetActive(i==state.Ending);
        }
    }
}
