using System;
using System.Collections.Generic;

namespace Oficina
{
    public struct Reading
    {
        public double V, Ma;
        public string Status;
        public bool Active;

        public Reading(double voltage, double amps, string status)
        {
            V = Math.Abs(voltage);
            Ma = Math.Round(Math.Abs(amps) * 10000, MidpointRounding.AwayFromZero) / 10;
            Status = status;
            Active = Ma > 0;
        }

        public override string ToString() => $"{V:0.00} V   {Ma:0.0} mA   •   {Status ?? "Sem alimentação"}";
    }

    // Bancada isolada de 6 V CC. Apenas os fios unem nós. A estrutura mecânica
    // do móvel não cria atalhos elétricos entre os componentes fixados nele.
    public static class Circuit
    {
        public const double Step = 0.05;
        const double Supply = 6, Contact = 0.001, Capacitance = 0.001;
        const int NodeLimit = 68, IterationLimit = 20;

        static readonly Dictionary<string,string> Ratings = new Dictionary<string,string>
        {
            ["Bateria"]="6 V CC  •  proteção a 600 mA",
            ["Interruptor"]="Chave liga/desliga  •  contato mantido",
            ["Botão"]="Normalmente aberto  •  pulso de 1 segundo",
            ["Motor"]="6 V  •  200 mA nominais",
            ["Fusível"]="Rearmável  •  abre acima de 250 mA",
            ["Diodo"]="Retificador  •  queda direta de 0,6 V",
            ["LED"]="Amarelo  •  2 V  •  use resistor em série",
            ["LED verde"]="Verde  •  2,2 V  •  use resistor em série",
            ["LED azul"]="Azul  •  3,2 V  •  use resistor em série",
            ["Resistor"]="220 Ω  •  ±5%  •  faixa final dourada",
            ["Resistor 470 Ω"]="470 Ω  •  ±5%  •  faixa final dourada",
            ["Resistor 1 kΩ"]="1.000 Ω  •  ±5%  •  faixa final dourada",
            ["Conector"]="Ponte de dois terminais",
            ["Placa"]="Placa com trilha condutora entre os bornes",
            ["Lâmpada"]="Incandescente  •  6 V  •  0,6 W",
            ["Buzzer"]="Campainha ativa  •  6 V  •  som a partir de 3 V",
            ["LDR"]="Sensor de luz  •  500 Ω a 100 kΩ",
            ["Reostato"]="Resistência ajustável de 0 a 1 kΩ",
            ["Capacitor"]="Eletrolítico  •  1.000 µF  •  16 V  •  polarizado",
        };

        public static string Label(string item) => Ratings.TryGetValue(item,out var label) ? label : "";
        public static bool IsModule(string item) => item!=null && Ratings.ContainsKey(item);
        public static bool IsLed(string item) => item=="LED" || item=="LED azul" || item=="LED verde";
        public static bool IsResistor(string item) => item=="Resistor" || item=="Resistor 470 Ω" || item=="Resistor 1 kΩ";

        public static double Ohms(Part p)
        {
            double level = Math.Min(1, Math.Max(0, p.Setting));
            switch (p.Item)
            {
                case "Resistor": return 220;
                case "Resistor 470 Ω": return 470;
                case "Resistor 1 kΩ": return 1000;
                case "Reostato": return level * 1000;
                case "LDR": return 100000 * Math.Pow(0.005, level);
                case "Lâmpada": return 60;
                case "Motor": return 30;
                case "Buzzer": return 200;
                case "Capacitor": return Step / Capacitance;
                default: return Contact;
            }
        }

        // Duas uniões disjuntas. Uma identifica as ilhas, outra os terminais
        // equipotenciais em cada ilha, com índices densos até em partidas antigas.
        sealed class Sets
        {
            readonly int[] parent;
            public Sets(int count)
            {
                parent = new int[count];
                for (int i = 0; i < count; i++) parent[i] = i;
            }
            public int Root(int i)
            {
                while (parent[i] != i) i = parent[i] = parent[parent[i]];
                return i;
            }
            public void Join(int i, int j) => parent[Root(i)] = Root(j);
        }

        // Observações, cotações e exportação não avançam os relógios.
        public static Dictionary<int,Reading> Evaluate(State s, bool advance=false)
        {
            var output = new Dictionary<int,Reading>();
            var index = new Dictionary<int,int>();
            var modules = new List<Part>();
            foreach (var part in s.Parts)
            {
                if (!IsModule(part.Item)) continue;
                if (advance && part.Item=="Botão" && part.On)
                {
                    part.Pulse = Math.Max(0, part.Pulse - Step);
                    if (part.Pulse < 1e-7) { part.On = false; part.Pulse = 0; }
                }
                index.Add(part.Id, modules.Count);
                modules.Add(part);
            }
            if (modules.Count==0) return output;
            var islands = new Sets(modules.Count);
            var terminals = new Sets(modules.Count * 2);
            foreach (var wire in s.Links)
            {
                if (wire.Type!="Fio" || !index.TryGetValue(wire.A, out int a) ||
                    !index.TryGetValue(wire.B, out int b) || (uint)wire.Pa>1 || (uint)wire.Pb>1) continue;
                islands.Join(a,b);
                terminals.Join(2*a + wire.Pa, 2*b + wire.Pb);
            }
            var groups = new Dictionary<int,List<int>>();
            for (int i = 0; i < modules.Count; i++)
            {
                int key = islands.Root(i);
                if (!groups.TryGetValue(key, out var group)) groups.Add(key,group=new List<int>());
                group.Add(i);
            }
            foreach (var group in groups.Values)
            {
                string fault = Solve(modules,group,terminals,output,advance);
                if (fault == null) continue;
                foreach (int i in group)
                {
                    Part p = modules[i];
                    output[p.Id] = new Reading(p.Item=="Bateria" ? Supply :
                        p.Item=="Capacitor" ? p.Voltage : 0,0,fault);
                }
            }
            return output;
        }

        sealed class Branch
        {
            public Part Part;
            public int A, B;
            public bool Closed, Polar;
            public double R, Drop, Voltage, Current;

            public Branch(Part part,int a,int b)
            {
                Part = part;
                A = a;
                B = b;
                R = Math.Max(Contact,Ohms(part));
                Closed = part.On || (part.Item!="Interruptor" && part.Item!="Botão");
                Polar = IsLed(part.Item) || part.Item=="Diodo" || part.Item=="Buzzer";
                switch (part.Item)
                {
                    case "LED": Drop = 2; break;
                    case "LED verde": Drop = 2.2; break;
                    case "LED azul": Drop = 3.2; break;
                    case "Diodo": Drop = .6; break;
                    // Euler implícito. Modelo equivalente série com a tensão
                    // do passo anterior e uma resistência de Δt / C.
                    case "Capacitor": Drop = part.Voltage; break;
                }
            }

            public Reading Read(bool advance)
            {
                string name = Part.Item;
                var r = new Reading(Voltage,Current,"Sem corrente");
                if (r.Active) r.Status = "Em operação";
                if (!Closed)
                {
                    if (name=="Fusível") r.Status = "Fusível desarmado";
                    else if (name=="Botão" || name=="Interruptor") r.Status = name+" aberto";
                    else if (Voltage<0) r.Status = "Polaridade invertida";
                }
                if (name=="Capacitor")
                {
                    double target = Math.Max(0,Math.Min(Supply,Voltage));
                    if (Math.Abs(target-Drop)<1e-7) target = Drop;
                    if (advance) Part.Voltage = target;
                    r.V = Part.Voltage;
                    r.Status = Math.Abs(target-Drop)<1e-5 ? "Carga estável" :
                        target>Drop ? "Carregando" : "Descarregando";
                }
                else if (name=="Buzzer" && Voltage<2.99999)
                {
                    if (r.Active) r.Status = "Tensão insuficiente";
                    r.Active = false;
                }
                else if (name=="Lâmpada" && r.V<0.6) r.Active = false;
                return r;
            }
        }

        static string Solve(List<Part> modules,List<int> group,Sets terminals,
            Dictionary<int,Reading> result,bool advance)
        {
            int high=-1, low=-1, cells=0;
            bool hasCapacitor=false;
            var map = new Dictionary<int,int>();
            int Node(int terminal)
            {
                int root = terminals.Root(terminal);
                if (!map.TryGetValue(root,out int node)) map.Add(root,node=map.Count);
                return node;
            }

            var loads = new List<Branch>();
            foreach (int i in group)
            {
                Part part = modules[i];
                int a=Node(i*2), b=Node(i*2+1);
                if (map.Count>NodeLimit) return "Rede complexa";
                if (part.Item=="Bateria")
                {
                    if (a==b) return "Curto na bateria";
                    if (cells>0 && (high!=a || low!=b)) return "Use baterias em paralelo (+ com +)";
                    cells++;
                    high=a;
                    low=b;
                }
                else
                {
                    hasCapacitor |= part.Item=="Capacitor";
                    loads.Add(new Branch(part,a,b));
                }
            }
            if (cells==0 && !hasCapacitor) return "Sem alimentação";
            if (low<0) low=Node(group[0]*2+1);
            bool tripped=false;
            var matrix = new double[map.Count,map.Count+1];
            var volts = new double[map.Count];
            for (int iteration=0;iteration<IterationLimit;iteration++)
            {
                if (!Voltages(matrix,volts,loads,high,low)) return "Rede complexa";
                bool changed=false;
                foreach (var e in loads)
                {
                    e.Voltage = volts[e.A]-volts[e.B];
                    e.Current = e.Closed ? (e.Voltage-e.Drop)/e.R : 0;
                    if (e.Polar && (e.Closed ? e.Current< -1e-11 : e.Voltage>e.Drop+1e-8))
                    {
                        changed=true;
                        e.Closed=!e.Closed;
                    }
                }
                if (changed) continue;
                foreach (var e in loads)
                {
                    if (e.Part.Item!="Fusível" || Math.Abs(e.Current)<=0.2500001) continue;
                    e.Closed=false;
                    tripped=changed=true;
                }
                if (changed) continue;
                double total=0;
                foreach (var e in loads)
                {
                    if (e.Part.Item=="Capacitor" && e.Voltage<-.01) return "Capacitor invertido";
                    if (IsLed(e.Part.Item) && e.Current>.0300001) return "Curto ou sobrecarga no LED";
                    if (e.A==high) total+=e.Current;
                    if (e.B==high) total-=e.Current;
                }
                if (total>.6000001) return "Curto ou sobrecarga";
                string status = tripped ? "Fusível desarmado" : total>.00005 ? "Em operação" : "Circuito aberto";
                foreach (int i in group)
                    if (modules[i].Item=="Bateria")
                        result[modules[i].Id]=new Reading(Supply,total/cells,status);
                foreach (var e in loads) result[e.Part.Id]=e.Read(advance);
                return null;
            }
            return "Rede complexa";
        }

        // Lei dos nós com 0,1 nS de fuga para estabilizar os terminais flutuantes.
        static bool Voltages(double[,] a,double[] values,List<Branch> loads,int high,int low)
        {
            int n=values.Length;
            Array.Clear(a,0,a.Length);
            for (int i=0;i<n;i++) a[i,i]=1e-10;
            foreach (var e in loads)
            {
                if (!e.Closed || e.A==e.B) continue;
                double g=1/e.R;
                a[e.A,e.A]+=g; a[e.B,e.B]+=g;
                a[e.A,e.B]-=g; a[e.B,e.A]-=g;
                a[e.A,n]+=e.Drop*g;
                a[e.B,n]-=e.Drop*g;
            }
            for (int j=0;j<=n;j++)
            {
                a[low,j]=low==j ? 1 : 0;
                if (high>=0) a[high,j]=high==j ? 1 : 0;
            }
            if (high>=0) a[high,n]=Supply;

            // Eliminação com pivotamento parcial, seguida de substituição reversa.
            for (int k=0;k<n;k++)
            {
                int pivot=k;
                for (int i=k+1;i<n;i++) if (Math.Abs(a[i,k])>Math.Abs(a[pivot,k])) pivot=i;
                if (Math.Abs(a[pivot,k])<1e-14) return false;
                if (pivot!=k)
                    for (int j=k;j<=n;j++)
                    {
                        double swap=a[k,j]; a[k,j]=a[pivot,j]; a[pivot,j]=swap;
                    }
                for (int i=k+1;i<n;i++)
                {
                    double ratio=a[i,k]/a[k,k];
                    if (ratio==0) continue;
                    for (int j=k+1;j<=n;j++) a[i,j]-=ratio*a[k,j];
                }
            }
            for (int i=n-1;i>=0;i--)
            {
                double v=a[i,n];
                for (int j=i+1;j<n;j++) v-=a[i,j]*values[j];
                values[i]=v/a[i,i];
            }
            return true;
        }
    }
}
