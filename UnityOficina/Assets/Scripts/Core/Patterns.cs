using System;
using System.Collections.Generic;

namespace Oficina
{
    // Os exemplos debitam exatamente as mesmas peças e ligações da montagem manual.
    public static class Patterns
    {
        static void Add(Plan plan,string item,V position,V rotation=default)
        {
            Part part=Catalog.Make(item);
            part.Id=plan.Parts.Count+1;
            part.Pos=position;
            part.Rot=rotation;
            plan.Parts.Add(part);
            State.Add(plan.Needs,item,1);
            foreach (var stock in part.Used) State.Add(plan.Needs,stock.Item,stock.Count);
        }

        static void Connect(Plan plan,int a,int b,int pa=1,int pb=0,string kind="Fio")
        {
            var link=new Link { A=a, B=b, Pa=pa, Pb=pb, Type=kind, Cost=Catalog.Items[kind].Price };
            link.Used.Add(new Stock(kind,1));
            plan.Links.Add(link);
            State.Add(plan.Needs,kind,1);
        }

        static Plan Modules(string name,params string[] items)
        {
            var plan=new Plan { Name=name };
            for (int i=0;i<items.Length;i++)
            {
                float y=(Catalog.Items[items[i]].Size.Y-Catalog.Items[items[0]].Size.Y)/2;
                int row=i/4, column=(row%2==0 ? i%4 : 3-i%4);
                Add(plan,items[i],new V(column*.39f,y,row*.33f));
            }
            return plan;
        }

        public static Plan Series(string name,params string[] items)
        {
            if (items.Length<2 || items[0]!="Bateria") throw new ArgumentException("Comece pela bateria e inclua uma carga.");
            var plan=Modules(name,items);
            Connect(plan,1,2,0,0);
            for (int i=2;i<items.Length;i++) Connect(plan,i,i+1);
            Connect(plan,items.Length,1,1,1);
            return plan;
        }

        static Plan Table()
        {
            var plan=new Plan { Name="Mesa de trabalho" };
            var upright=new V(0,0,90);
            Add(plan,"Ripa",default,upright);
            Add(plan,"Ripa",new V(.98f,0,0),upright);
            Add(plan,"Ripa",new V(.98f,0,-.62f),upright);
            Add(plan,"Ripa",new V(0,0,-.62f),upright);
            Add(plan,"Painel",new V(.49f,.532f,-.31f));
            for (int i=1;i<=4;i++) Connect(plan,i,5,0,0,"Parafuso");
            return plan;
        }

        static Plan Reserve()
        {
            var plan=Modules("Reserva de carga","Bateria","Interruptor","Resistor","Capacitor","Resistor 1 kΩ","LED");
            Connect(plan,1,2,0,0);
            Connect(plan,2,3);
            Connect(plan,3,4);
            Connect(plan,4,1,1,1);
            Connect(plan,4,5,0,0);
            Connect(plan,5,6);
            Connect(plan,6,1,1,1);
            return plan;
        }

        static Plan Fuse()
        {
            var plan=Modules("Teste do fusível","Bateria","Fusível","Lâmpada","Interruptor","Motor");
            Connect(plan,1,2,0,0);
            Connect(plan,2,3);
            Connect(plan,3,1,1,1);
            Connect(plan,2,4);
            Connect(plan,4,5);
            Connect(plan,5,1,1,1);
            return plan;
        }

        public static List<Plan> All() => new List<Plan>
        {
            Table(),
            Series("Luminária de bancada","Bateria","Interruptor","Resistor","LED"),
            Series("Motor com chave","Bateria","Interruptor","Motor"),
            Series("Campainha de bancada","Bateria","Botão","Buzzer"),
            Series("Luz regulável","Bateria","Reostato","Resistor 470 Ω","LED azul"),
            Series("Sensor de luz","Bateria","LDR","LED verde"),
            Reserve(),
            Fuse()
        };
    }
}
