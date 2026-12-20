using System;
namespace Oficina
{
    public static class BuildingChecks
    {
        static void Check(bool ok,string label) { if(!ok) throw new Exception("Predial • "+label); }
        public static void Run()
        {
            var s=new State {Clock=1320};
            Catalog.Fill(s);
            var g=s.Grid;
            var b=g.Get("garage");
            g.Tick(s,0);
            Check(g.Lit("garage")&&g.Lit("workshop"),"automático noturno");
            s.Clock+=1; g.Tick(s,.25);
            Check(Math.Abs(b.Kwh-.0002)<1e-8,"energia acumulada");
            g.Toggle(s,b);
            Check(!g.Lit("garage")&&g.Lit("kitchen"),"comandos independentes");
            g.Inject(s,b,Fault.Overload);
            g.Tick(s,1.99); Check(!b.Breaker,"retardo");
            g.Tick(s,.02); Check(b.Breaker&&!b.Light(),"disparo por sobrecarga");
            g.Reset(b); Check(b.Breaker,"bloqueio com falha");
            g.Isolate(b); g.Repair(s,b); g.Isolate(b);
            Check(b.Breaker&&!b.Light(),"sem rearme automático");
            g.Reset(b); Check(b.Light(),"rearme manual");
            g.Inject(s,b,Fault.Short);
            Check(b.Breaker&&!g.Get("outlets").Breaker,"curto localizado");
            g.Isolate(b); g.Repair(s,b); g.Isolate(b); g.Reset(b);
            g.Inject(s,b,Fault.Leakage);
            Check(b.Differential&&g.Get("front").Differential&&g.Lit("workshop"),"DR por grupo");
            g.Reset(g.Get("front")); Check(b.Differential,"fuga no grupo");
            g.Isolate(b); g.Repair(s,b); g.Isolate(b); g.Reset(b);
            g.Inject(s,b,Fault.Earth); Check(!b.Energized,"sem proteção à terra");
            g.Isolate(b); g.Repair(s,b);
            int stock=s.Count(Building.Wire), lamps=s.Count(Building.Lamp), modules=s.Count(Building.Module);
            for(int i=0;i<10;i++)
            {
                g.Install(s,b,5,"Bateria");
                g.Install(s,b,5,Building.Lamp,true);
                Check(b.Routes.Count==0,"recusa obstrução e CC");
                g.Install(s,b,5,Building.Lamp);
                g.Install(s,b,5,Building.Lamp);
                Check(b.Routes.Count==1,"rota única");
                g.Remove(s,b,5);
                Check(s.Count(Building.Wire)==stock&&s.Count(Building.Lamp)==lamps&&s.Count(Building.Module)==modules,"devolução íntegra");
            }
            s.Take(Building.Wire,stock);
            g.Install(s,b,1,Building.Lamp);
            Check(b.Routes.Count==0&&s.Count(Building.Lamp)==lamps,"estoque insuficiente");
            s.Give(Building.Wire,stock);
            g.Install(s,b,1,Building.Lamp);
            g.Isolate(b);
            g.Inject(s,b,Fault.Open,1);
            Check(b.Light()&&!b.Light(1),"falha localizada");
            Check(g.Validate()==null,"validação");
            b.Routes.Add(1); Check(g.Validate()!=null,"rota duplicada"); b.Routes.RemoveAt(1);
            for(int i=0;i<4;i++)
            {
                g.Contracts[i]=1; g.TestOrder(i);
                int cash=s.Cash;
                Check(!g.Deliver(s,i,g.Payment(i)+1),"cotação obsoleta");
                Check(g.Deliver(s,i,g.Payment(i))&&!g.Deliver(s,i,g.Payment(i)),"pagamento único");
                Check(s.Cash-cash>=Math.Ceiling(2.5*g.ContractCost)+Building.Bonuses[i],"piso");
            }
            Check(g.Validate()==null,"validação após contratos");
        }
    }
}
