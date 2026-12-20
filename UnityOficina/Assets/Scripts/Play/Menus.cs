using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Oficina
{
    // All coordinates are in the safe-area frame supplied by Game.OnGUI.
    public partial class Game
    {
        int chosen;
        string npc = "";
        string filterText = "", inventoryGroup = "Tudo", batchText = "1";
        string pickedItem, requestId, importText, importSummary, planTitle;
        int shortcutIndex, finaleChoice;
        bool leavingBag;
        Quote offered;
        Plan sample;
        List<Plan> recipes, orders;
        string[] sections;
        Vector2 menuScroll, pressStart, pressScroll;
        bool pressedList, draggedList;
        GUIStyle itemStyle, headStyle, noteStyle, entryStyle;
        int menuSize;
        readonly Stack<MenuLocation> history = new Stack<MenuLocation>();
        struct MenuLocation
        {
            public string panel, page, npc;
            public Vector2 scroll;
            public int id;
        }

        static readonly Dictionary<string,string> ScreenTitles = new Dictionary<string,string> {
            {"menu","Oficina 07"}, {"bag","Mochila"}, {"store","Casa do Vale"}, {"storage","Depósito"},
            {"categories","Categorias"},
            {"trade","Confirmar lote"}, {"lab","Bancada elétrica   /   6 V"}, {"guide","Da bateria ao circuito"},
            {"part","Ficha da peça"}, {"sale","Avaliação"}, {"story","O caderno da tia"}, {"job","Vizinhança"},
            {"mission","Encomenda"}, {"finale","Encontro na garagem"}, {"ending","A noite das coisas consertadas"},
            {"settings","Preferências"}, {"shortcuts","Atalhos"}, {"help","Guia rápido"},
            {"transfer","Transferência"}, {"import","Restaurar uma cópia"}, {"load","Carregar partida"},
            {"plans","Modelos"}, {"plan","Preparar montagem"}, {"offcuts","Peças trabalhadas"},
            {"saveplan","Guardar modelo"}, {"reclaim","Desmontar conjunto"}, {"building","Rede da casa"},
            {"kitchen","Cozinha"}, {"credits","Créditos e licenças"}, {"wiring","Escolher destino"}
        };

        void ResetMenus()
        {
            history.Clear();
            menuScroll = Vector2.zero;
            pressedList = draggedList = false;
            offered = null;
            importText = importSummary = "";
        }

        void Visit(string next)
        {
            history.Push(new MenuLocation { panel = panel, page = page, scroll = menuScroll, id = chosen, npc = npc });
            Open(next);
            menuScroll = Vector2.zero;
            pressedList = false;
        }

        void MenuBack()
        {
            if (panel == "wiring" && pin != 0) pin = 0;
            if (history.Count == 0) { Close(); return; }
            MenuLocation last = history.Pop();
            Open(last.panel);
            chosen = last.id;
            npc = last.npc;
            page = last.page;
            menuScroll = last.scroll;
            pressedList = false;
        }

        static Color MenuColor(string hex)
        {
            Color c;
            return ColorUtility.TryParseHtmlString("#"+hex, out c) ? c : Color.white;
        }

        static void FillMenu(Rect rect, string hex)
        {
            Color old = GUI.color;
            GUI.color = MenuColor(hex);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        void MenuTheme()
        {
            int size = s.LargeText ? 29 : 23;
            if (itemStyle != null && menuSize == size) return;
            menuSize = size;
            noteStyle = new GUIStyle(GUI.skin.label) {
                fontSize = size, alignment = TextAnchor.MiddleLeft, wordWrap = true, richText = false,
                padding = new RectOffset(10,10,6,6), margin = new RectOffset(4,4,3,3)
            };
            noteStyle.normal.textColor = Color.white;
            headStyle = new GUIStyle(noteStyle) { fontSize = size+4, fontStyle = FontStyle.Bold };
            headStyle.normal.textColor = MenuColor("8DF3CB");
            itemStyle = new GUIStyle(noteStyle) {
                fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
                margin = new RectOffset(5,5,5,5), padding = new RectOffset(12,12,12,12)
            };
            foreach (var st in new[]{itemStyle.normal,itemStyle.hover,itemStyle.active,itemStyle.focused})
                st.background = Texture2D.whiteTexture;
            entryStyle = new GUIStyle(GUI.skin.textField) {
                fontSize = size, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(18,14,8,8),
                margin = new RectOffset(5,5,5,5)
            };
        }

        public bool Btn(string label, bool accent=false)
        {
            return Command(label,accent,0);
        }

        bool Command(string label, bool accent, int width)
        {
            var old = GUI.backgroundColor;
            GUI.backgroundColor = MenuColor(accent ? "FFBC55" : (s.HighContrast ? "29495F" : "204352"));
            foreach (var st in new[]{itemStyle.normal,itemStyle.hover,itemStyle.active,itemStyle.focused})
                st.textColor = accent ? MenuColor("122C36") : Color.white;
            var height = GUILayout.MinHeight(s.LargeText ? 86 : 74);
            GUI.SetNextControlName(label);
            bool hit = width == 0 ?
                GUILayout.Button(label,itemStyle,height,GUILayout.ExpandWidth(true)) :
                GUILayout.Button(label,itemStyle,height,GUILayout.Width(width));
            GUI.backgroundColor = old;
            if (!hit || draggedList) return false;
            Sound("ui");
            return true;
        }

        public void Title(string label) { GUILayout.Label(label,headStyle); }
        public void Text(string label) { GUILayout.Label(label,noteStyle); }
        public void Row() { GUILayout.BeginHorizontal(); }
        public void EndRow() { GUILayout.EndHorizontal(); }

        string Entry(string value, int max, int width=0)
        {
            return GUILayout.TextField(value ?? "",max,entryStyle,GUILayout.MinHeight(70),
                width>0 ? GUILayout.Width(width) : GUILayout.ExpandWidth(true));
        }

        void DrawMenu()
        {
            MenuTheme();
            var before = GUI.color;
            GUI.color = Color.white;
            FillMenu(new Rect(0,0,1280,720),"051721AA");
            FillMenu(new Rect(72,22,1136,676),s.HighContrast ? "050C10" : "102A36");
            FillMenu(new Rect(72,22,9,676),"FFBC55");
            FillMenu(new Rect(98,115,1086,2),"38606C");
            string name;
            if (!ScreenTitles.TryGetValue(panel,out name)) name = "Oficina 07";
            GUI.Label(new Rect(104,32,670,76),name,headStyle);
            GUI.Label(new Rect(790,32,215,76),"$ "+s.Cash.ToString("N0"),noteStyle);
            var back = new Rect(1012,32,170,72);
            FillMenu(back,"2E5261");
            if (GUI.Button(back,history.Count == 0 ? "  Fechar" : "  ‹ Voltar",noteStyle))
            {
                Sound("ui");
                MenuBack();
                GUI.color = before;
                return;
            }
            var viewport = new Rect(98,126,1088,554);
            ScrollTouch(viewport);
            GUILayout.BeginArea(viewport);
            menuScroll = GUILayout.BeginScrollView(menuScroll,false,false);
            GUILayout.BeginVertical(GUILayout.Width(1052));
            DrawSection();
            GUILayout.Space(22);
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            GUI.color = before;
        }

        // Cancel the click when the player's finger moves enough to scroll.
        void ScrollTouch(Rect area)
        {
            Event e = Event.current;
            if (e.type == EventType.MouseDown)
            {
                pressedList = area.Contains(e.mousePosition) && e.mousePosition.x < area.xMax-34;
                pressStart=e.mousePosition;
                pressScroll=menuScroll;
                draggedList=false;
            }
            if (e.type == EventType.MouseDrag && pressedList)
            {
                var drag=pressStart-e.mousePosition;
                if (!draggedList && Math.Abs(drag.y)>15 && Math.Abs(drag.y)>Math.Abs(drag.x))
                {
                    draggedList=true;
                    GUIUtility.hotControl=0;
                }
                if (draggedList)
                {
                    menuScroll.y=Mathf.Max(0,pressScroll.y+drag.y);
                    e.Use();
                }
            }
            if (e.type == EventType.MouseUp)
            {
                if (draggedList) e.Use();
                pressedList=draggedList=false;
            }
        }

        void DrawSection()
        {
            switch(panel)
            {
                case "bag": case "store": case "storage": InventoryMenu(); break;
                case "categories":
                    foreach (var section in sections)
                        if (Btn(section,inventoryGroup==section)) { inventoryGroup=section; filterText=""; MenuBack(); menuScroll=Vector2.zero; }
                    break;
                case "trade": TradeMenu(); break;
                case "part": PartMenu(); break;
                case "wiring": WireMenu(); break;
                case "reclaim": ReclaimMenu(); break;
                case "plans": case "lab": PlansMenu(); break;
                case "plan": PlaceMenu(); break;
                case "saveplan": SavePlanMenu(); break;
                case "offcuts": OffcutMenu(); break;
                case "story": case "job": NotebookMenu(); break;
                case "mission": RequestMenu(); break;
                case "finale": case "ending": FinaleMenu(); break;
                case "sale": SaleMenu(); break;
                case "building": BuildingMenu(); break;
                case "settings": SettingsMenu(); break;
                case "shortcuts": ShortcutMenu(); break;
                case "guide": case "help": GuideMenu(); break;
                case "kitchen": KitchenMenu(); break;
                case "transfer": case "import": TransferMenu(); break;
                case "credits":
                    var credits=Resources.Load<TextAsset>("Creditos");
                    Text(credits!=null ? credits.text : "Unity • Modelos e texturas CC0 de Kenney, Poly Haven e Poly Pizza.");
                    break;
                case "load":
                    Text("Seu progresso não salvo será substituído pela última partida válida.");
                    if (Btn("Carregar a última partida",true)) { Close(); Load(); }
                    break;
                default: HomeMenu(); break;
            }
        }

        void HomeMenu()
        {
            Row();
            if (Btn("Mochila",true)) Visit("bag");
            if (Btn("Modelos")) Visit("plans");
            if (Btn("Peças trabalhadas")) Visit("offcuts");
            EndRow();
            Row();
            if (Btn("Bancada de 6 V")) Visit("lab");
            if (Btn("Rede da casa")) Visit("building");
            if (Btn("Caderno da tia")) Visit("story");
            EndRow();
            Title("Partida local");
            Row();
            if (Btn("Salvar")) { Close(); Save(); }
            if (Btn("Carregar")) Visit("load");
            if (Btn("Transferir partida")) Visit("transfer");
            EndRow();
            Row();
            if (Btn("Preferências")) Visit("settings");
            if (Btn("Guia rápido")) Visit("help");
            if (Btn("Créditos")) Visit("credits");
            EndRow();
            Row();
            if (Btn("Rever introdução")) { Close(); RestartTour(); }
            if (Btn("Salvar e sair")) Quit();
            EndRow();
        }

        int Lot
        {
            get { int count; return int.TryParse(batchText,out count) && count>0 && count<=999 ? count : 0; }
        }

        void InventoryMenu()
        {
            bool shop=panel=="store", locker=panel=="storage";
            sections ??= new[]{"Tudo"}.Concat(Catalog.Items.Values.Select(x=>x.Kind).Distinct()).ToArray();
            int index=Math.Max(Array.IndexOf(sections,inventoryGroup),0);
            Row();
            CommandGroup("‹",index-1);
            if (Command(inventoryGroup,false,235)) Visit("categories");
            CommandGroup("›",index+1);
            Text("Buscar");
            filterText=Entry(filterText,48);
            if (Command("Limpar",false,142)) { filterText=""; inventoryGroup="Tudo"; }
            EndRow();
            if (shop || locker)
            {
                Row();
                Text("Quantidade");
                foreach (int count in new[]{1,5,10})
                    if (Btn("× "+count,Lot==count)) batchText=count.ToString();
                batchText=Entry(batchText,3,148);
                EndRow();
                if (Lot==0) Text("Digite uma quantidade de 1 a 999.");
            }
            bool any=false;
            foreach (var item in Catalog.Items.Values)
            {
                string id=item.Item;
                if (filterText.Length>0 ? id.IndexOf(filterText.Trim(),StringComparison.OrdinalIgnoreCase)<0 :
                    inventoryGroup!="Tudo" && inventoryGroup!=item.Kind) continue;
                int own=s.Count(id), stored=State.Amount(s.Storage,id);
                if (!shop && !locker && own==0) continue;
                any=true;
                Row();
                GUILayout.BeginVertical(GUILayout.Width(locker?565:690));
                Title(id+"   ·   "+own+" na mochila"+(locker?"   /   "+stored+" no armário":""));
                Text(Catalog.Describe(id));
                GUILayout.EndVertical();
                if (shop)
                {
                    if (Btn("Comprar "+Lot+"   ·   $ "+item.Price*Lot,true)) PickTrade(id,false);
                }
                else if (locker)
                {
                    if (Btn("Guardar")) PickTrade(id,true);
                    if (Btn("Retirar")) PickTrade(id,false);
                }
                else if (item.Kind=="Predial") { if (Btn("Instalar",true)) Visit("building"); }
                else if (item.Kind=="Ferramentas" || item.Kind=="Proteção")
                {
                    if (Btn(s.Tool==id || s.Gear.Contains(id) ? "Guardar" : "Equipar",true)) Equip(id);
                }
                else if (item.Size.Length>0) { if (Btn("Posicionar",true)) StartItem(id); }
                else Text("Insumo de montagem");
                EndRow();
            }
            if (!any) Text("Nenhum item encontrado. Tente outra categoria ou compre materiais na loja.");
        }

        void CommandGroup(string label,int i)
        {
            if (!Command(label,false,88)) return;
            inventoryGroup=sections[(i+sections.Length)%sections.Length];
            filterText="";
        }

        void PickTrade(string id,bool store)
        {
            if (Lot==0) { Msg("Confira a quantidade."); return; }
            pickedItem=id;
            leavingBag=store;
            Visit("trade");
        }

        void TradeMenu()
        {
            if (history.Count==0 || !Catalog.Items.ContainsKey(pickedItem)) return;
            bool shop=history.Peek().panel=="store";
            int units=Lot, cost=units*Catalog.Items[pickedItem].Price;
            int delta=leavingBag ? -units : units;
            int own=s.Count(pickedItem), stored=State.Amount(s.Storage,pickedItem);
            Title(pickedItem+"    × "+units);
            Text(Catalog.Describe(pickedItem));
            Text("Mochila     "+own+"   →   "+(own+delta));
            if (shop)
            {
                Text("Custo total    $ "+cost);
                Text("Saldo após a compra    $ "+(s.Cash-cost));
            }
            else Text("Armário     "+stored+"   →   "+(stored-delta));
            if (shop ? cost>s.Cash : own+delta<0 || stored-delta<0)
            {
                Text(shop ? "Saldo insuficiente." : "A quantidade supera o estoque disponível.");
                return;
            }
            if (Btn(shop ? "Confirmar compra" : "Confirmar transferência",true))
            {
                var result=shop ? Workshop.Buy(s,pickedItem,units) : Workshop.Transfer(s,pickedItem,units,leavingBag);
                MenuBack();
                Msg(result);
            }
        }

        void PartMenu()
        {
            Part p=s.Find(chosen);
            if (p==null) { Text("Esta peça já saiu da oficina."); return; }
            bool electrical=Circuit.IsModule(p.Item);
            Title(p.Item+"   #"+p.Id+"    /    "+s.Group(chosen).Count+" no conjunto");
            Text($"{p.Size.X*1000:0.#} × {p.Size.Y*1000:0.#} × {p.Size.Z*1000:0.#} mm    •    {p.Kg:0.00} kg    •    {p.Holes} furos    •    "+(p.Heat>45?"Peça quente":"Fria"));
            if (Catalog.Items[p.Item].Kind=="Consertos") Text(p.Repaired?"Reparado":Catalog.Describe(p.Item));
            if (electrical) ElectricMenu(p);
            Row();
            if (Btn("Marcar referência",mark==chosen))
            {
                mark=mark==chosen?0:chosen;
                Close();
                Msg(mark==0 ? "Referência removida" : "Referência #"+chosen+" • mire na segunda peça");
            }
            if (!string.IsNullOrEmpty(s.Tool) && Btn("Usar "+s.Tool)) { Close(); focus=chosen; UseTool(); }
            if (Btn("Avaliar e vender",true))
            {
                offered=Market.Quote(s,chosen);
                if (offered==null) Msg("Antes de vender, trabalhe ou monte a peça.");
                else Visit("sale");
            }
            EndRow();
            if (!string.IsNullOrEmpty(s.Tracked)) Text("Pedido em foco    /    "+RequestHint());
            Row();
            if (Btn("Mover conjunto")) StartItem(p.Item,chosen);
            if (Btn("Apoiar por gravidade")) { Close(); Settle(chosen); }
            if ((p.Item=="Dobradiça" || p.Item=="Rolamento") && Btn("Girar articulação")) { Close(); Joint(chosen); }
            EndRow();
            Row();
            if (Btn("Salvar modelo")) RememberPlan(p);
            if (Btn("Duplicar com estoque")) Preview(Workshop.MakePlan(s,chosen,p.Item));
            EndRow();
            if (s.Links.Any(x=>x.A==chosen || x.B==chosen) && Btn("Soltar uniões desta peça"))
            {
                Msg(Workshop.Detach(s,chosen));
                pin=0;
                Refresh();
            }
            if (Btn("Guardar peça e soltar uniões")) { Msg(Workshop.Reclaim(s,chosen,false)); AfterRemoval(); }
            if (s.Group(chosen).Count>1 && Btn("Desmontar e guardar tudo")) Visit("reclaim");
        }

        string RequestHint()
        {
            var hint=Story.Hint(s,chosen,s.Tracked);
            return string.IsNullOrEmpty(hint) ? "Pronto para entregar" : hint;
        }

        void AfterRemoval()
        {
            if (s.Find(pin)==null) pin=0;
            if (s.Find(mark)==null) mark=0;
            chosen=focus=0;
            Close();
            Refresh();
        }

        static string PinName(string item,int side)
        {
            bool first=side==0;
            if (Circuit.IsLed(item) || item=="Diodo") return first?"A  •  ânodo":"K  •  cátodo";
            if (item=="Bateria" || item=="Capacitor" || item=="Buzzer" || item=="Motor")
                return first?"+  •  positivo":"−  •  negativo";
            if (item=="Reostato") return first?"Extremo":"Cursor";
            return first?"1  •  vermelho":"2  •  preto";
        }

        void ElectricMenu(Part p)
        {
            Text(Circuit.Label(p.Item));
            if (s.Tool=="Multímetro")
            {
                Reading r;
                Text(readings.TryGetValue(chosen,out r) ? "Leitura pausada    "+r : "Sem alimentação");
            }
            Row();
            if (Btn("Monitorar circuito",true)) { Close(); Monitor(chosen); }
            if (p.Item=="Interruptor" || p.Item=="Botão")
            {
                if (Btn(p.Item=="Botão"?"Pressionar por 1 s":p.On?"Desligar":"Ligar"))
                { Close(); Toggle(chosen); }
            }
            if (Btn("Bancada de 6 V")) Visit("lab");
            EndRow();
            if (p.Item=="LDR" || p.Item=="Reostato")
            {
                bool sensor=p.Item=="LDR";
                Text($"Ajuste    {p.Setting*100:0}%   •   {Circuit.Ohms(p):0} Ω");
                Row();
                for(int i=0;i<5;i++)
                {
                    string label=sensor && i==0?"Cobrir":sensor && i==4?"Iluminar":(i*25)+"%";
                    if (Btn(label,Math.Abs(i*.25-p.Setting)<.01)) SetLevel(chosen,i*.25);
                }
                EndRow();
            }
            if (s.Tool!="Alicate" && s.Tool!="Ferro de solda")
            {
                if (Btn("Ligar fios   /   Equipar alicate")) Equip("Alicate");
            }
            else
            {
                var origin=s.Find(pin);
                if (origin!=null)
                {
                    Text($"Origem    {origin.Item} #{pin}    {PinName(origin.Item,pinSide)}");
                    if (Btn("Cancelar fio")) pin=0;
                }
                Row();
                for (int i=0;i<2;i++)
                {
                    if (!Btn("Borne "+PinName(p.Item,i))) continue;
                    if (pin==0)
                    {
                        pin=chosen;
                        pinSide=i;
                        Visit("wiring");
                    }
                    else LinkPin(chosen,i);
                }
                EndRow();
            }
            foreach (var wire in s.Links.Where(x=>x.Type=="Fio" && (x.A==chosen || x.B==chosen)).ToArray())
            {
                if (!Btn($"Remover fio    #{wire.A} ({wire.Pa+1})   ↔   #{wire.B} ({wire.Pb+1})")) continue;
                if (s.Links.Remove(wire))
                {
                    foreach (Stock item in wire.Used) s.Give(item.Item,item.Count);
                    Refresh();
                    Msg("Fio guardado. As demais ligações foram preservadas.");
                }
            }
        }

        void WireMenu()
        {
            Part origin=s.Find(pin);
            if (origin==null) { Text("Nenhum borne marcado."); return; }
            Title(origin.Item+" #"+pin+"    /    "+PinName(origin.Item,pinSide));
            Text("Custo    1 fio"+(s.Tool=="Ferro de solda"?" e 1 estanho":"")+"    •    Alcance de 3 metros");
            if (Btn("Voltar à oficina e mirar no destino")) Close();
            foreach (var p in s.Parts.Where(t=>Circuit.IsModule(t.Item) && t.Id!=pin && (t.Pos-origin.Pos).Length<3.5f))
            {
                Row();
                GUILayout.Label($"{p.Item} #{p.Id}    {(p.Pos-origin.Pos).Length:0.00} m",noteStyle,GUILayout.Width(415));
                for (int i=0;i<2;i++)
                    if (Btn(PinName(p.Item,i))) LinkPin(p.Id,i);
                EndRow();
            }
        }

        void ReclaimMenu()
        {
            var group=s.Group(chosen);
            Title("Guardar "+group.Count+" peças?");
            Text("Peças alteradas vão para Peças trabalhadas. Os insumos recuperados voltam para a mochila.");
            Text(string.Join("   •   ",group.GroupBy(x=>x.Item).Select(x=>x.Count()+" × "+x.Key)));
            var ids=new HashSet<int>(group.Select(x=>x.Id));
            var returns=s.Links.Where(x=>ids.Contains(x.A)).SelectMany(x=>x.Used).GroupBy(x=>x.Item);
            Text(string.Join("   •   ",returns.Select(x=>x.Sum(y=>y.Count)+" × "+x.Key)));
            if (Btn("Confirmar desmontagem",true))
            {
                Msg(Workshop.Reclaim(s,chosen,true));
                AfterRemoval();
            }
        }

        void SaleMenu()
        {
            var q=offered;
            var piece=s.Find(chosen);
            if (q==null || piece==null) { Text("Avalie o projeto novamente."); return; }
            Title($"Venda   $ {q.Total:N0}     /     {q.Count} peças");
            Title($"Lucro líquido   $ {q.Total-q.Cost:N2}");
            Text($"Materiais   $ {q.Cost:N2}     •     Base garantida de 2,5×   $ {q.Base:N0}");
            Text($"Complexidade   +{q.Complexity}      Qualidade   +{q.Quality}      Funcionamento   +{q.Function}      Trabalho   +{q.Craft}");
            var mission=string.IsNullOrEmpty(q.Job)?null:Story.Get(q.Job);
            if (mission!=null) Text($"Entrega para {mission.Person}   /   {mission.Name}    +$ {q.Extra}");
            Text("A venda retira todas as peças deste conjunto da oficina.");
            if (Btn("Salvar modelo antes de vender")) RememberPlan(piece);
            Row();
            if (Btn("Manter projeto")) MenuBack();
            if (Btn("Confirmar venda",true))
            {
                if (Market.Sell(s,chosen,q,Persist))
                {
                    offered=null;
                    AfterRemoval();
                    Msg("Venda    +$ "+q.Total+"    "+mission?.Memory);
                }
                else Msg("Confira o orçamento e o espaço de armazenamento.");
            }
            EndRow();
        }

        void RememberPlan(Part p)
        {
            planTitle=p.Item+" "+(s.Plans.Count+1);
            Visit("saveplan");
        }

        void SavePlanMenu()
        {
            Text("Dê um nome ao modelo para recriar o conjunto com seu estoque.");
            planTitle=Entry(planTitle,48);
            if (Btn("Guardar modelo",true))
            {
                var name=planTitle.Trim();
                if (name.Length==0 || s.Plans.Exists(x=>string.Equals(x.Name,name,StringComparison.OrdinalIgnoreCase)))
                { Msg("Digite um nome novo."); return; }
                var plan=Workshop.MakePlan(s,chosen,name);
                if (plan==null) { Msg("Não há peças para salvar."); return; }
                s.Plans.Add(plan);
                MenuBack();
                Msg("Modelo salvo    /    "+name);
            }
        }

        void Preview(Plan plan)
        {
            if (plan==null) { Msg("Modelo incompleto."); return; }
            sample=plan;
            Visit("plan");
        }

        void PlaceMenu()
        {
            if (sample==null) return;
            Title(sample.Name);
            Text("O estoque será descontado quando você confirmar a posição.");
            if (orders!=null && orders.Contains(sample))
                Text("Exemplo de montagem inicial. Confira o acabamento, os consertos, os furos e os testes pedidos.");
            bool ready=true;
            foreach (var need in sample.Needs)
            {
                int own=s.Count(need.Item);
                if (own<need.Count) ready=false;
                Text($"{need.Count} × {need.Item}     /     {own} na mochila"+(own<need.Count?"    •    Faltam "+(need.Count-own):""));
            }
            if (ready)
            {
                if (Btn("Posicionar conjunto",true)) StartPlan(sample);
            }
            else Text("Retire os materiais do armário ou visite a loja do outro lado da rua.");
        }

        void PlansMenu()
        {
            recipes ??= Patterns.All();
            if (panel=="lab")
            {
                Row();
                if (Btn("Componentes")) { inventoryGroup="Elétrica";filterText="";Visit("bag"); }
                if (Btn("Alicate")) Equip("Alicate");
                if (Btn("Multímetro")) Equip("Multímetro");
                if (Btn("Guia de 6 V")) Visit("guide");
                EndRow();
                Text("Escolha um experimento. Cada montagem usa os materiais da mochila.");
                foreach (var plan in recipes.Skip(1))
                    if (Btn(plan.Name)) Preview(plan);
                return;
            }
            Title("Meus projetos");
            if (s.Plans.Count==0) Text("Use Salvar modelo na ficha de uma peça para guardar uma montagem.");
            foreach (var plan in s.Plans)
                if (Btn(plan.Name+"   /   "+plan.Parts.Count+" peças",true)) Preview(plan);
            Title("Exemplos de construção");
            foreach (var plan in recipes)
                if (Btn(plan.Name)) Preview(plan);
            Title("Encomendas da vizinhança");
            foreach (var plan in orders ??= Story.Examples())
                if (Btn(plan.Name)) Preview(plan);
        }

        void OffcutMenu()
        {
            if (s.Offcuts.Count==0) Text("Ao guardar peças trabalhadas, elas aparecem aqui com os cortes e acabamentos anteriores.");
            for (int i=0;i<s.Offcuts.Count;i++)
            {
                var p=s.Offcuts[i];
                if (Btn($"{p.Item}   /   {p.Size.X*1000:0.#} × {p.Size.Y*1000:0.#} × {p.Size.Z*1000:0.#} mm   /   {p.Kg:0.00} kg")) StartOffcut(i);
            }
        }

        void NotebookMenu()
        {
            bool local=panel=="job";
            Title(local ? npc : $"Lembranças   {Story.All.Count(m=>s.Done.Contains(m.Id))} / {Story.All.Count}");
            if (!local)
            {
                Text(Story.Note(s));
                if (Btn("Encontro na garagem",true)) Visit("finale");
            }
            foreach (var m in Story.All.Concat(Story.Services))
            {
                if (local && m.Person!=npc && m.Id!=npc) continue;
                var status=s.Done.Contains(m.Id) ? "Entregue" : s.Tracked==m.Id ? "Em foco" :
                           s.Jobs.Contains(m.Id) ? "Aceito" : "$ "+m.Bonus;
                if (Btn($"{m.Person}    /    {m.Name}    •    {status}",s.Tracked==m.Id))
                {
                    requestId=m.Id;
                    Visit("mission");
                }
            }
            if (local && Btn("Todas as encomendas")) Visit("story");
        }

        void RequestMenu()
        {
            var m=Story.Get(requestId);
            if(m==null) return;
            Title(m.Person+"    /    "+m.Name);
            if(s.Done.Contains(m.Id)) { Text(m.Memory); return; }
            Text(m.Dialogue);
            Text(m.Description);
            Text($"Adicional de $ {m.Bonus} ao avaliar e vender o projeto. Sem prazo.");
            Row();
            bool active=s.Jobs.Contains(m.Id);
            if (Btn(active?"Cancelar pedido":"Aceitar pedido",!active))
                Msg(Story.Accept(s,m.Id));
            if (active && Btn(s.Tracked==m.Id?"Ocultar objetivo":"Acompanhar",true))
                s.Tracked=s.Tracked==m.Id?"":m.Id;
            EndRow();
            orders ??= Story.Examples();
            var plan=orders.Find(p=>p.Name.StartsWith(m.Id+" "));
            if(plan!=null && Btn("Ver exemplo de montagem")) Preview(plan);
        }

        void FinaleMenu()
        {
            if(panel=="ending")
            {
                Title(Story.Endings[finaleChoice-1]);
                Text("Você poderá repetir o encontro e escolher outro desfecho. As construções ficam na oficina.");
                if(Btn("Iniciar encontro",true))
                {
                    Msg(Story.Finish(s,finaleChoice));
                    Save();
                    Close();
                    Finale();
                }
                return;
            }
            Text("A garagem está aberta. Quem vai sentar na quinta cadeira?");
            for(int i=0;i<Story.Endings.Length;i++)
                if(Btn(Story.Endings[i],s.Ending==i+1)) { finaleChoice=i+1; Visit("ending"); }
        }

        bool Preference(string name,bool enabled)
        {
            return Btn(name+(enabled?"   •   Sim":"   •   Não"),enabled) ? !enabled : enabled;
        }
        float Adjust(string label,float value,float step,float min,float max)
        {
            Row();
            if(Command("−",false,106)) value=Math.Max(min,value-step);
            Text($"{label}    {value:0.##}");
            if(Command("+",false,106)) value=Math.Min(max,value+step);
            EndRow();
            return value;
        }
        void SettingsMenu()
        {
            s.Sensitivity=Adjust("Sensibilidade",s.Sensitivity,.1f,.2f,2.5f);
            s.Stick=Adjust("Raio do joystick",s.Stick,5,54,105);
            Row();
            s.LeftHanded=Preference("Canhoto",s.LeftHanded);
            s.Inverted=Preference("Inverter olhar",s.Inverted);
            s.ReducedMotion=Preference("Reduzir movimento",s.ReducedMotion);
            EndRow();
            Row();
            s.HighContrast=Preference("Alto contraste",s.HighContrast);
            s.LargeText=Preference("Texto maior",s.LargeText);
            s.Shadows=Preference("Sombras",s.Shadows);
            EndRow();
            Row();
            s.Sound=Preference("Efeitos",s.Sound);
            s.Music=Preference("Música",s.Music);
            if(Btn("Atalhos")) Visit("shortcuts");
            EndRow();
            Title("Tinta do pincel");
            Row();
            foreach(string pair in new[]{"227d88Lago","eb7132Coral","f5c443Ouro","e8e6d9Marfim","253846Grafite","328248Folha"})
                if(Btn(pair.Substring(6),s.Color==pair.Substring(0,6))) s.Color=pair.Substring(0,6);
            EndRow();
            Title("Manutenção");
            foreach(var tool in s.Wear.ToArray())
                if(tool.Count>0 && Btn($"Revisar {tool.Item}   /   desgaste {tool.Count}%"))
                    Msg(Workshop.Maintain(s,tool.Item));
        }

        void ShortcutMenu()
        {
            Text("Escolha uma posição e depois uma ferramenta da mochila.");
            Row();
            for(int i=0;i<s.Shortcuts.Length;i++)
                if(Btn((i+1)+" • "+s.Shortcuts[i],shortcutIndex==i)) shortcutIndex=i;
            EndRow();
            foreach(var spec in Catalog.Items.Values)
                if(spec.Kind=="Ferramentas" && s.Count(spec.Item)>0 && Btn(spec.Item,s.Shortcuts[shortcutIndex]==spec.Item))
                    s.Shortcuts[shortcutIndex]=spec.Item;
        }

        void GuideMenu()
        {
            if(panel=="guide")
            {
                Title("Acenda o primeiro LED");
                Text("Use a luminária de bancada ou coloque bateria, chave, resistor de 220 Ω e LED amarelo. Equipe o alicate e selecione os dois bornes de cada fio.");
                Text("Positivo da bateria → chave → resistor → ânodo do LED. Ligue o cátodo ao negativo da bateria. Feche a chave. A corrente esperada é de 18,2 mA.");
                Text("Abra o monitor para medir. A carga do capacitor muda com o tempo. O LDR usa iluminação ajustada pelo jogador. Esta simulação não orienta instalações reais.");
                return;
            }
            Text("Ande com o joystick e arraste a área livre para olhar. Use a mochila para posicionar uma peça sobre a bancada.");
            Text("Marque uma peça como referência. Encoste uma segunda peça e aplique a ferramenta de união. Óculos, máscara, avental e luvas ajudam a proteger contra acidentes.");
            Text("Guarde o modelo antes de vender o conjunto. Consulte o caderno para escolher encomendas opcionais. A loja fica do outro lado da rua.");
            if(Btn("Experimentos de 6 V")) Visit("lab");
        }

        void KitchenMenu()
        {
            Title($"Saciedade   {s.Food:0} / 100");
            Meal("Pão na chapa",2,24);
            Meal("Ovos mexidos",4,46);
            Meal("Prato da casa",8,85);
            Meal("Água e fruta do quintal",0,10);
        }
        void Meal(string name,int cost,int gain)
        {
            if(!Btn($"{name}    +{gain}   /   $ {cost}")) return;
            if(s.Cash<cost || s.Food>=100) { Msg("Confira seu saldo e saciedade"); return; }
            s.Cash-=cost;
            s.Food=Math.Min(100,s.Food+gain);
            s.Hp=Math.Min(100,s.Hp+gain*.15);
            s.Clock+=cost;
            Sound("cozinha");
            Close();
            Msg(name+" • refeição pronta");
        }

        void TransferMenu()
        {
            if(panel=="import")
            {
                Text(importSummary);
                Text("A partida carregada será substituída pela cópia selecionada.");
                if(Btn("Confirmar importação",true))
                {
                    if(ImportCode(importText)) { Close(); Msg("Partida importada"); }
                    else Msg("Não foi possível importar.");
                }
                return;
            }
            Text("Copie o progresso e guarde o código completo em um arquivo pessoal.");
            if(Btn("Copiar código da partida",true))
            {
                string code=ExportCode();
                if(string.IsNullOrEmpty(code)) Msg("Falha ao gerar o código");
                else { GUIUtility.systemCopyBuffer=code; Msg("Código copiado"); }
            }
            if(Btn("Ler código da área de transferência"))
            {
                importText=(GUIUtility.systemCopyBuffer??"").Trim();
                importSummary=TransferSummary(importText);
                if(string.IsNullOrEmpty(importSummary)) Msg("Código inválido ou incompleto");
                else Visit("import");
            }
        }
    }
}
