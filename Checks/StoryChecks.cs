using System;
using System.Linq;

namespace Oficina
{
    public static class StoryChecks
    {
        static void Check(bool ok,string test)
        {
            if (!ok) throw new Exception("História • "+test);
        }

        static void Prepare(State s,string id)
        {
            foreach (var p in s.Parts.Where(p=>p.Item=="Interruptor")) p.On=true;
            switch(id)
            {
                case "C1": s.Find(1).Holes=1; break;
                case "L1": s.Find(1).Sanded=true; s.Find(1).Quality=1; break;
                case "C3": s.Find(1).Paint="ff0033"; s.Find(1).Quality=1; break;
                case "L2": case "R2": s.Find(1).Repaired=true; s.Find(1).Quality=1; break;
                case "N3": s.Find(4).Voltage=6; break;
            }
        }

        // Cada falha precisa deixar o projeto intacto e sem bônus.
        static void Break(State s,string id)
        {
            switch(id)
            {
                case "L1": s.Find(3).Pos+=new V(0,-.12f,0); break;
                case "C1": s.Find(2).Heat=91; break;
                case "C3": s.Find(5).Pos+=new V(0,-.012f,0); break;
                case "L2": s.Find(1).Rot=new V(0,0,15); break;
                case "R2": s.Find(1).Repaired=false; break;
                case "R1": s.Find(2).On=false; break;
                // Bypass do controle ou fusível. A carga continua acesa.
                case "N1": case "C2": case "N2": case "R3": case "L3":
                    s.Links.Add(new Link { Type="Fio", A=1,Pa=0,B=3,Pb=0, Cost=1 });
                    break;
                case "N3": s.Links.Add(new Link { Type="Fio", A=2,Pa=1,B=4,Pb=0, Cost=1 }); break;
            }
        }

        public static void Run()
        {
            var examples=Story.Examples();
            Check(examples.Count==12 && Story.All.Select(m=>m.Id).Distinct().Count()==12,"12 encomendas");
            foreach (var m in Story.All)
            {
                var s=new State();
                Catalog.Fill(s);
                Story.Accept(s,m.Id);
                Check(s.Jobs.Contains(m.Id) && s.Tracked==m.Id,m.Id+" aceitação");
                var plan=examples.Single(p=>p.Name.StartsWith(m.Id,StringComparison.Ordinal));
                Check(Workshop.Place(s,plan,new V(4,1,-2),new V(0,40,0)),m.Id+" montagem");
                Prepare(s,m.Id);
                var voltage=s.Parts.Select(p=>p.Voltage).ToArray();
                var q=Market.Quote(s,1);
                Check(q!=null && q.Job==m.Id && q.Extra==m.Bonus,m.Id+" ensaio funcional");
                Check(voltage.SequenceEqual(s.Parts.Select(p=>p.Voltage)),m.Id+" sem alteração no projeto");
                if (m.Id=="N1")
                {
                    Check(q.Cost==38 && q.Base==95 && q.Profit>=1307,"Nina e preço mínimo");
                    Story.Accept(s,"Nina");
                    Check(Market.Quote(s,1).Extra==1250,"adicional único");
                    Story.Accept(s,"Nina");
                }
                var bad=Story.Project(s,1);
                Break(bad,m.Id);
                Check(Story.Hint(bad,1,m.Id)!="",m.Id+" deve rejeitar falha");
                Story.Accept(s,m.Id);
                Check(!Market.Sell(s,1,q),m.Id+" cotação após cancelar");
                Story.Accept(s,m.Id);
                int before=s.Cash;
                Check(!Market.Sell(s,1,q,_=>false) && s.Parts.Count!=0 && s.Cash==before &&
                    s.Jobs.Contains(m.Id) && !s.Done.Any(),m.Id+" rollback de gravação");
                Check(Market.Sell(s,1,q) && s.Done.Contains(m.Id) && !s.Parts.Any() &&
                    !s.Links.Any() && s.Cash==before+q.Total,m.Id+" entrega única");
                Check(!Market.Sell(s,1,q),m.Id+" dupla confirmação");
                Story.Accept(s,m.Id);
                Check(!s.Jobs.Contains(m.Id),m.Id+" lembrança não renovável");
            }
            var test=new State();
            var item=Catalog.Make("Tábua");
            item.Id=1;
            test.Parts.Add(item);
            Check(Market.Quote(test,1)==null,"recusa revenda de matéria-prima intacta");
            item.Labor=1;
            for(int i=0;i<1000;i++)
            {
                item.Cost=i*1.137+.012;
                var q=Market.Quote(test,1);
                Check(q.Total>=Math.Ceiling(item.Cost*2.5) && q.Profit>0,"piso de lucro");
            }
            foreach (int ending in new[]{3,2,1,2,3})
            {
                Story.Finish(test,ending);
                Check(test.Ending==ending && test.Parts.Count==1 && test.Cash==2800,"desfecho reversível sem ganho");
            }
            Console.WriteLine("12 entregas válidas, 12 defeitos, 3 desfechos e 1.000 cotações");
        }
    }
}
