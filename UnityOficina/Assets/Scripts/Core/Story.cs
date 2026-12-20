// Um pedido descreve o resultado. Os modelos são apenas sugestões de montagem.
using System;
using System.Collections.Generic;
using System.Linq;

namespace Oficina
{
    public sealed class Mission
    {
        public readonly string Id, Person, Name, Description, Dialogue, Memory;
        public readonly int Bonus;

        public Mission(string id, string person, string name, int bonus, string description, string dialogue, string memory)
        {
            Id = id; Person = person; Name = name; Bonus = bonus;
            Description = description; Dialogue = dialogue; Memory = memory;
        }
    }

    public static class Story
    {
        public const string Preface = "A noite das coisas consertadas\nNa capa do caderno da tia há sete marcas de caneca. Na primeira página, uma mesa na garagem e um convite.\n“Traga uma coisa quebrada e uma cadeira. Quem chegar de mãos vazias põe o café. Sábado, depois que os postes acenderem.”";
        public static readonly string[] Endings =
        {
            "Abrir a oficina ao bairro", "Montar uma exposição", "Manter a casa como refúgio"
        };

        public static readonly List<Mission> All = new List<Mission>
        {
            new Mission("L1","Lia","Prateleira de Lia",420,
                "Fixe dois apoios sob uma tábua horizontal de pelo menos 800 × 250 mm. Lixe ou pinte a superfície.",
                "Sua tia sabia achar uma arruela pelo barulho do pote. Eu ainda preciso de etiquetas.",
                "Lia põe três potes na prateleira. Um deles ainda tem a letra da sua tia."),
            new Mission("C1","Caio","Suporte de Caio",850,
                "Solde duas peças de aço a 90° (±5°), fure uma e espere as duas esfriarem até 45 °C.",
                "O sete caiu três vezes. Na quarta, ela me ensinou a fazer o suporte.",
                "Caio ergue a placa. O sete fica firme pela primeira vez em anos."),
            new Mission("N1","Nina","Luminária de Nina",1250,
                "Acenda o LED amarelo com interruptor e resistor em série. Meça entre 15 e 22 mA.",
                "Há um desenho no caderno que só aparece se a luz vier de lado.",
                "Nina ilumina o papel. As marcas de caneca formam o mapa das casas."),
            new Mission("R1","Rui","Ventilador de Rui",1050,
                "Ligue um motor de 6 V por uma chave. A hélice precisa girar entre 180 e 220 mA e parar ao desligar.",
                "O rádio esquentava na bancada. Sua tia fez um ventilador com um motor de brinquedo.",
                "O vento vira a página. Há quatro assinaturas no canto da folha."),
            new Mission("L2","Lia","Banco da quinta cadeira",520,
                "Repare o banco com a chave e um parafuso. Deixe o assento nivelado.",
                "Na última foto da garagem há cinco lugares. Quem sentava no meio?",
                "Lia experimenta o assento. “Ficou firme. Falta decidir de que lado você quer sentar.”"),
            new Mission("C2","Caio","Luz da placa 07",1400,
                "Acenda uma lâmpada de 6 V com chave e fusível em série. Corrente de 95 a 105 mA.",
                "A antiga placa só se via de dia. Queria enxergá-la na volta do trabalho.",
                "Caio aponta o sete iluminado. “As outras seis marcas foram os sábados que levamos para arrumar a porta.”"),
            new Mission("R2","Rui","Rádio da garagem",780,
                "Restaure o contato do rádio com o ferro de solda e estanho.",
                "Guardei o rádio porque o chiado foi a última coisa que funcionou.",
                "“Espera o terceiro acorde.” Rui bate na caneca. “Era sua tia marcando o tempo com a colher.”"),
            new Mission("L3","Lia","Campainha de balcão",1200,
                "Ligue um botão momentâneo ao buzzer de 6 V. Ele deve soar por um segundo e voltar ao silêncio.",
                "Se a porta estiver aberta, como vou avisar que o café chegou?",
                "Lia aperta o botão. O primeiro toque anuncia uma bandeja de pão quente."),
            new Mission("N2","Nina","Detector de sombra",1650,
                "Use LED verde, LDR e resistor de 470 Ω em série. O ensaio compara o claro (>3 mA) e a sombra (<0,1 mA).",
                "Tem uma página que só faz sentido se você cobrir metade do desenho com a mão.",
                "“Olha só, faça sombra!” Nina dobra a folha. A árvore desenhada coincide com a janela da garagem."),
            new Mission("R3","Rui","Luz de sintonia",1850,
                "Combine LED azul, resistor de 220 Ω e reostato. O ensaio exige variação de 8 mA ou mais.",
                "À noite bastava uma luzinha azul para achar a estação certa.",
                "Rui gira o controle devagar. A luz baça lembra os antigos sábados de música."),
            new Mission("N3","Nina","O segundo escondido",2100,
                "Use chave, resistor de 1 kΩ e capacitor de 1.000 µF. Do zero, atingir 3,5–4 V em 1 s e mais de 5,5 V em 3 s.",
                "Ela desenhou uma ampulheta ao lado da bateria. Será que dá para guardar um segundo?",
                "Nina anota a curva de carga junto da ampulheta. No verso está escrito “tempo de experimentar”."),
            new Mission("C3","Caio","Mesa do encontro",1600,
                "Pinte um tampo horizontal sobre quatro pernas presas, uma por quadrante. Desnível máximo de 10 mm.",
                "A mesa tinha um pé mais curto. Todo sábado sumia um pedaço de jornal.",
                "Caio guarda o jornal inteiro. Hoje a mesa não balança.")
        };

        // Serviços repetíveis, inclusive pedidos antigos identificados pelo morador.
        public static readonly List<Mission> Services = new List<Mission>
        {
            Service("Lia","Prateleira",420,"Duas peças de madeira unidas e com acabamento."),
            Service("Caio","Suporte de aço",850,"Duas peças de metal soldadas e pelo menos um furo."),
            Service("Nina","Luminária",1250,"LED em funcionamento com chave e resistor."),
            Service("Rui","Ventilador",1050,"Motor em funcionamento com chave.")
        };

        static Mission Service(string who,string title,int amount,string goal)
            => new Mission(who,who,title,amount,goal,"Posso encomendar mais um projeto?",who+" recebeu o projeto.");

        public static Mission Get(string id) => All.Find(m => m.Id == id) ?? Services.Find(m => m.Id == id);
        public static List<Mission> ByPerson(string person) => All.FindAll(m => m.Person == person);

        public static string Note(State s)
        {
            int n = All.Count(m => s.Done.Contains(m.Id));
            if (n == 0) return Preface;
            if (s.Ending != 0) return "Já tem cadeira. Traga o que quiser aprender.";
            return n == All.Count ? "As doze lembranças estão reunidas. Hoje, a garagem é sua." :
                "Há quatro assinaturas no caderno. “A quinta cadeira fica para quem abrir a porta.”";
        }

        public static string Accept(State s,string missionId)
        {
            Mission mission = Get(missionId);
            if (mission == null) return "Encomenda desconhecida.";
            if (s.Jobs.Remove(missionId))
            {
                if (s.Tracked == missionId) s.Tracked = "";
                return "Pedido cancelado. O projeto continua seu.";
            }
            if (s.Done.Contains(missionId)) return "Lembrança já guardada no caderno.";
            s.Jobs.Add(missionId);
            s.Tracked = missionId;
            return mission.Person + " • " + mission.Description;
        }

        public static string Finish(State s,int ending)
        {
            if (ending < 1 || ending > 3) return "Escolha como terminar o encontro.";
            s.Ending = ending;
            if (ending == 3) s.Tracked = "";
            string scene = ending == 1 ? "Sábado de consertos. Os vizinhos chegam com peças usadas e deixam um lugar para o próximo visitante."
                         : ending == 2 ? "A luz da garagem destaca as peças. Uma foto da exposição fica entre as páginas."
                         : "A casa amanhece quieta. O café fica pronto enquanto você lê o último bilhete da sua tia.";
            return scene + "\n" + Note(s);
        }

        static Plan Furniture(Mission m)
        {
            var plan = new Plan { Name = m.Id + " · " + m.Name };
            Part Add(string name,float x,float y,float z,float angle = 0)
            {
                Part p = Catalog.Make(name);
                p.Id = plan.Parts.Count + 1;
                p.Pos = new V(x,y,z);
                p.Rot = new V(0,0,angle);
                plan.Parts.Add(p);
                return p;
            }
            void Join(Part other, bool weld = false)
            {
                var l = new Link { A = 1, B = other.Id, Type = weld ? "Solda" : "Parafuso" };
                l.Used.Add(new Stock(weld ? "Eletrodo" : "Parafuso",1));
                l.Cost = Workshop.MaterialCost(l.Used);
                plan.Links.Add(l);
            }
            if (m.Id == "L2" || m.Id == "R2") Add(m.Id == "L2" ? "Banco" : "Rádio",0,0,0);
            else if (m.Id == "C1")
            {
                Add("Barra",0,0,0);
                Join(Add("Barra",-.54f,.607f,0,90),true);
            }
            else
            {
                bool table = m.Id == "C3";
                Part board = Add(table ? "Painel" : "Tábua",0,0,0);
                foreach (float x in new[]{-.48f,.48f})
                    foreach (float z in table ? new[]{-.31f,.31f} : new[]{0f})
                        Join(Add("Ripa",x,-board.Size.Y/2-.502f,z,90));
            }
            plan.Needs = Workshop.Needs(plan);
            return plan;
        }

        public static List<Plan> Examples()
        {
            var plans = new List<Plan>();
            foreach (Mission m in All)
            {
                string name = m.Id + " · " + m.Name;
                switch (m.Id)
                {
                    case "N1": plans.Add(Patterns.Series(name,"Bateria","Interruptor","Resistor","LED")); break;
                    case "R1": plans.Add(Patterns.Series(name,"Bateria","Interruptor","Motor")); break;
                    case "C2": plans.Add(Patterns.Series(name,"Bateria","Fusível","Interruptor","Lâmpada")); break;
                    case "L3": plans.Add(Patterns.Series(name,"Bateria","Botão","Buzzer")); break;
                    case "N2": plans.Add(Patterns.Series(name,"Bateria","LDR","Resistor 470 Ω","LED verde")); break;
                    case "R3": plans.Add(Patterns.Series(name,"Bateria","Reostato","Resistor","LED azul")); break;
                    case "N3": plans.Add(Patterns.Series(name,"Bateria","Interruptor","Resistor 1 kΩ","Capacitor")); break;
                    default: plans.Add(Furniture(m)); break;
                }
            }
            return plans;
        }

        public static string Hint(State state, int id,string job)
        {
            Mission mission=Get(job);
            if (mission==null) return "Encomenda desconhecida.";
            var group = Project(state,id);
            return Meets(group,job,Circuit.Evaluate(group)) ? "" : mission.Description;
        }

        internal static State Project(State s,int id)
        {
            var copy = new State();
            if (s.Find(id) == null) return copy;
            var parts = s.Group(id);
            var ids = new HashSet<int>(parts.Select(p => p.Id));
            copy.Parts = parts.Select(p => p.Copy()).ToList();
            copy.Links = s.Links.Where(l => ids.Contains(l.A) && ids.Contains(l.B)).Select(l => l.Copy()).ToList();
            return copy;
        }

        static bool Horizontal(Part p) => Math.Abs(new V(0,1,0).Rot(p.Rot).Y) >= .99619;
        static bool Steel(Part p) => p.Item == "Aço" || p.Item == "Barra" || p.Item == "Inox" || p.Item == "Tubo";

        static bool SquareJoint(State g, Link l)
        {
            if (l.Type != "Solda") return false;
            Part a=g.Find(l.A), b=g.Find(l.B);
            if (!Steel(a) || !Steel(b) || a.Heat > 45 || b.Heat > 45 || a.Holes+b.Holes==0) return false;
            V axis = new V(1,0,0).Rot(b.Rot).Inv(a.Rot);
            return Math.Abs(axis.X) <= .08716;
        }

        // A altura extrema é a projeção da caixa orientada no eixo vertical.
        static float VerticalRadius(Part p)
        {
            V up = new V(0,1,0).Inv(p.Rot);
            return (Math.Abs(up.X)*p.Size.X + Math.Abs(up.Y)*p.Size.Y + Math.Abs(up.Z)*p.Size.Z)*.5f;
        }

        static bool FurnitureReady(State g, bool table)
        {
            foreach (var top in g.Parts)
            {
                if (!Horizontal(top) || (table ? string.IsNullOrEmpty(top.Paint) :
                    (!top.Sanded && string.IsNullOrEmpty(top.Paint) && !top.Polished) ||
                    Math.Max(top.Size.X,top.Size.Z)<.8f || Math.Min(top.Size.X,top.Size.Z)<.25f)) continue;
                var supports=new HashSet<int>();
                var corners=new HashSet<int>();
                float lo=float.MaxValue, hi=float.MinValue;
                foreach (var link in g.Links)
                {
                    if (link.Type=="Fio" || (link.A!=top.Id && link.B!=top.Id)) continue;
                    int id=link.A==top.Id ? link.B : link.A;
                    if (!supports.Add(id)) continue;
                    Part leg=g.Find(id);
                    V offset=(leg.Pos-top.Pos).Inv(top.Rot);
                    float radius=VerticalRadius(leg);
                    if (Math.Abs(offset.X)>top.Size.X*.5f+.012f || Math.Abs(offset.Z)>top.Size.Z*.5f+.012f ||
                        Math.Abs((leg.Pos.Y+radius)-(top.Pos.Y-VerticalRadius(top)))>.013f ||
                        radius<.03f || leg.Pos.Y>=top.Pos.Y) { supports.Remove(id); continue; }
                    if (!table && supports.Count>=2) return true;
                    if (Math.Abs(offset.X)<.01f || Math.Abs(offset.Z)<.01f || radius < .10f) continue;
                    corners.Add((offset.X>0?1:0)+(offset.Z>0?2:0));
                    lo=Math.Min(lo,leg.Pos.Y-radius);
                    hi=Math.Max(hi,leg.Pos.Y-radius);
                }
                if (table && corners.Count==4 && hi-lo<=.01001f) return true;
            }
            return false;
        }

        // Simula uma cópia isolada. Desconectar um componente só vale como
        // prova se a carga observada deixar de funcionar sem ele.
        static bool Prove(State g,string output,Dictionary<int,Reading> baseline,double min,double max,params string[] controls)
        {
            var loads = g.Parts.Where(p => (p.Item==output || output=="*" &&
                (p.Item=="LED" || p.Item=="LED verde" || p.Item=="LED azul")) &&
                baseline.TryGetValue(p.Id,out var reading) && reading.Ma>=min && reading.Ma<=max && reading.Active).ToList();
            if (loads.Count==0) return false;
            foreach (string type in controls)
            {
                bool IsControl(Part p) => type=="Ω" ? p.Item.StartsWith("Resistor",StringComparison.Ordinal) : p.Item==type;
                if (!g.Parts.Any(p => IsControl(p) && baseline.TryGetValue(p.Id,out var r) && r.Ma>0)) return false;
                var test=Project(g,loads[0].Id);
                if (type=="Interruptor")
                {
                    foreach (var p in test.Parts.Where(IsControl)) p.On=false;
                }
                else
                {
                    var omit = new HashSet<int>(test.Parts.Where(IsControl).Select(p => p.Id));
                    test.Links.RemoveAll(l => omit.Contains(l.A) || omit.Contains(l.B));
                }
                var off=Circuit.Evaluate(test);
                loads.RemoveAll(p => off.TryGetValue(p.Id,out var r) && r.Ma>0);
                if (loads.Count==0) return false;
            }
            return true;
        }

        static bool Sensor(State test,bool light)
        {
            string type=light?"LDR":"Reostato", load=light?"LED verde":"LED azul";
            if (!test.Parts.Any(p=>p.Item==type)) return false;
            foreach(var p in test.Parts.Where(p=>p.Item==type)) p.Setting=0;
            var start=Circuit.Evaluate(test);
            foreach(var p in test.Parts.Where(p=>p.Item==type)) p.Setting=1;
            var end=Circuit.Evaluate(test);
            foreach (var p in test.Parts.Where(p=>p.Item==load))
            {
                if (!start.TryGetValue(p.Id,out var a) || !end.TryGetValue(p.Id,out var b)) continue;
                if (light ? a.Ma>=.1 || b.Ma<=3 : a.Ma-b.Ma<8 || b.Ma<=0) continue;
                var bright=light?end:start;
                if (!light) foreach(var dial in test.Parts.Where(x=>x.Item==type)) dial.Setting=0;
                var selected=bright.Where(kv=>kv.Key==p.Id || test.Find(kv.Key).Item!=load)
                    .ToDictionary(kv=>kv.Key, kv=>kv.Value);
                if (Prove(test,load,selected,light?3:8,30,light?"Resistor 470 Ω":"Resistor")) return true;
            }
            return false;
        }

        static bool Chime(State test)
        {
            var buttons=test.Parts.Where(p=>p.Item=="Botão").ToList();
            if (buttons.Count==0) return false;
            foreach(var p in buttons) { p.On=false; p.Pulse=0; }
            var off=Circuit.Evaluate(test);
            var loads=test.Parts.Where(p=>p.Item=="Buzzer" && (!off.TryGetValue(p.Id,out var r) || !r.Active)).ToList();
            foreach(var p in buttons) { p.On=true; p.Pulse=1; }
            for (int i=0; i<20 && loads.Count>0; i++)
            {
                var pressed=Circuit.Evaluate(test);
                loads.RemoveAll(p=>!pressed.TryGetValue(p.Id,out var r) || !r.Active);
                Circuit.Evaluate(test,true);
            }
            var final=Circuit.Evaluate(test);
            return loads.Any(p=>!final.TryGetValue(p.Id,out var r) || !r.Active);
        }

        static bool Timing(State test)
        {
            var caps=test.Parts.Where(p=>p.Item=="Capacitor").ToList();
            if (caps.Count==0 || !test.Parts.Any(p=>p.Item=="Interruptor")) return false;
            foreach(var c in caps) c.Voltage=0;
            foreach(var p in test.Parts.Where(p=>p.Item=="Interruptor")) p.On=false;
            for(int i=0;i<5;i++) Circuit.Evaluate(test,true);
            caps.RemoveAll(c=>c.Voltage>.01);
            foreach(var p in test.Parts.Where(p=>p.Item=="Interruptor")) p.On=true;
            if (!test.Parts.Any(p=>p.Item=="Resistor 1 kΩ")) return false;
            var noR=Project(test,test.Parts[0].Id);
            noR.Links.RemoveAll(l=>noR.Find(l.A).Item=="Resistor 1 kΩ" || noR.Find(l.B).Item=="Resistor 1 kΩ");
            for (int i=0; i<60 && caps.Count>0; i++)
            {
                Circuit.Evaluate(test,true);
                if (i==19)
                {
                    caps.RemoveAll(c=>c.Voltage<3.5 || c.Voltage>4);
                    Circuit.Evaluate(noR,true);
                    caps.RemoveAll(c=>noR.Find(c.Id).Voltage>.01);
                }
            }
            return caps.Any(c=>c.Voltage>5.5);
        }

        internal static bool Meets(State g,string job,Dictionary<int,Reading> readings)
        {
            var parts=g.Parts;
            if (parts.Count==0) return false;
            switch(job)
            {
                case "L1": return FurnitureReady(g,false);
                case "C1": return g.Links.Any(l=>SquareJoint(g,l));
                case "R1": return Prove(g,"Motor",readings,180,220,"Interruptor");
                case "N1": return Prove(g,"LED",readings,15,22,"Interruptor","Ω");
                case "L2": return parts.Any(p=>p.Item=="Banco" && p.Repaired && Horizontal(p));
                case "R2": return parts.Any(p=>p.Item=="Rádio" && p.Repaired);
                case "L3": return Chime(Project(g,parts[0].Id));
                case "C2": return Prove(g,"Lâmpada",readings,95,105,"Interruptor","Fusível");
                case "R3": return Sensor(Project(g,parts[0].Id),false);
                case "N2": return Sensor(Project(g,parts[0].Id),true);
                case "N3": return Timing(Project(g,parts[0].Id));
                case "C3": return FurnitureReady(g,true);
                case "Lia": return parts.Count(p=>Catalog.Items[p.Item].Kind=="Madeira")>=2 && parts.Any(p=>p.Quality>0);
                case "Caio": return parts.Count(p=>Catalog.Items[p.Item].Kind=="Metal")>=2 &&
                    g.Links.Any(l=>l.Type=="Solda") && parts.Any(p=>p.Holes>0);
                case "Rui": return Prove(g,"Motor",readings,.01,600,"Interruptor");
                case "Nina": return Prove(g,"*",readings,.01,30,"Interruptor","Ω");
                default: return false;
            }
        }
    }
}
