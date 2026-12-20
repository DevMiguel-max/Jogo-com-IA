using System;
using System.Collections.Generic;

namespace Oficina
{
    // Lighting and outlets are closed, virtual modules on a radial network.
    // Voltage and trip thresholds are gameplay parameters, not wiring guidance.
    public enum Fault { None, Open, Overload, Short, Leakage, Earth }
    [Serializable] public class Branch
    {
        public string Id;
        public bool Auto=true, On, Isolated, Breaker, Differential;
        public Fault Problem;
        public int Affected=-1;
        public double Delay, Kwh;
        public string Event="Pronto";
        // Direct runs from the sector hub to one of the 8 predetermined ceiling slots.
        public List<int> Routes=new List<int>();
        public int Volts => Id=="outlets"?220:127;
        public int UnitWatts => Id=="outlets"?500:12;
        public int Group => Id=="garage"||Id=="outlets"||Id=="front"?1:0;
        public bool Energized => !Isolated && !Breaker && !Differential && Problem!=Fault.Earth;
        public bool Light(int slot=-1) => Energized && On && !(Problem==Fault.Open && slot==Affected);
        public int Watts => !Energized||!On?0:UnitWatts*(1+Routes.Count-(Problem==Fault.Open?1:0))+
            (Problem==Fault.Overload?Volts*12:0);
        public double Amps => Watts/(double)Volts;
        public string Summary => Isolated?"Isolado":Differential?"DR aberto":Breaker?"Disjuntor aberto":
            Problem==Fault.Earth?"Proteção ausente":Problem==Fault.Open?"Ponto avariado":
            Amps>10?"Sobrecarga":On?"Ligado":"Desligado";
    }

    [Serializable] public class Building
    {
        public const string Lamp="Luminária 127 V", Outlet="Carga 220 V", Wire="Canaleta selada", Switch="Comando predial", Module="Módulo predial";
        public static readonly string[] Sectors={"garage","workshop","bedroom","kitchen","storage","front","outlets"};
        public static readonly string[] Names={"Garagem","Oficina","Quarto","Cozinha","Depósito","Fachada","Tomadas da oficina"};
        public static readonly string[] Clients={"Lia","Caio","Nina","Rui"};
        public static readonly string[] Orders={"Acione e desligue a arandela.","Isole uma falha nas tomadas sem apagar a garagem.",
            "Teste a fachada automática de dia e de noite.","Repare a fuga e teste a proteção DR."};
        public static readonly int[] Bonuses={450,850,1200,1600};
        public List<Branch> Lines=new List<Branch>();
        // 0 idle, 1 accepted, 2 tested, 3 transferred and paid.
        public int[] Contracts=new int[4];
        public bool Torch;
        public double Minutes;
        public Building()
        {
            foreach(var id in Sectors) Lines.Add(new Branch { Id=id, Auto=id!="outlets" });
        }
        public static void Register()
        {
            AddKit(Lamp,24,6,"Luz de teto • 12 W");
            AddKit(Outlet,40,2,"Carga de ensaio • 500 W");
            AddKit(Wire,5,30,"Trecho selado de 1 m");
            AddKit(Switch,12,6,"Comando de parede");
            AddKit(Module,14,12,"Proteção e reposição");
        }
        static void AddKit(string item,int price,int count,string text)
        {
            if(!Catalog.Items.ContainsKey(item))
                Catalog.Items[item]=new Spec {Item=item, Kind="Predial", Price=price, Color="dcab55",
                    Size=new V(), Kg=.35, Shape="box", Description=text, Starter=count};
        }
        public Branch Get(string id) => Lines.Find(x=>x.Id==id);
        public bool Lit(string id) => Get(id)?.Light()==true;
        public bool Night => Minutes%1440<360 || Minutes%1440>=1080;
        public string Time => ((int)(Minutes/60%24)).ToString("00")+"h"+((int)(Minutes%60)).ToString("00");
        public double Energy { get { double total=0; foreach(var b in Lines) total+=b.Kwh; return total; } }
        public int Total { get { int total=0; foreach(var b in Lines) total+=b.Watts; return total; } }
        public string Validate()
        {
            if(Lines==null || Lines.Count!=Sectors.Length || Contracts==null || Contracts.Length!=4 ||
                !(Minutes>=0 && Minutes<1e11)) return "Quadro inválido";
            foreach(var job in Contracts) if(job<0||job>3) return "Serviço predial inválido";
            var dr=new Dictionary<int,bool>();
            for(int i=0;i<Lines.Count;i++)
            {
                var b=Lines[i];
                if(b==null||b.Id!=Sectors[i]||b.Routes==null||b.Routes.Count>8||b.Event==null||b.Event.Length>150 ||
                   !(b.Delay>=0 && b.Delay<=2) || !(b.Kwh>=0 && b.Kwh<1e10) ||
                   !Enum.IsDefined(typeof(Fault),b.Problem)) return "Setor inválido";
                if(b.Affected!=-1 && !b.Routes.Contains(b.Affected)) return "Ponto inexistente";
                var unique=new HashSet<int>();
                foreach(int slot in b.Routes)
                    if(slot<0||slot>=8||!unique.Add(slot)) return "Rota duplicada ou inválida";
                if(dr.TryGetValue(b.Group,out var tripped)&&b.Differential!=tripped) return "Estado inconsistente do DR";
                dr[b.Group]=b.Differential;
            }
            return null;
        }

        public void Tick(State s,double dt)
        {
            // Integrate only the elapsed active minutes. Loading a save never adds consumption.
            var elapsed=Math.Min(1.0,Math.Max(0,s.Clock-Minutes));
            if(dt<=0||s.Clock-Minutes>3) elapsed=0;
            Minutes=s.Clock;
            foreach(var b in Lines)
            {
                if(b.Auto) b.On=Night;
                if(b.Energized && b.On && b.Problem==Fault.Short) Trip(b,"Curto virtual");
                if(b.Energized && b.On && b.Problem==Fault.Leakage) TestDR(b,"Fuga detectada");
                b.Kwh+=elapsed*b.Watts/60000;
                b.Delay=b.Amps>10?b.Delay+dt:0;
                if(b.Delay>=2) Trip(b,"Sobrecarga");
            }
        }

        void Trip(Branch b,string why)
        {
            b.Breaker=true;
            b.Delay=0;
            b.Event=Time+" • "+why;
        }
        public void TestDR(Branch source,string why="Teste do DR")
        {
            foreach(var b in Lines) if(b.Group==source.Group)
            {
                b.Differential=true;
                b.Event=Time+" • "+why+" • "+Names[Array.IndexOf(Sectors,source.Id)];
            }
        }
        public string Toggle(State s,Branch b,bool automatic=false)
        {
            if(b.Isolated) return "Comando bloqueado no modo isolado";
            b.Auto=automatic;
            b.On=automatic?Night:!b.On;
            Tick(s,0);
            return Names[Array.IndexOf(Sectors,b.Id)]+" • "+b.Summary;
        }
        public string Isolate(Branch b)
        {
            if(!b.Isolated)
            {
                b.Isolated=true;
                b.Delay=0;
                return "Setor isolado • edição liberada";
            }
            if(b.Problem!=Fault.None) return "Resolva a falha antes de liberar";
            b.Isolated=false;
            return b.Differential||b.Breaker?"Edição encerrada • rearme necessário":"Setor liberado";
        }
        public string Reset(Branch b)
        {
            if(b.Isolated) return "Encerre a edição antes do rearme";
            if(b.Problem!=Fault.None) return "Falha ativa • isole e repare o setor";
            foreach(var line in Lines) if(line.Group==b.Group && line.Problem==Fault.Leakage)
                return "Ainda há fuga no grupo";
            foreach(var line in Lines) if(line.Group==b.Group) line.Differential=false;
            b.Breaker=false;
            b.Event=Time+" • Proteção rearmada";
            return b.Event;
        }
        public string Inject(State s,Branch b,Fault fault,int point=-1)
        {
            if(!b.Energized||b.Problem!=Fault.None||fault==Fault.None||
               (point!=-1&&!b.Routes.Contains(point))) return "Verifique o setor antes de outro teste";
            b.Problem=fault;
            b.Affected=point;
            b.On=true;
            b.Auto=false;
            b.Event=Time+" • "+FaultLabel(fault);
            Tick(s,0);
            return b.Event;
        }
        public static string FaultLabel(Fault fault)
        {
            switch(fault)
            {
                case Fault.Open:return "Contato aberto";
                case Fault.Overload:return "Sobrecarga";
                case Fault.Short:return "Curto virtual";
                case Fault.Leakage:return "Fuga de corrente";
                case Fault.Earth:return "Sem terra";
                default:return "Sem falha";
            }
        }
        public string Repair(State s,Branch b)
        {
            if(!b.Isolated||b.Problem==Fault.None) return "Isole o setor com falha antes do reparo";
            if(!s.Take(Module)) return "Falta um módulo predial";
            b.Problem=Fault.None;
            b.Affected=-1;
            b.Event=Time+" • Módulo substituído";
            return b.Event;
        }

        public static int Metres(int slot) => 2+slot%4+slot/4;
        public static string Kit(Branch b) => b.Id=="outlets"?Outlet:Lamp;
        public static int Cost(Branch b,int slot) => Catalog.Items[Kit(b)].Price+Catalog.Items[Module].Price+Metres(slot)*Catalog.Items[Wire].Price;
        public string Install(State s,Branch b,int slot,string item,bool blocked=false)
        {
            if(!b.Isolated||b.Problem!=Fault.None) return "É preciso isolar e corrigir falhas primeiro";
            if(slot<0||slot>=8||blocked||b.Routes.Contains(slot)) return "Posição indisponível";
            if(item!=Kit(b)) return "Kit incompatível com este setor";
            int metres=Metres(slot);
            if(s.Count(item)<1||s.Count(Module)<1||s.Count(Wire)<metres) return "Confira os itens da mochila";
            s.Take(item);
            s.Take(Module);
            s.Take(Wire,metres);
            b.Routes.Add(slot);
            return "Instalação confirmada • setor ainda isolado";
        }
        public string Remove(State s,Branch b,int slot)
        {
            if(!b.Isolated||b.Problem!=Fault.None||!b.Routes.Remove(slot)) return "Isole e repare antes de desmontar";
            s.Give(Kit(b)); s.Give(Module); s.Give(Wire,Metres(slot));
            return "Kit íntegro recuperado";
        }

        public int ContractCost => Catalog.Items[Lamp].Price+Catalog.Items[Module].Price+
            Catalog.Items[Switch].Price+2*Catalog.Items[Wire].Price;
        public int Payment(int client) => (int)Math.Ceiling(2.5*ContractCost)+Bonuses[client];

        public string TestOrder(int client)
        {
            if(client<0||client>=4||Contracts[client]!=1) return "Aceite o pedido antes do ensaio";
            // Acceptance runs use an independent copy of a standard property.
            var trial=new State();
            var g=trial.Grid;
            var front=g.Get("front");
            var garage=g.Get("garage");
            bool passed=false;
            switch(client)
            {
                case 0:
                    g.Toggle(trial,front);
                    passed=front.Light();
                    g.Toggle(trial,front);
                    passed&=!front.Light();
                    break;
                case 1:
                    g.Toggle(trial,garage);
                    var outlets=g.Get("outlets");
                    g.Inject(trial,outlets,Fault.Short);
                    passed=outlets.Breaker&&garage.Light();
                    break;
                case 2:
                    trial.Clock=1320; g.Tick(trial,0);
                    passed=front.Light();
                    trial.Clock=720; g.Tick(trial,0);
                    passed&=!front.Light();
                    break;
                case 3:
                    g.Inject(trial,garage,Fault.Leakage);
                    passed=garage.Differential&&front.Differential;
                    g.Isolate(garage); trial.Give(Module); g.Repair(trial,garage); g.Isolate(garage);
                    g.Reset(garage);
                    passed&=!garage.Differential&&!front.Differential;
                    g.TestDR(garage);
                    passed&=garage.Differential&&front.Differential;
                    break;
            }
            if(!passed) return "Ensaio não aprovado";
            Contracts[client]=2;
            return "Ensaio aprovado na rede de teste";
        }
        public bool Deliver(State s,int client,int expected)
        {
            if(client<0||client>=4||Contracts[client]!=2||Payment(client)!=expected||
               s.Count(Lamp)<1||s.Count(Switch)<1||s.Count(Module)<1||s.Count(Wire)<2) return false;
            s.Take(Lamp); s.Take(Switch); s.Take(Module); s.Take(Wire,2);
            s.Cash+=expected;
            Contracts[client]=3;
            return true;
        }
    }
}
