using System;
using System.Collections.Generic;
using System.Linq;

namespace Oficina
{
    public static class Workshop
    {
        public static string Buy(State s, string item, int amount)
        {
            if (amount < 1 || !Catalog.Items.TryGetValue(item,out var spec)) return "Compra inválida";
            long price = (long)amount * spec.Price;
            if (price > s.Cash || amount > int.MaxValue - s.Count(item)) return "Saldo ou espaço insuficiente";
            s.Give(item,amount);
            s.Cash -= (int)price;
            return $"Compra de {amount} × {item} • saldo $ {s.Cash}";
        }

        public static string Transfer(State s, string item, int amount, bool deposit)
        {
            var from = deposit ? s.Bag : s.Storage;
            var to = deposit ? s.Storage : s.Bag;
            int stock = State.Amount(from,item);
            if (amount <= 0 || amount > stock || amount > int.MaxValue - State.Amount(to,item))
                return "Confira a quantidade";
            if (deposit && stock == amount && (s.Tool == item || s.Gear.Contains(item)))
                return "Retire o equipamento antes de guardar";
            State.Add(from,item,-amount);
            State.Add(to,item,amount);
            return $"{amount} × {item} • {(deposit ? "depósito" : "mochila")}";
        }

        public static string Equip(State s, string item)
        {
            if (string.IsNullOrEmpty(item)) { s.Tool = ""; return "Mãos livres"; }
            if (s.Count(item) < 1 || !Catalog.Items.TryGetValue(item,out var spec)) return "Item indisponível";
            if (spec.Kind == "Ferramentas")
            {
                s.Tool = s.Tool == item ? "" : item;
                return s.Tool == "" ? "Mãos livres" : "Em mãos • " + item;
            }
            if (spec.Kind != "Proteção") return "Selecione ferramenta ou proteção";
            if (s.Gear.Remove(item)) return "Retirado • " + item;
            s.Gear.Add(item);
            return "Equipado • " + item;
        }

        public static string Maintain(State s, string tool)
        {
            if (s.Count(tool) < 1 || Catalog.Items[tool].Kind != "Ferramentas") return "Ferramenta indisponível";
            s.Wear.RemoveAll(row=>row.Item==tool);
            return "Manutenção concluída • " + tool;
        }

        public static int MaterialCost(List<Stock> items) =>
            items.Sum(x=>checked(Catalog.Items[x.Item].Price*x.Count));

        // Somente materiais consumidos. Ferramentas e proteção permanecem com o jogador.
        static bool Consume(State s, List<Stock> needs)
        {
            foreach (var n in needs)
                if (n.Count <= 0 || n.Count > s.Count(n.Item)) return false;
            foreach (var n in needs) s.Take(n.Item,n.Count);
            return true;
        }

        public static List<Stock> Needs(Plan plan)
        {
            var needs = new List<Stock>();
            foreach (var part in plan.Parts)
            {
                State.Add(needs,part.Item,1);
                foreach (var n in part.Used) State.Add(needs,n.Item,n.Count);
            }
            foreach (var link in plan.Links)
                foreach (var n in link.Used) State.Add(needs,n.Item,n.Count);
            return needs;
        }

        public static Plan MakePlan(State s, int id, string name)
        {
            var origin = s.Find(id);
            if (origin == null) return null;
            var plan = new Plan { Name = name };
            var ids = new HashSet<int>();
            foreach (var part in s.Group(id))
            {
                var copy = part.Copy();
                copy.Pos -= origin.Pos;
                copy.Heat = copy.Pulse = copy.Voltage = 0;
                if (copy.Item == "Botão") copy.On = false;
                // Uma cópia cortada consome o material inteiro, inclusive a sobra.
                copy.Cost = Catalog.Items[copy.Item].Price + MaterialCost(copy.Used);
                plan.Parts.Add(copy);
                ids.Add(copy.Id);
            }
            foreach (var link in s.Links)
                if (ids.Contains(link.A) && ids.Contains(link.B)) plan.Links.Add(link.Copy());
            plan.Needs = Needs(plan);
            return plan;
        }

        // Compõe rotações YXZ pelos três vetores da base, inclusive com inclinação de 90°.
        static readonly V Right = new V(1,0,0), Up = new V(0,1,0), Forward = new V(0,0,1);
        public static V Compose(V rotation, V original)
        {
            var z = Forward.Rot(original).Rot(rotation);
            var x = Right.Rot(original).Rot(rotation);
            var y = Up.Rot(original).Rot(rotation);
            double horizontal = Math.Sqrt(z.X*z.X + z.Z*z.Z);
            double pitch = Math.Atan2(-z.Y,horizontal);
            double yaw = horizontal < 1e-6 ? Math.Atan2(-x.Z,x.X) : Math.Atan2(z.X,z.Z);
            double roll = horizontal < 1e-6 ? 0 : Math.Atan2(x.Y,y.Y);
            return new V((float)pitch,(float)yaw,(float)roll)*(float)(180/Math.PI);
        }

        static bool Supply(Stock row) => row != null && row.Count>0 && row.Item!=null &&
            Catalog.Items.TryGetValue(row.Item,out var spec) && spec.Kind=="Ferragens" && spec.Size.Length==0;

        public static bool Place(State s, Plan plan, V origin, V rotation)
        {
            if (plan == null || plan.Parts.Count == 0 || plan.Parts.Count > int.MaxValue-s.Next) return false;
            var map = new Dictionary<int,int>();
            foreach (var part in plan.Parts)
            {
                if (!Catalog.Items.TryGetValue(part.Item,out var spec) || spec.Size.Length == 0 ||
                    map.ContainsKey(part.Id) || part.Used.Any(u=>!Supply(u))) return false;
                map.Add(part.Id,s.Next+map.Count);
            }
            foreach (var link in plan.Links)
                if (link.A==link.B || !map.ContainsKey(link.A) || !map.ContainsKey(link.B) ||
                    link.Used.Count==0 || link.Used.Any(u=>!Supply(u))) return false;
            var needs = Needs(plan);
            if (needs.Count != plan.Needs.Count || needs.Any(n=>State.Amount(plan.Needs,n.Item)!=n.Count)) return false;
            if (!Consume(s,needs)) return false;
            foreach (var part in plan.Parts)
            {
                var p = part.Copy();
                p.Id = map[part.Id];
                p.Pos = origin + part.Pos.Rot(rotation);
                p.Rot = Compose(rotation,part.Rot);
                p.Cost = Catalog.Items[p.Item].Price + MaterialCost(p.Used);
                p.Pulse = p.Voltage = p.Heat = 0;
                if (p.Item == "Botão") p.On=false;
                s.Parts.Add(p);
            }
            foreach (var link in plan.Links)
            {
                var l = link.Copy();
                l.A = map[link.A];
                l.B = map[link.B];
                l.Cost = MaterialCost(l.Used);
                s.Links.Add(l);
            }
            s.Next += plan.Parts.Count;
            return true;
        }

        static int Disconnect(State s, HashSet<int> ids)
        {
            return s.Links.RemoveAll(l=>{
                if (!ids.Contains(l.A) && !ids.Contains(l.B)) return false;
                foreach (var n in l.Used) s.Give(n.Item,n.Count);
                return true;
            });
        }

        public static string Detach(State s, int id) =>
            $"Uniões removidas • {Disconnect(s,new HashSet<int>{id})}";

        public static string Reclaim(State s, int id, bool all)
        {
            var first = s.Find(id);
            if (first == null) return "Selecione uma peça";
            var pieces = all ? s.Group(id) : new List<Part>{first};
            var ids = new HashSet<int>(pieces.Select(p=>p.Id));
            Disconnect(s,ids);
            int kept = 0;
            foreach (var p in pieces)
            {
                var item = Catalog.Items[p.Item];
                if ((p.Size-item.Size).Length > .000001f || p.Holes>0 || p.Quality>0 || p.Repaired || p.Used.Count>0)
                {
                    p.Pulse = p.Voltage = 0;
                    if (p.Item == "Botão") p.On = false;
                    s.Offcuts.Add(p);
                    kept++;
                }
                else s.Give(p.Item);
            }
            s.Parts.RemoveAll(p=>ids.Contains(p.Id));
            return $"Na mochila • {pieces.Count-kept}    Peças trabalhadas • {kept}";
        }

        static V Cross(V a,V b) => new V(a.Y*b.Z-a.Z*b.Y,a.Z*b.X-a.X*b.Z,a.X*b.Y-a.Y*b.X);
        static float Extent(V size,V[] basis,V axis) =>
            .5f*(Math.Abs(axis.Dot(basis[0]))*size.X + Math.Abs(axis.Dot(basis[1]))*size.Y + Math.Abs(axis.Dot(basis[2]))*size.Z);

        public static bool Nearby(Part a, Part b, float tolerance)
        {
            var left = new[]{Right.Rot(a.Rot),Up.Rot(a.Rot),Forward.Rot(a.Rot)};
            var right = new[]{Right.Rot(b.Rot),Up.Rot(b.Rot),Forward.Rot(b.Rot)};
            bool Separate(V axis) => Math.Abs((a.Pos-b.Pos).Dot(axis)) >
                Extent(a.Size,left,axis) + Extent(b.Size,right,axis) + tolerance + 1e-6f;
            for (int i=0;i<3;i++)
            {
                if (Separate(left[i]) || Separate(right[i])) return false;
                for (int j=0;j<3;j++)
                {
                    var axis = Cross(left[i],right[j]);
                    float length = axis.Length;
                    if (length > 1e-5f && Separate(axis*(1/length))) return false;
                }
            }
            return true;
        }

        public static string Measure(State s, int id)
        {
            var root = s.Find(id);
            if (root == null) return "Selecione uma peça";
            var group = s.Group(id);
            V lo = default, hi = default;
            double mass = 0;
            foreach (var p in group)
            {
                mass += p.Kg;
                for (int i=0;i<8;i++)
                {
                    var corner = new V((i&1)==0 ? p.Size.X : -p.Size.X, (i&2)==0 ? p.Size.Y : -p.Size.Y,
                                       (i&4)==0 ? p.Size.Z : -p.Size.Z) * .5f;
                    var t = (p.Pos-root.Pos+corner.Rot(p.Rot)).Inv(root.Rot);
                    lo = new V(Math.Min(lo.X,t.X),Math.Min(lo.Y,t.Y),Math.Min(lo.Z,t.Z));
                    hi = new V(Math.Max(hi.X,t.X),Math.Max(hi.Y,t.Y),Math.Max(hi.Z,t.Z));
                }
            }
            var mm = (hi-lo)*1000;
            return $"{(group.Count==1 ? root.Item : "Conjunto")} • {mm.X:F0} × {mm.Y:F0} × {mm.Z:F0} mm • ≈ {mass:F2} kg";
        }

        static bool Serviceable(State s, string tool, out string issue)
        {
            issue = "Equipe uma ferramenta";
            if (string.IsNullOrEmpty(tool) || !Catalog.Items.TryGetValue(tool,out var spec) ||
                spec.Kind != "Ferramentas" || s.Count(tool) < 1) return false;
            issue = "Faça manutenção no menu";
            return State.Amount(s.Wear,tool) < 100;
        }

        static void Wear(State s, string tool, int effort)
        {
            int increase = Math.Min(effort,100-State.Amount(s.Wear,tool));
            State.Add(s.Wear,tool,increase);
        }

        static void Hurt(State s, double damage) => s.Hp = Math.Max(1,s.Hp-damage);
        static string MaskWarning(State s)
        {
            Hurt(s,3);
            return "Proteja os olhos • vista a máscara na mochila";
        }

        public static V Terminal(Part p,int side) =>
            p.Pos + new V(side == 0 ? -.115f : .115f,p.Size.Y/2+.028f,0).Rot(p.Rot);

        public static string Wire(State s, int a, int pa, int b, int pb)
        {
            if (s.Tool != "Alicate" && s.Tool != "Ferro de solda") return "Equipe alicate ou ferro de solda";
            if (!Serviceable(s,s.Tool,out var issue)) return issue;
            var first = s.Find(a);
            var second = s.Find(b);
            if (a == b || first == null || second == null || !Circuit.IsModule(first.Item) ||
                !Circuit.IsModule(second.Item) || pa<0 || pa>1 || pb<0 || pb>1)
                return "Escolha bornes em dois módulos distintos";
            bool Match(Link l,int x,int px,int y,int py) =>
                l.A==x && l.Pa==px && l.B==y && l.Pb==py;
            if (s.Links.Exists(l=>l.Type=="Fio" && (Match(l,a,pa,b,pb) || Match(l,b,pb,a,pa)))) return "Cabo já conectado";
            if ((Terminal(first,pa)-Terminal(second,pb)).Length > 3) return "Cabo curto • máximo de 3 m";
            var link = new Link { A=a, B=b, Pa=pa, Pb=pb, Type="Fio" };
            link.Used.Add(new Stock("Fio",1));
            bool solder = s.Tool == "Ferro de solda";
            if (solder) link.Used.Add(new Stock("Estanho",1));
            if (!Consume(s,link.Used)) return "Confira o estoque de fio e estanho";
            link.Cost = MaterialCost(link.Used);
            s.Links.Add(link);
            second.Labor++;
            if (solder) second.Quality=Math.Max(1,second.Quality);
            Wear(s,s.Tool,1);
            var readings = Circuit.Evaluate(s);
            foreach (var p in s.Group(a))
            {
                if (p.Item!="Bateria" || !readings.TryGetValue(p.Id,out var battery)) continue;
                if (battery.Status.StartsWith("Curto",StringComparison.Ordinal) && !s.Gear.Contains("Luvas")) Hurt(s,4);
                return battery.ToString();
            }
            return "Ligação feita • sem bateria";
        }

        static bool Compatible(string tool,string kind)
        {
            switch (tool)
            {
                case "Martelo": return kind=="Madeira";
                case "Prensa": return kind=="Madeira" || kind=="Oficina";
                case "Chave de boca":
                case "Soldador": return kind=="Metal" || kind=="Ferragens";
                case "Chave": return kind=="Madeira" || kind=="Metal" || kind=="Oficina" || kind=="Ferragens" || kind=="Elétrica";
                default: return false;
            }
        }

        static readonly Dictionary<string,string> Joints = new Dictionary<string,string> {
            {"Martelo","Prego"}, {"Prensa","Cola"}, {"Chave","Parafuso"}, {"Chave de boca","Porca"}, {"Soldador","Solda"}
        };
        static readonly Dictionary<string,float> Kerfs = new Dictionary<string,float> {
            {"Serrote",.002f},{"Serra elétrica",.003f},{"Arco de serra",.001f},{"Cortadora",.002f},{"Estilete",0}
        };
        static readonly Dictionary<string,(string Tool,string Supply)> Repairs =
            new Dictionary<string,(string Tool,string Supply)> {
                {"Banco",("Chave","Parafuso")}, {"Rádio",("Ferro de solda","Estanho")}, {"Caixa",("Soldador","Eletrodo")}
            };

        static string Join(State s, Part p, int mark, string tool)
        {
            var a = s.Find(mark);
            if (a == null || mark==p.Id) return "Marque a primeira peça e mire na segunda";
            if (a.Heat>45 && !s.Gear.Contains("Luvas")) return "Peça marcada quente • use luvas";
            if (!Compatible(tool,Catalog.Items[p.Item].Kind) || !Compatible(tool,Catalog.Items[a.Item].Kind))
                return "Materiais incompatíveis com " + tool;
            bool weld = tool=="Soldador";
            float gap = weld || tool=="Prensa" ? .005f : .012f;
            if (!Nearby(a,p,gap)) return $"Aproxime as faces até {gap*1000:F0} mm";
            if (s.Links.Exists(l=>l.Type!="Fio" && (l.A==mark && l.B==p.Id || l.A==p.Id && l.B==mark)))
                return "Já estão unidas";
            if (weld && !s.Gear.Contains("Máscara")) return MaskWarning(s);
            var link = new Link { A=mark, B=p.Id, Type=Joints[tool] };
            link.Used.Add(new Stock(weld ? "Eletrodo" : link.Type,1));
            if (tool=="Chave de boca")
            {
                link.Used.Add(new Stock("Arruela",1));
                link.Used.Add(new Stock("Parafuso",1));
            }
            if (!Consume(s,link.Used))
                return "Falta " + string.Join(", ",link.Used.Where(x=>s.Count(x.Item)<x.Count).Select(x=>x.Item));
            link.Cost = MaterialCost(link.Used);
            s.Links.Add(link);
            if (weld) a.Heat=p.Heat=90;
            return null;
        }

        static void Cut(State s,Part p,float kerf,bool metal)
        {
            var other = p.Copy();
            var shift = Right.Rot(p.Rot) * ((p.Size.X + kerf)*.25f);
            float length = (p.Size.X-kerf)*.5f;
            p.Kg *= length/p.Size.X;
            p.Size.X = length;
            p.Pos -= shift;
            p.Cost /= 2;
            p.Labor /= 2;
            p.Holes = Math.Min(2,p.Holes);
            if (metal) p.Heat = Math.Max(38,p.Heat);
            other.Id = s.Next++;
            other.Pos += shift;
            other.Cost = p.Cost;
            other.Labor = p.Labor;
            other.Heat = p.Heat;
            other.Kg = p.Kg;
            other.Size = p.Size;
            other.Holes -= p.Holes;
            s.Parts.Add(other);
        }

        static bool Finish(State s, Part p, string supply)
        {
            if (!s.Take(supply)) return false;
            p.Cost += Catalog.Items[supply].Price;
            State.Add(p.Used,supply,1);
            return true;
        }

        public static string Use(State s, int id, int mark, string tool, Func<Part,bool> acceptShape=null)
        {
            var p = s.Find(id);
            if (p == null) return "Selecione uma peça";
            if (!Serviceable(s,tool,out var issue)) return issue;
            string kind = Catalog.Items[p.Item].Kind;
            if (tool=="Trena") return Measure(s,id);
            if (tool=="Multímetro")
            {
                if (p.Item=="Rádio") return p.Repaired ? "6 V • contato íntegro" : "0 V • contato partido";
                if (kind!="Elétrica") return "Selecione um módulo elétrico";
                return Circuit.Evaluate(s).TryGetValue(id,out var r) ? r.ToString() : "Sem alimentação";
            }
            if (p.Heat>45 && !s.Gear.Contains("Luvas"))
            {
                Hurt(s,2);
                return "Peça quente • use luvas";
            }
            bool metal = kind=="Metal" || p.Item=="Caixa";
            bool wood = kind=="Madeira";
            int effort = !metal || p.Item=="Alumínio" || p.Item=="Cobre" ? 1 :
                         p.Item=="Inox" ? 4 : p.Item=="Aço" ? 3 : 2;
            string message;
            if (kind=="Consertos")
            {
                if (p.Repaired) return "Reparo concluído";
                var repair = Repairs[p.Item];
                if (tool!=repair.Tool) return Catalog.Describe(p.Item);
                if (tool=="Soldador" && !s.Gear.Contains("Máscara")) return MaskWarning(s);
                if (!Finish(s,p,repair.Supply)) return "Falta " + repair.Supply;
                p.Repaired = true;
                p.Quality++;
                if (tool=="Soldador") p.Heat=90;
                message = "Reparo concluído • " + p.Item;
            }
            else if (Joints.ContainsKey(tool))
            {
                var failure = Join(s,p,mark,tool);
                if (failure!=null) return failure;
                message = "União feita • " + Joints[tool];
            }
            else if (p.Item=="Vidro" && (tool=="Estilete" || tool=="Furadeira"))
                return "Vidro exige ferramenta específica";
            else if (wood && (tool=="Serrote" || tool=="Serra elétrica") ||
                     metal && (tool=="Arco de serra" || tool=="Cortadora") ||
                     kind=="Oficina" && tool=="Estilete")
            {
                if (s.Group(id).Count>1) return "Desmonte as uniões antes do corte";
                if (p.Size.X<.17f) return "Peça curta demais";
                var kerf = Kerfs[tool];
                double area = p.Size.Y*p.Size.Z*(p.Item=="Tubo" ? .25 : 1);
                effort *= Math.Min(3,Math.Max(1,(int)Math.Ceiling(area/.015)));
                Cut(s,p,kerf,metal);
                message = $"2 × {p.Size.X*1000:F1} mm • sulco {kerf*1000:F1} mm";
            }
            else if (tool=="Furadeira" && (wood || metal || kind=="Oficina"))
            {
                if (p.Holes>=5) return "Limite de cinco furos";
                p.Holes++;
                message = $"Furação • {p.Holes}/5";
            }
            else if (tool=="Lixadeira" && (wood || metal))
            {
                if (p.Sanded) return "Superfície já lixada";
                if (!Finish(s,p,"Lixa")) return "Falta lixa";
                p.Quality++;
                p.Sanded = true;
                message = "Superfície lixada";
            }
            else if (tool=="Pincel" && (wood || metal || kind=="Oficina"))
            {
                if (p.Paint == s.Color) return "Cor já aplicada";
                if (!Finish(s,p,"Tinta")) return "Falta tinta";
                if (string.IsNullOrEmpty(p.Paint)) p.Quality++;
                p.Paint = s.Color;
                message = "Pintura concluída";
            }
            else if (tool=="Esmeril" && metal)
            {
                if (p.Ground) return "Sem rebarbas";
                if (p.Size.Z<=.001f) return "Largura insuficiente";
                p.Kg *= (p.Size.Z-.001f)/p.Size.Z;
                p.Size.Z -= .001f;
                p.Heat = Math.Max(p.Heat,60);
                p.Quality++;
                p.Ground = true;
                message = "Rebarbas removidas";
            }
            else if (tool=="Politriz" && metal)
            {
                if (p.Polished) return "Metal já polido";
                p.Quality++;
                p.Polished = true;
                message = "Metal polido";
            }
            else if (tool=="Martelo de chapa" && metal)
            {
                if (p.Size.Y*.95f<.014f) return "Espessura mínima";
                if (s.Group(id).Count>1) return "Separe a chapa antes de conformar";
                var candidate = p.Copy();
                candidate.Size.Y *= .95f;
                candidate.Size.Z /= .95f;
                if (s.Parts.Exists(other=>other.Id!=id && Nearby(candidate,other,-.0002f)) ||
                    acceptShape!=null && !acceptShape(candidate)) return "Deixe espaço para alargar a chapa";
                p.Size = candidate.Size;
                p.Heat = Math.Max(p.Heat,35);
                message = $"Chapa conformada • {p.Size.Y*1000:F1} mm";
            }
            else return "Ferramenta incompatível";

            Wear(s,tool,effort);
            p.Labor += effort;
            if ((tool=="Furadeira" || tool=="Serra elétrica" || tool=="Estilete") && !s.Gear.Contains("Óculos")) Hurt(s,.5);
            if (metal && (tool=="Soldador" || tool=="Esmeril" || tool=="Cortadora" || tool=="Arco de serra"))
            {
                if (!s.Gear.Contains("Luvas")) Hurt(s,1);
                if (!s.Gear.Contains("Avental")) Hurt(s,1);
                if (!s.Gear.Contains("Óculos") && !s.Gear.Contains("Máscara")) Hurt(s,1);
            }
            return message;
        }
    }
}
