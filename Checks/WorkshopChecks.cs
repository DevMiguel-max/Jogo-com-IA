using System;
using System.Linq;
namespace Oficina
{
    public static class WorkshopChecks
    {
        static void Check(bool ok,string name)
        {
            if(!ok) throw new Exception("Oficina • "+name);
        }

        static Part Place(State s,string item,V position=default,V rotation=default)
        {
            var plan=new Plan {Name=item};
            var part=Catalog.Make(item);
            part.Id=1;
            plan.Parts.Add(part);
            plan.Needs=Workshop.Needs(plan);
            Check(Workshop.Place(s,plan,position,rotation),"colocar "+item);
            return s.Parts.Last();
        }

        static void Furniture()
        {
            var s=new State();
            int start=s.Cash;
            foreach(var item in new[]{"Tábua","Parafuso","Lixa","Tinta"})
                Workshop.Buy(s,item,1);
            int cost=start-s.Cash;
            foreach(var tool in new[]{"Serrote","Lixadeira","Chave","Pincel","Furadeira"})
                s.Give(tool);
            Workshop.Transfer(s,"Tábua",1,true);
            Check(s.Count("Tábua")==0 && State.Amount(s.Storage,"Tábua")==1,"depósito");
            Workshop.Transfer(s,"Tábua",1,false);
            var a=Place(s,"Tábua",new V(1,1,1),new V(0,90,0));
            Check(Market.Quote(s,a.Id)==null,"matéria-prima sem trabalho");
            double mass=a.Kg;
            float length=a.Size.X;
            Workshop.Use(s,a.Id,0,"Furadeira");
            Workshop.Use(s,a.Id,0,"Serrote");
            var b=s.Parts.Last();
            Check(s.Parts.Count==2 && a.Holes+b.Holes==1 && a.Kg==b.Kg && a.Kg+b.Kg<mass &&
                Math.Abs(a.Size.X+b.Size.X+.002-length)<1e-6 &&
                Math.Abs(a.Pos.Z-b.Pos.Z-a.Size.X-.002)<1e-6,"corte rotacionado e sulco");
            Workshop.Use(s,b.Id,0,"Lixadeira");
            Workshop.Use(s,b.Id,a.Id,"Chave");
            Workshop.Use(s,b.Id,a.Id,"Chave");
            Workshop.Use(s,a.Id,0,"Serrote");
            Check(s.Parts.Count==2 && s.Group(a.Id).Count==2 && s.Links.Count==1 &&
                s.Count("Parafuso")==0 && State.Amount(s.Wear,"Chave")==1,"união única e bloqueio do corte");
            var before=Market.Quote(s,b.Id);
            Workshop.Use(s,a.Id,0,"Pincel");
            Check(!Market.Sell(s,b.Id,before),"venda após alteração");
            var plan=Workshop.MakePlan(s,a.Id,"Par");
            s.Plans.Add(plan);
            s.Give("Tábua",2);
            Check(!Workshop.Place(s,plan,default,default) && s.Count("Tábua")==2 &&
                s.Parts.Count==2 && s.Next==3,"falta de insumos sem débito parcial");
            foreach(var item in new[]{"Parafuso","Lixa","Tinta"}) s.Give(item);
            Check(Workshop.Place(s,plan,new V(4,1,0),new V(90,0,0)) &&
                s.Count("Tábua")==0 && s.Group(3).Count==2 && s.Group(1).Count==2 &&
                Market.Quote(s,3).Cost==Workshop.MaterialCost(plan.Needs),"cópia independente com insumos");
            Workshop.Reclaim(s,3,true);
            Check(s.Offcuts.Count==2 && s.Count("Tábua")==0 && s.Count("Parafuso")==1 &&
                s.Count("Tinta")==0 && s.Links.Count==1,"recuperação dos retalhos e parafuso");
            var q=Market.Quote(s,a.Id);
            Check(q.Cost==cost && q.Base==Math.Ceiling(cost*2.5) && q.Total>=q.Base &&
                q.Profit==q.Total-cost && q.Quality>0 && q.Craft>0,"cotação sem duplicar custos");
            Check(Market.Sell(s,a.Id,q) && !Market.Sell(s,a.Id,q) && s.Cash==start+q.Profit &&
                s.Count("Chave")==1 && s.Parts.Count==0 && s.Links.Count==0 && Validation.Valid(s),"venda e persistência");
        }

        static void Metal()
        {
            var s=new State();
            Catalog.Fill(s);
            var a=Place(s,"Aço");
            State.Add(s.Wear,"Arco de serra",99);
            Workshop.Use(s,a.Id,0,"Arco de serra");
            Workshop.Use(s,a.Id,0,"Arco de serra");
            Check(s.Parts.Count==2 && State.Amount(s.Wear,"Arco de serra")==100,"desgaste máximo");
            Workshop.Maintain(s,"Arco de serra");
            Check(State.Amount(s.Wear,"Arco de serra")==0,"manutenção");
            var b=s.Parts.Last();
            int rods=s.Count("Eletrodo");
            double hp=s.Hp;
            Workshop.Use(s,b.Id,a.Id,"Soldador");
            Check(s.Hp<hp && s.Count("Eletrodo")==rods && !s.Links.Any(),"máscara obrigatória");
            Workshop.Equip(s,"Máscara");
            Workshop.Use(s,b.Id,a.Id,"Soldador");
            Check(s.Count("Eletrodo")==rods-1 && s.Links.Count==1 && b.Heat>45 && a.Heat>45,"soldagem");
            Workshop.Use(s,a.Id,0,"Esmeril");
            Check(!a.Ground,"proteção contra queimadura");
            Workshop.Equip(s,"Luvas");
            Workshop.Use(s,a.Id,0,"Esmeril");
            Check(a.Ground && a.Kg<b.Kg,"desbaste");
            Workshop.Detach(s,a.Id);
            Workshop.Detach(s,b.Id);
            Check(!s.Links.Any() && s.Count("Eletrodo")==rods,"desmontagem única");
        }

        static void ReusableTools()
        {
            var s=new State();
            Catalog.Fill(s);
            var p=Place(s,"Tábua");
            var plan=Workshop.MakePlan(s,p.Id,"Modelo inválido");
            plan.Parts[0].Used.Add(new Stock("Chave",1));
            plan.Needs=Workshop.Needs(plan);
            int tools=s.Count("Chave");
            Check(!Workshop.Place(s,plan,default,default) && s.Count("Chave")==tools,
                "modelo não pode consumir ferramenta reutilizável");
        }

        public static void Run()
        {
            Furniture();
            Metal();
            ReusableTools();
        }
    }
}
