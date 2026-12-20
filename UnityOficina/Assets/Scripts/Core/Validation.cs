using System;
using System.Collections.Generic;
using System.Linq;

namespace Oficina
{
    public static class Validation
    {
        static bool Between(double x,double max=1e10) => x>=0 && x<=max;
        static bool Stocks(List<Stock> rows)
        {
            var seen=new HashSet<string>();
            return rows.All(r=>Catalog.Items.ContainsKey(r.Item) && seen.Add(r.Item) && Between(r.Count,100000000));
        }

        static bool Piece(Part p) =>
            Catalog.Items.TryGetValue(p.Item,out var spec) && spec.Size.Length>0 &&
            Stocks(p.Used) && p.Used.All(r=>r.Count>0) && p.Paint!=null &&
            p.Size.X>0 && p.Size.Y>0 && p.Size.Z>0 && p.Size.Length<100 &&
            p.Pos.Length<10000 && p.Rot.Length<1e10 && Between(p.Cost) &&
            Between(p.Kg) && Between(p.Labor) && Between(p.Heat) && Between(p.Setting,1) &&
            Between(p.Voltage,6) && Between(p.Pulse,1) && Between(p.Quality) && Between(p.Holes,5);

        static bool Project(List<Part> parts,List<Link> links,int next)
        {
            var ids=new Dictionary<int,Part>();
            foreach(var p in parts)
            {
                if(!Piece(p) || p.Id<=0 || p.Id>=next || ids.ContainsKey(p.Id)) return false;
                ids.Add(p.Id,p);
            }
            foreach(var l in links)
            {
                if(l.A==l.B || !ids.ContainsKey(l.A) || !ids.ContainsKey(l.B) ||
                    string.IsNullOrEmpty(l.Type) || !Between(l.Cost) || !Stocks(l.Used) ||
                    l.Used.Count==0 || l.Used.Any(r=>r.Count<=0)) return false;
                if(l.Type=="Fio" && (!Between(l.Pa,1) || !Between(l.Pb,1) ||
                    !Circuit.IsModule(ids[l.A].Item) || !Circuit.IsModule(ids[l.B].Item))) return false;
            }
            return true;
        }

        public static bool Valid(State s)
        {
            try
            {
                if(s==null || s.Version!=1 || s.Next<1 || s.Cash<0 || !Between(s.Ending,Story.Endings.Length) ||
                    !(s.Pos.Length<10000 && Math.Abs(s.Yaw)<1e10 && Math.Abs(s.Pitch)<=91 &&
                    s.Stick>0 && s.Stick<1000 && s.Sensitivity>0 && s.Sensitivity<100) ||
                    !Between(s.Hp,100) || !Between(s.Food,100) || !Between(s.Clock,1e11) ||
                    !Stocks(s.Bag) || !Stocks(s.Storage) || !Stocks(s.Wear) || s.Color==null ||
                    s.Tool==null || (s.Tool!="" && Catalog.Items[s.Tool].Kind!="Ferramentas") ||
                    !s.Gear.All(g=>Catalog.Items[g].Kind=="Proteção") || s.Shortcuts.Length!=4 ||
                    !s.Shortcuts.All(t=>Catalog.Items[t].Kind=="Ferramentas") ||
                    !s.Jobs.Concat(s.Done).All(j=>Story.Get(j)!=null) ||
                    !Project(s.Parts,s.Links,s.Next) || !s.Offcuts.All(Piece) || s.Grid.Validate()!=null) return false;
                foreach(var plan in s.Plans)
                {
                    if(string.IsNullOrEmpty(plan.Name) || plan.Parts.Count==0 ||
                        !Project(plan.Parts,plan.Links,int.MaxValue) || !Stocks(plan.Needs)) return false;
                    var expected=Workshop.Needs(plan);
                    if(expected.Count!=plan.Needs.Count || expected.Any(n=>State.Amount(plan.Needs,n.Item)!=n.Count)) return false;
                }
                return true;
            }
            catch(Exception) { return false; }
        }
    }
}
