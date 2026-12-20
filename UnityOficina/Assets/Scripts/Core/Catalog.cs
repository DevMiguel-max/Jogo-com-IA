using System;
using System.Collections.Generic;

namespace Oficina
{
    [Serializable]
    public class Spec
    {
        public string Item, Kind, Color = "ffffff", Shape = "box", Description = "";
        public int Price, Starter;
        public V Size;
        public double Kg;
    }

    // Unidades do estoque em metros e quilogramas, densidades em kg/m³.
    public static class Catalog
    {
        public static readonly Dictionary<string, Spec> Items = new Dictionary<string, Spec>();
        public static readonly string[] Categories = {
            "Madeira", "Metal", "Elétrica", "Oficina", "Ferragens", "Ferramentas",
            "Proteção", "Consertos", "Predial"
        };

        static void Add(string item, string kind, int price, int starter, double kg, string description,
                        V size = default, string color = "ffffff", string shape = "box")
        {
            Items.Add(item, new Spec { Item = item, Kind = kind, Price = price, Starter = starter,
                Kg = kg, Description = description, Size = size, Color = color, Shape = shape });
        }

        static void Raw(string item, string kind, int price, int density, float x, float y, float z, string color)
        {
            double volume = (double)x * y * z;
            if (item == "Tubo")
            {
                double r = y / 2.0, inside = r - .003;
                volume = Math.PI * (r * r - inside * inside) * x;
            }
            Add(item, kind, price, 4, density * volume, "", new V(x, y, z), color, item == "Tubo" ? "rod" : "box");
        }

        static void Module(string item, int price, string color = "185c54")
        {
            float h = item == "Bateria" || item == "Motor" ? .14f : .06f;
            Add(item, "Elétrica", price, 4, .2, Circuit.Label(item), new V(.32f,h,.22f), color);
        }

        static Catalog()
        {
            Raw("Tábua", "Madeira", 12, 520, 1.2f,.08f,.36f,"da9450");
            Raw("Ripa", "Madeira", 6, 520, 1,.07f,.11f,"f0c18b");
            Raw("Viga", "Madeira", 14, 520, 1.5f,.14f,.14f,"af6338");
            Raw("Painel", "Madeira", 24, 520, 1.3f,.06f,.82f,"dbad75");
            Raw("MDF", "Madeira", 16, 720, 1.1f,.05f,.6f,"b58759");
            Raw("Compensado", "Madeira", 15, 600, 1.2f,.04f,.68f,"edb974");
            Raw("Retalho", "Madeira", 3, 520, .4f,.07f,.22f,"c5864b");
            Raw("Aço", "Metal", 22, 7850, .88f,.025f,.38f,"65767b");
            Raw("Alumínio", "Metal", 18, 2700, .88f,.025f,.38f,"a6bbc0");
            Raw("Cobre", "Metal", 27, 8960, .88f,.025f,.38f,"bd6538");
            Raw("Latão", "Metal", 24, 8500, .88f,.025f,.38f,"d1a24d");
            Raw("Ferro", "Metal", 15, 7870, .88f,.025f,.38f,"43525a");
            Raw("Inox", "Metal", 31, 8000, .88f,.025f,.38f,"b3c5cf");
            Raw("Barra", "Metal", 9, 7850, 1.15f,.06f,.06f,"78868e");
            Raw("Tubo", "Metal", 13, 7850, 1.15f,.06f,.06f,"a6bbc0");
            Raw("Sucata", "Metal", 4, 7850, .32f,.05f,.13f,"8a5340");
            Raw("Folha", "Metal", 11, 7850, 1.2f,.012f,.6f,"a5b5b9");

            Module("Bateria",20,"263749");
            Module("LED",4,"c43b25");
            Module("Interruptor",7,"37556b");
            Module("Resistor",3,"c5a375");
            Module("Motor",29,"65767b");
            Module("Diodo",4,"24323b");
            Module("Fusível",5,"ebe4c5");
            Module("Conector",3,"e59631");
            Module("Placa",10,"25766a");
            Module("Resistor 470 Ω",3);
            Module("Resistor 1 kΩ",3);
            Module("LED azul",5);
            Module("LED verde",4);
            Module("Lâmpada",12);
            Module("Buzzer",14);
            Module("Botão",6);
            Module("LDR",9);
            Module("Reostato",12);
            Module("Capacitor",8);

            Raw("Plástico","Oficina",7,950,.58f,.05f,.36f,"e77943");
            Raw("Borracha","Oficina",5,1100,.58f,.05f,.36f,"232627");
            Raw("Espuma","Oficina",4,35,.58f,.05f,.36f,"f7ddac");
            Raw("Vidro","Oficina",9,2500,.58f,.05f,.36f,"94d9e0");
            Raw("Isolante","Oficina",3,60,.58f,.05f,.36f,"556993");

            foreach (var name in new[]{"Dobradiça","Mola","Rolamento","Eixo","Engrenagem","Polia","Cantoneira"})
                Add(name, "Ferragens", 8, 4, name == "Eixo" ? Math.PI*.09*.09*.09*7850 : .35, "",
                    new V(.18f,.09f,.18f), "a6bbc0", name == "Cantoneira" ? "box" : "cyl");
            foreach (var pair in new Dictionary<string,string> {
                {"Prego","Madeira • martelo"},{"Parafuso","Fixação com chave"},{"Porca","União com chave de boca"},
                {"Arruela","Distribui a carga da união"},{"Fio","Interliga dois bornes"},{"Estanho","Ferro de solda"},
                {"Tinta","Pincel"},{"Lixa","Lixadeira"},{"Cola","Prensa"},{"Eletrodo","Soldador"} })
                Add(pair.Key,"Ferragens",pair.Key == "Tinta" || pair.Key == "Eletrodo" ? 3 : 1,20,.01,pair.Value);

            foreach (var name in new[]{"Serrote","Furadeira","Martelo","Chave","Trena","Lixadeira","Pincel",
                "Arco de serra","Esmeril","Soldador","Alicate","Ferro de solda","Multímetro","Martelo de chapa",
                "Politriz","Prensa","Estilete","Serra elétrica","Chave de boca","Cortadora"})
            {
                bool shopOnly = name == "Serra elétrica" || name == "Cortadora";
                bool advanced = shopOnly || name == "Esmeril" || name == "Soldador";
                Add(name,"Ferramentas",advanced ? 180 : 45,shopOnly ? 0 : 1,1,"Ferramenta reutilizável");
            }
            foreach (var name in new[]{"Máscara","Luvas","Óculos","Avental"})
                Add(name,"Proteção",28,1,.3,"Proteção individual");

            Add("Banco","Consertos",24,4,2.2,"Travessa solta • chave e parafuso",new V(.43f,.08f,.29f),"cd9559");
            Add("Rádio","Consertos",24,4,2.2,"Contato partido • ferro de solda e estanho",new V(.39f,.25f,.22f),"693e27");
            Add("Caixa","Consertos",24,4,2.2,"Fissura na tampa • soldador e eletrodo",new V(.49f,.22f,.33f),"65767b");
            Building.Register();
        }

        public static string Describe(string item)
        {
            if (!Items.TryGetValue(item,out var spec)) return "Item desconhecido";
            if (!string.IsNullOrEmpty(spec.Description)) return spec.Description;
            var d = spec.Size * 1000f;
            if (item == "Tubo") return $"Aço • Ø60 × 1150 mm • parede de 3 mm • {spec.Kg:F2} kg";
            if (item == "Eixo") return $"Aço • Ø180 × 90 mm • {spec.Kg:F2} kg";
            return d.Length > 0 ? $"{d.X:F0} × {d.Y:F0} × {d.Z:F0} mm • {spec.Kg:F2} kg" : spec.Kind;
        }

        public static Part Make(string item)
        {
            var spec = Items[item];
            return new Part { Item = item, Size = spec.Size, Kg = spec.Kg, Cost = spec.Price, Setting = .5 };
        }

        // Só para uma partida nova. A carga usa o estoque gravado, inclusive quantidades zero.
        public static void Fill(State s)
        {
            s.Bag.Clear();
            s.Storage.Clear();
            foreach (var spec in Items.Values)
                if (spec.Starter > 0) s.Give(spec.Item,spec.Starter);
            State.Add(s.Storage,"Tábua",8);
            State.Add(s.Storage,"Bateria",3);
        }
    }
}
