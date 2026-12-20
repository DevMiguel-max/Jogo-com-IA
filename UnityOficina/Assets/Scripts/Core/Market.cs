using System;
using System.Collections.Generic;
using System.Linq;

namespace Oficina
{
    public sealed class Quote
    {
        public int Base, Complexity, Quality, Function, Craft, Extra, Total, Count;
        public double Cost;
        public double Profit => Total - Cost;
        public string Job = "";
        internal int[] Pieces;
        internal bool Same(Quote other) => other != null && Cost==other.Cost && Base==other.Base &&
            Complexity==other.Complexity && Quality==other.Quality && Function==other.Function &&
            Craft==other.Craft && Job==other.Job && Extra==other.Extra && Total==other.Total &&
            other.Pieces != null && Pieces.SequenceEqual(other.Pieces);
    }

    public static class Market
    {
        // Os valores de tinta, reparos e outros insumos já constam em Part.Cost.
        // Cada união acrescenta custo uma vez, independentemente dos caminhos no grafo.
        public static Quote Quote(State s,int id)
        {
            State project = Story.Project(s,id);
            if (project.Parts.Count==0) return null;
            var q = new Quote { Count=project.Parts.Count, Pieces=project.Parts.Select(p=>p.Id).OrderBy(i=>i).ToArray() };
            var readings = Circuit.Evaluate(project);
            double size=0, labor=0;
            int holes=0;
            bool worked=project.Links.Count>0;
            foreach (Part part in project.Parts)
            {
                if (!Catalog.Items.TryGetValue(part.Item,out var spec) || !ValidCost(part.Cost)) return null;
                q.Cost+=part.Cost;
                size+=part.Size.Length;
                q.Quality+=part.Quality*15;
                holes+=part.Holes;
                labor+=part.Labor;
                worked |= (part.Size-spec.Size).Length > .000001f;
                if (part.Repaired) { q.Function+=145; worked=true; }
                if (!readings.TryGetValue(part.Id,out var r) || r.Ma<=0) continue;
                switch (part.Item)
                {
                    case "Motor": q.Function+=125; break;
                    case "LED": case "LED azul": case "LED verde": q.Function+=70; break;
                    case "Buzzer": case "Lâmpada": q.Function+=r.Active ? 85 : 8; break;
                    default: q.Function+=8; break;
                }
            }
            if (!worked && q.Quality==0 && holes==0 && labor==0) return null;
            foreach (var link in project.Links)
            {
                if (!ValidCost(link.Cost)) return null;
                q.Cost+=link.Cost;
            }
            if (!ValidCost(q.Cost) || !ValidCost(labor) || double.IsNaN(size)) return null;
            q.Base=(int)Math.Ceiling(q.Cost*2.5);
            q.Complexity=(int)Math.Round(size*3,MidpointRounding.AwayFromZero)+project.Links.Count*18+q.Count*3+holes*2;
            q.Craft=(int)Math.Ceiling(labor*3);

            // Apenas um adicional por projeto. O pedido acompanhado tem preferência.
            foreach (var job in s.Jobs.OrderByDescending(j=>j==s.Tracked))
            {
                var request=Story.Get(job);
                if (request == null || s.Done.Contains(job) || !Story.Meets(project,job,readings)) continue;
                q.Job=job;
                q.Extra=request.Bonus;
                break;
            }
            long total=(long)q.Base+q.Complexity+q.Quality+q.Function+q.Craft+q.Extra;
            if (total<q.Base || total>int.MaxValue) return null;
            q.Total=(int)total;
            return q;
        }

        static bool ValidCost(double value) => value>=0 && value<=int.MaxValue/3.0;

        // Não consome o projeto se uma segunda confirmação ou a persistência falhar.
        public static bool Sell(State s,int id,Quote expected,Func<State,bool> persist=null)
        {
            Quote q=Quote(s,id);
            if (q==null || !q.Same(expected) || q.Total<Math.Ceiling(2.5*q.Cost) ||
                (long)s.Cash+q.Total>int.MaxValue) return false;
            var ids=new HashSet<int>(q.Pieces);
            var parts=s.Parts;
            var links=s.Links;
            var jobs=s.Jobs;
            var done=s.Done;
            int cash=s.Cash;
            string tracked=s.Tracked;
            bool success=false;
            try
            {
                s.Parts=parts.FindAll(p=>!ids.Contains(p.Id));
                s.Links=links.FindAll(l=>!ids.Contains(l.A) && !ids.Contains(l.B));
                s.Cash+=q.Total;
                if (q.Job!="")
                {
                    s.Jobs=jobs.FindAll(j=>j!=q.Job);
                    if (Story.All.Any(m=>m.Id==q.Job)) s.Done=new List<string>(done){q.Job};
                    if (q.Job==tracked) s.Tracked="";
                }
                success=persist==null || persist(s);
                return success;
            }
            finally
            {
                if (!success)
                {
                    s.Parts=parts; s.Links=links; s.Jobs=jobs; s.Done=done; s.Cash=cash; s.Tracked=tracked;
                }
            }
        }
    }
}
