using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oficina
{
    public partial class Game
    {
        // Local coordinates in the single, metre-scale workshop scene.
        static readonly Vector3[] WallSwitches={
            new Vector3(9.16f,1.32f,-2.54f),new Vector3(-2.87f,1.32f,1.32f),
            new Vector3(-5.26f,1.32f,2.14f),new Vector3(-5.26f,1.32f,-2.14f),
            new Vector3(-5.26f,1.32f,1.86f),new Vector3(3.31f,1.1f,-6.14f),
            new Vector3(-2.87f,1.32f,1.74f)
        };
        static readonly Vector3[] CeilingHub={
            new Vector3(10.5f,3f,1),new Vector3(-.3f,3.05f,0),
            new Vector3(-10.5f,3.08f,4),new Vector3(-10.5f,3.08f,-4),
            new Vector3(-9.3f,3.08f,0),new Vector3(0,3.12f,-6.6f),
            new Vector3(3.2f,2.98f,0)
        };
        int houseSector=-1, houseSlot=-1, houseClient=-1;
        string houseMessage="";
        Light workTorch;
        Transform houseObjects;
        readonly GameObject[] houseRockers=new GameObject[7], outsideLights=new GameObject[4];
        readonly Dictionary<int,GameObject> extraFixtures=new Dictionary<int,GameObject>();
        readonly Dictionary<int,GameObject> extraBulbs=new Dictionary<int,GameObject>();
        float houseUpdate;

        void BuildBuilding(Transform parent)
        {
            houseObjects=parent;
            var board=new Vector3(-2.829f,1.5f,-1.52f);
            Art.Box(parent,board,new Vector3(.17f,.82f,.71f),"193945","Predial/quadro");
            Art.Box(parent,board+Vector3.right*.09f,new Vector3(.03f,.54f,.59f),"d1d8d7");
            for(int row=0;row<2;row++) for(int j=-2;j<=2;j++)
                Art.Box(parent,board+new Vector3(.131f,row*.195f-.095f,j*.108f),
                    new Vector3(.055f,.12f,.082f),row==1?"ed9935":"236e76");
            Art.Sign(parent,"QUADRO    07",board+new Vector3(.1f,.338f,0),-90,.07f);
            for(int i=0;i<WallSwitches.Length;i++)
            {
                string name=Building.Sectors[i];
                var at=WallSwitches[i];
                int yaw=i==0||i==1||i==6?-90:(i==3||i==4?180:0);
                var box=Art.Box(parent,at,new Vector3(.25f,.33f,.09f),"dbe1d8","Predial/"+name);
                box.transform.localRotation=Quaternion.Euler(0,yaw,0);
                Vector3 outwards=box.transform.localRotation*Vector3.back;
                houseRockers[i]=Art.Box(parent,at+outwards*.065f,new Vector3(.13f,.2f,.068f),i==6?"ed8c32":"175666");
                Art.Sign(parent,i==6?"220 V":"LUZ",at+outwards*.05f+Vector3.up*.235f,yaw,.066f);
            }
            int[] homes={-19,-7,4,24};
            for(int i=0;i<homes.Length;i++)
            {
                Vector3 pole=new Vector3(homes[i]+2.18f,1f,-17.68f);
                Art.Box(parent,pole,new Vector3(.12f,2,.13f),"2d4650","");
                Art.Box(parent,pole+Vector3.up*.32f,new Vector3(.57f,.45f,.21f),"365964","Predial/"+Building.Clients[i]);
                Art.Sign(parent,Building.Clients[i],pole+new Vector3(0,.32f,.12f),180,.106f);
                Art.Box(parent,pole+Vector3.up*1.04f,new Vector3(.45f,.11f,.37f),"364451");
                outsideLights[i]=Art.Box(parent,pole+Vector3.up*.9f,new Vector3(.32f,.19f,.29f),"ffe485");
            }
        }

        static Vector3 FixturePoint(int i,int slot)
        {
            var hub=CeilingHub[i];
            float dx=(i==4||i==6)?.82f:1f;
            float dz=i==5?.19f:.66f;
            return hub+new Vector3((slot%4)*dx,0,slot<4?-dz:dz);
        }

        void MountFixture(int i,int slot)
        {
            int k=i*10+slot;
            var fixture=new GameObject("Saída "+Building.Names[i]+" "+(slot+1));
            fixture.transform.SetParent(houseObjects,false);
            var at=FixturePoint(i,slot);
            var via=new Vector3(at.x,at.y,CeilingHub[i].z);
            foreach(var point in new[]{CeilingHub[i],at})
            {
                Vector3 delta=point-via;
                if(delta.sqrMagnitude<.0001f) continue;
                Art.Box(fixture.transform,(point+via)*.5f,
                    new Vector3(Mathf.Abs(delta.x)+.025f,.028f,Mathf.Abs(delta.z)+.025f),"f4bd53");
            }
            Art.Box(fixture.transform,at,new Vector3(.36f,.069f,.22f),"234455","Predial/"+Building.Sectors[i]);
            extraBulbs[k]=Art.Box(fixture.transform,at+Vector3.down*.05f,new Vector3(.325f,.04f,.192f),
                i==6?"72edcc":"fff9b2");
            extraFixtures[k]=fixture;
        }

        void TickBuildingView()
        {
            if(!houseObjects||Time.unscaledTime<houseUpdate) return;
            houseUpdate=Time.unscaledTime+.2f;
            var grid=s.Grid;
            if(!workTorch&&cam)
            {
                var torch=new GameObject("Lanterna");
                torch.transform.SetParent(cam.transform,false);
                workTorch=torch.AddComponent<Light>();
                workTorch.type=LightType.Spot;
                workTorch.range=10f;
                workTorch.spotAngle=58;
                workTorch.intensity=2.1f;
                workTorch.shadows=LightShadows.None;
            }
            if(workTorch) workTorch.enabled=grid.Torch;
            for(int i=0;i<grid.Lines.Count;i++)
            {
                var branch=grid.Lines[i];
                int yaw=i==0||i==1||i==6?-90:(i==3||i==4?180:0);
                houseRockers[i].transform.localRotation=Quaternion.Euler(branch.On?22:-22,yaw,0);
                for(int slot=0;slot<8;slot++)
                {
                    int key=i*10+slot;
                    if(branch.Routes.Contains(slot))
                    {
                        if(!extraFixtures.ContainsKey(key)) MountFixture(i,slot);
                        extraBulbs[key].SetActive(branch.Light(slot));
                    }
                    else if(extraFixtures.TryGetValue(key,out var fixture))
                    {
                        Destroy(fixture);
                        extraFixtures.Remove(key); extraBulbs.Remove(key);
                    }
                }
            }
            for(int i=0;i<4;i++)
                outsideLights[i].SetActive(grid.Night&&grid.Contracts[i]==3);
        }

        void BuildingAct(string id)
        {
            string action=id.Substring("Predial/".Length);
            houseSector=Array.IndexOf(Building.Sectors,action);
            houseClient=Array.IndexOf(Building.Clients,action);
            houseSlot=-1;
            houseMessage="";
            if(houseSector>=0)
            {
                var b=s.Grid.Lines[houseSector];
                string result=s.Grid.Toggle(s,b);
                Sound("ui");
                OnBuildingChanged();
                Msg(result+"  •  Menu → Rede da casa");
                return;
            }
            Open("building");
        }

        void SelectBoard(int index,int client=-1)
        {
            houseSector=index;
            houseClient=client;
            houseMessage="";
            houseSlot=-1;
            menuScroll=Vector2.zero;
        }

        void BuildingMenu()
        {
            var grid=s.Grid;
            Row();
            if(Btn("Quadro geral",houseSector<0&&houseClient<0)) SelectBoard(-1);
            if(Btn(grid.Torch?"Apagar lanterna":"Lanterna grátis")) grid.Torch=!grid.Torch;
            if(Btn("Serviços do bairro",houseClient>=0)) SelectBoard(-1,0);
            EndRow();
            if(houseMessage.Length>0) Text(houseMessage);
            if(houseClient>=0) { OrderMenu(grid); return; }
            if(houseSector>=0) { SectorMenu(grid,grid.Lines[houseSector]); return; }
            Title($"Rede virtual  •  60 Hz    /    {grid.Total} W    /    {grid.Energy:F4} kWh");
            Text("Use o comando da parede ou escolha um setor. A bancada de 6 V funciona de forma independente.");
            for(int i=0;i<grid.Lines.Count;i++)
            {
                var b=grid.Lines[i];
                if(Btn($"{Building.Names[i]}     {b.Volts} V     {b.Watts} W     {b.Summary}",b.Breaker||b.Differential||b.Problem!=Fault.None))
                    SelectBoard(i);
            }
            Text("Simulação para o jogo. Nunca use os valores daqui para dimensionar instalações reais.");
        }

        void SectorMenu(Building grid,Branch b)
        {
            Title($"{Building.Names[houseSector]}  •  {b.Summary}  •  {b.Volts} V   {b.Watts} W   {b.Amps:F2} A");
            Text($"DR {b.Group+1}  •  {b.Event}  •  {b.Kwh:F4} kWh");
            if(b.Problem!=Fault.None)
                Text("Diagnóstico   "+Building.FaultLabel(b.Problem)+"  •  "+(b.Affected==-1?"original":"ponto "+(b.Affected+1)));
            Row();
            if(Btn(b.On?"Desligar":"Ligar")) houseMessage=grid.Toggle(s,b);
            if(Btn("Automático",b.Auto)) houseMessage=grid.Toggle(s,b,true);
            if(Btn(b.Isolated?"Liberar setor":"Isolar e editar",true)) houseMessage=grid.Isolate(b);
            EndRow();
            if(b.Isolated)
            {
                if(b.Problem!=Fault.None)
                {
                    if(Btn("Substituir peça • 1 módulo predial",true)) houseMessage=grid.Repair(s,b);
                }
                else RouteEditor(grid,b);
            }
            else
            {
                Row();
                if(Btn("Testar DR")) { grid.TestDR(b); houseMessage="Grupo "+(b.Group+1)+" desligado para teste"; }
                if(Btn("Rearmar proteções",true)) houseMessage=grid.Reset(b);
                EndRow();
                if(!b.Breaker&&!b.Differential&&b.Problem==Fault.None)
                {
                    Title("Ensaios de falha");
                    Text("O ensaio altera esta rede virtual. Isole para reparar. A sobrecarga dispara após 2 s fora do menu.");
                    if(b.Routes.Count>0)
                    {
                        Row();
                        if(Btn("Original",houseSlot<0)) houseSlot=-1;
                        foreach(int slot in b.Routes)
                            if(Btn((slot+1).ToString(),houseSlot==slot)) houseSlot=slot;
                        EndRow();
                    }
                    foreach(var fault in new[]{Fault.Open,Fault.Overload,Fault.Short,Fault.Leakage,Fault.Earth})
                        if(Btn(Building.FaultLabel(fault))) houseMessage=grid.Inject(s,b,fault,houseSlot);
                }
            }
            if(GUI.changed) { houseUpdate=0; OnBuildingChanged(); }
        }

        void RouteEditor(Building grid,Branch b)
        {
            Title("Planta do teto   •   8 pontos reservados");
            Text("Escolha a saída para simular o custo. O quadro só desconta os itens na confirmação.");
            for(int row=0;row<2;row++)
            {
                Row();
                for(int col=0;col<4;col++)
                {
                    int slot=row*4+col;
                    if(Btn((slot+1)+(b.Routes.Contains(slot)?" • instalado":" • livre"),houseSlot==slot)) houseSlot=slot;
                }
                EndRow();
            }
            if(houseSlot<0) return;
            Text($"1 {Building.Kit(b)}  •  1 módulo  •  {Building.Metres(houseSlot)} m de canaleta  •  $ {Building.Cost(b,houseSlot)}");
            Row();
            if(b.Routes.Contains(houseSlot))
            {
                if(Btn("Desmontar e recuperar",true)) houseMessage=grid.Remove(s,b,houseSlot);
            }
            else if(Btn("Confirmar rota",true))
            {
                var at=FixturePoint(houseSector,houseSlot);
                bool blocked=false;
                foreach(var part in s.Parts)
                {
                    var d=(new V(at.x,at.y,at.z)-part.Pos).Inv(part.Rot);
                    if(Math.Abs(d.X)<part.Size.X*.5+.18 && Math.Abs(d.Y)<part.Size.Y*.5+.08 &&
                       Math.Abs(d.Z)<part.Size.Z*.5+.12) { blocked=true; break; }
                }
                houseMessage=grid.Install(s,b,houseSlot,Building.Kit(b),blocked);
            }
            if(Btn("Cancelar prévia")) houseSlot=-1;
            EndRow();
        }

        void OrderMenu(Building grid)
        {
            Row();
            for(int i=0;i<4;i++) if(Btn(Building.Clients[i],i==houseClient)) SelectBoard(-1,i);
            EndRow();
            int client=houseClient;
            int stage=grid.Contracts[client];
            Title(Building.Clients[client]+"    /    Serviço predial");
            Text(Building.Orders[client]);
            if(stage==3) { Text("Entregue e pago. A luz da fachada acende à noite."); return; }
            int cost=grid.ContractCost, price=grid.Payment(client);
            Text($"Kit da fachada   $ {cost}    •    Base   $ {price-Building.Bonuses[client]}    •    Bônus   $ {Building.Bonuses[client]}");
            Text($"Entrega   $ {price}    •    Lucro   $ {price-cost}");
            Text("1 luminária de 127 V, 1 comando, 1 módulo e 2 m de canaleta. Compre na loja do bairro.");
            if(stage==0)
            {
                if(Btn("Aceitar pedido",true)) {grid.Contracts[client]=1; houseMessage="Pedido aceito";}
                return;
            }
            if(stage==1&&Btn("Executar ensaio em rede independente",true)) houseMessage=grid.TestOrder(client);
            if(stage==2&&Btn("Entregar o kit e receber",true))
            {
                if(grid.Deliver(s,client,price))
                {
                    houseMessage="Recebido  + $ "+price;
                    Save();
                    return;
                }
                houseMessage="Confira a quantidade dos itens na mochila";
            }
            if(Btn("Desistir do pedido")) { grid.Contracts[client]=0; houseMessage="Pedido cancelado"; }
        }
    }
}
