using System;

namespace Oficina
{
    public static class BenchChecks
    {
        static void Require(bool ok,string msg)
        {
            if (!ok) throw new Exception("Bancada de 6 V • "+msg);
        }

        static State Board(Plan plan) => new State { Parts=plan.Parts, Links=plan.Links, Next=plan.Parts.Count+1 };

        static State Set(string items,params (int a,int pa,int b,int pb)[] links)
        {
            var state=new State();
            foreach (string name in items.Split(','))
            {
                var part=Catalog.Make(name);
                part.Id=state.Next++;
                part.On=true;
                state.Parts.Add(part);
            }
            foreach (var wire in links)
                state.Links.Add(new Link { A=wire.a, Pa=wire.pa, B=wire.b, Pb=wire.pb, Type="Fio" });
            return state;
        }

        public static void Run()
        {
            var list=Patterns.All();
            Require(list.Count==8 && State.Amount(list[0].Needs,"Parafuso")==4,"mesa e 7 circuitos");
            int modules=0;
            foreach(var item in Catalog.Items.Keys) if (Circuit.IsModule(item)) modules++;
            Require(modules==19,"catálogo de componentes");
            foreach (var plan in list)
            {
                var s=Board(plan);
                double cost=0, bill=0;
                foreach (var p in plan.Parts) cost+=p.Cost;
                foreach (var link in plan.Links)
                {
                    cost+=link.Cost;
                    Require(s.Find(link.A)!=null && s.Find(link.B)!=null,"referências de "+plan.Name);
                }
                foreach (var line in plan.Needs) bill+=line.Count*Catalog.Items[line.Item].Price;
                Require(cost==bill,"insumos de "+plan.Name);
            }
            var lamp=Board(list[1]);
            Require(State.Amount(list[1].Needs,"Fio")==4 && Circuit.Evaluate(lamp)[2].V>5.99,"chave aberta");
            lamp.Find(2).On=true;
            Require(Circuit.Evaluate(lamp)[4].Ma==18.2,"LED amarelo");
            var fan=Board(list[2]);
            fan.Find(2).On=true;
            Require(Circuit.Evaluate(fan)[3].Ma==200,"hélice");
            var bell=Board(list[3]);
            bell.Find(2).On=true;
            bell.Find(2).Pulse=1;
            var r=Circuit.Evaluate(bell);
            Require(r[3].Active && r[3].Ma==30 && bell.Find(2).Pulse==1,"botão e medição passiva");
            for (int step=0;step<19;step++) r=Circuit.Evaluate(bell,true);
            Require(r[3].Active && !Circuit.Evaluate(bell,true)[3].Active,"pulso de um segundo");
            var blue=Board(list[4]);
            blue.Find(2).Setting=0;
            Require(Circuit.Evaluate(blue)[4].Ma==6,"LED azul com 470 Ω");
            blue.Find(2).Setting=1;
            Require(Circuit.Evaluate(blue)[4].Ma==1.9,"reostato a 1 kΩ");
            var green=Board(list[5]);
            green.Find(2).Setting=0;
            Require(!Circuit.Evaluate(green)[3].Active,"LDR coberto");
            green.Find(2).Setting=1;
            Require(Circuit.Evaluate(green)[3].Ma==7.6,"LDR iluminado");
            var reserve=Board(list[6]);
            reserve.Find(2).On=true;
            for (int i=0;i<40;i++) r=Circuit.Evaluate(reserve,true);
            Require(r[6].Active && Math.Abs(r[4].V-5.28)<.02,"carga com LED");
            reserve.Find(2).On=false;
            for (int i=0;i<20;i++) r=Circuit.Evaluate(reserve,true);
            Require(r[6].Active && r[4].V<3.6,"descarga no LED");
            var fuse=Board(list[7]);
            Require(Circuit.Evaluate(fuse)[3].Ma==100,"lâmpada acesa");
            fuse.Find(4).On=true;
            r=Circuit.Evaluate(fuse);
            Require(!r[3].Active && !r[5].Active && r[2].Status=="Fusível desarmado","sobrecarga de 300 mA");
            fuse.Find(4).On=false;
            Require(Circuit.Evaluate(fuse)[3].Active,"rearme");

            var shared=Set("Bateria,Interruptor,Resistor,LED,LED,Motor",
                (1,0,2,0),(2,1,3,0),(3,1,4,0),(4,1,1,1),(3,1,5,0),(5,1,1,1),(2,1,6,0),(6,1,1,1));
            r=Circuit.Evaluate(shared);
            Require(r[1].Ma==218.2 && r[2].Ma==218.2 && r[6].Ma==200,"soma no interruptor");
            Require(r[3].Ma==18.2 && r[4].Ma==9.1 && r[5].Ma==9.1,"resistor comum a dois LEDs");
            shared.Find(2).On=false;
            r=Circuit.Evaluate(shared);
            Require(r[1].Ma==0 && Math.Abs(r[2].V-6)<.001,"tensão de circuito aberto");
            r=Circuit.Evaluate(Set("Bateria,LED",(1,0,2,1),(2,0,1,1)));
            Require(!r[2].Active && r[2].Status=="Polaridade invertida","LED invertido");
            r=Circuit.Evaluate(Set("Bateria,LED",(1,0,2,0),(2,1,1,1)));
            Require(!r[2].Active && r[1].Status.StartsWith("Curto"),"LED sem proteção");
            r=Circuit.Evaluate(Set("Bateria,Resistor,Diodo,LED",(1,0,2,0),(2,1,3,0),(3,1,4,0),(4,1,1,1)));
            Require(r[4].Ma==15.5 && Math.Abs(r[3].V-.6)<.001,"diodo");
            r=Circuit.Evaluate(Set("Bateria,Bateria,Motor",(1,0,2,0),(1,1,2,1),(1,0,3,0),(3,1,2,1)));
            Require(r[1].Ma==100 && r[2].Ma==100 && r[3].Ma==200,"baterias em paralelo");
            r=Circuit.Evaluate(Set("Bateria,Motor,Bateria,Resistor",(1,0,2,0),(2,1,1,1),(3,0,4,0),(4,1,3,1)));
            Require(r[1].Ma==200 && r[3].Ma==27.3,"redes independentes");
            var rc=Board(Patterns.Series("RC","Bateria","Resistor 1 kΩ","Capacitor"));
            Circuit.Evaluate(rc);
            Require(rc.Find(3).Voltage==0,"medição não carrega");
            for (int step=0;step<20;step++) Circuit.Evaluate(rc,true);
            Require(Math.Abs(rc.Find(3).Voltage-3.73866)<.001,"RC em 1 s");
            for (int step=0;step<80;step++) Circuit.Evaluate(rc,true);
            Require(Math.Abs(rc.Find(3).Voltage-5.96)<.01,"RC em 5 s");
            rc.Links.RemoveAt(2);
            rc.Links.RemoveAt(0);
            rc.Links.Add(new Link{ A=2,Pa=0,B=3,Pb=1,Type="Fio" });
            for (int step=0;step<20;step++) Circuit.Evaluate(rc,true);
            Require(Math.Abs(rc.Find(3).Voltage-2.244)<.01,"descarga sem bateria");
            r=Circuit.Evaluate(Set("Bateria,Capacitor",(1,0,2,1),(2,0,1,1)));
            Require(r[1].Status=="Capacitor invertido","capacitor invertido");
            var longNet=Set("Bateria");
            for (int i=2;i<=72;i++)
            {
                longNet.Parts.Add(new Part{ Id=i,Item="Resistor" });
                longNet.Links.Add(new Link{ A=i-1,Pa=0,B=i,Pb=1,Type="Fio" });
            }
            Require(Circuit.Evaluate(longNet)[1].Status=="Rede complexa","limite de nós");
        }
    }
}
