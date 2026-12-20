extends CanvasLayer
var root=Control.new()
var game
var hint
var notice
var joystick
var knob
var bar
var modal
var rows
var message_time=0

var pad_id=-1
var view_id=-1
var pad_center=Vector2.ZERO
var radius=76.0
var buttons=[]


func skin(color,r=14,border="00000000"):
	var style=StyleBoxFlat.new()
	style.bg_color=Color(color)
	style.set_corner_radius_all(r)
	style.border_color=Color(border)
	style.set_border_width_all(1)
	style.content_margin_left=12
	style.content_margin_right=12
	return style

func label(parent,caption,sz=22):
	var n=Label.new()
	n.text=caption
	n.horizontal_alignment=HORIZONTAL_ALIGNMENT_CENTER
	n.vertical_alignment=VERTICAL_ALIGNMENT_CENTER
	n.add_theme_font_size_override("font_size",sz)
	n.mouse_filter=Control.MOUSE_FILTER_IGNORE
	parent.add_child(n)
	return n

func button(parent,caption,action,accent=false):
	var b=Button.new()
	b.text=caption
	b.custom_minimum_size=Vector2(0,58)
	b.focus_mode=Control.FOCUS_NONE
	b.add_theme_font_size_override("font_size",21)
	for state in ["normal","hover","pressed"]:
		b.add_theme_stylebox_override(state,skin(("ffbc55" if accent else "162e39ee") if state=="normal" else ("ffd981" if accent else "35626a"),13,"ffffff30"))
		b.add_theme_color_override("font_color" if state=="normal" else "font_"+state+"_color",Color("172c35") if accent else Color.WHITE)
	b.pressed.connect(game.sound.play.bind("ui"))
	b.pressed.connect(action)
	parent.add_child(b)
	if parent==root: buttons.append(b)
	return b

func layout(n,anchor,offset,dims):
	n.set_anchor(SIDE_LEFT,anchor.x)
	n.set_anchor(SIDE_TOP,anchor.y)
	n.size=dims
	n.position=root.size*anchor+offset
	n.set_anchor(SIDE_RIGHT,anchor.x,true)
	n.set_anchor(SIDE_BOTTOM,anchor.y,true)
	return n

func _ready():
	game=get_parent()
	add_child(root)
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	root.mouse_filter=Control.MOUSE_FILTER_IGNORE
	bar=layout(label(root,"",21),Vector2.ZERO,Vector2(24,22),Vector2(450,54))
	bar.add_theme_stylebox_override("normal",skin("102631ed"))
	layout(label(root,"+",31),Vector2(0.5,0.5),Vector2(-16,-20),Vector2(32,40)).add_theme_color_override("font_outline_color",Color.BLACK)
	root.get_child(1).add_theme_constant_override("outline_size",5)
	hint=layout(label(root,"",20),Vector2(0.5,0.5),Vector2(-280,46),Vector2(560,43))
	hint.add_theme_stylebox_override("normal",skin("102631da"))
	notice=layout(label(root,"",22),Vector2(0.5,0),Vector2(-370,92),Vector2(740,50))
	notice.add_theme_stylebox_override("normal",skin("21555aef"))
	joystick=Panel.new()
	root.add_child(joystick)
	joystick.add_theme_stylebox_override("panel",skin("162e3977",160,"ffffffaa"))
	knob=Panel.new()
	joystick.add_child(knob)
	knob.size=Vector2(64,64)
	knob.add_theme_stylebox_override("panel",skin("fffbecb0",32))
	pad(76)
	workshop_buttons()
	time_label=layout(label(root,"",20),Vector2(0.5,0),Vector2(4,22),Vector2(195,54))
	time_label.add_theme_stylebox_override("normal",skin("132f39cb"))
	health=gauge(Vector2(65,65),"f5775c")
	hunger=gauge(Vector2(202,65),"eabb54")
	layout(button(root,"Menu",game.pause_menu),Vector2(1,0),Vector2(-134,20),Vector2(110,58))
	layout(button(root,"Câmera",func(): game.player.third=not game.player.third),Vector2(1,0),Vector2(-273,20),Vector2(129,58))
	layout(button(root,"Interagir",game.interact,true),Vector2.ONE,Vector2(-192,-111),Vector2(162,78))
	layout(button(root,"Pular",func(): game.player.jump=true),Vector2.ONE,Vector2(-154,-183),Vector2(124,60))
	regular.append(buttons[-1])
	regular.append(buttons[-2])

func pad(r):
	radius=r
	layout(joystick,Vector2(0,1),Vector2(46,-2*r-46),Vector2.ONE*r*2)
	knob.position=Vector2.ONE*(r-32)

func toast(msg):
	notice.text=msg
	message_time=3.3

func _process(dt):
	message_time-=dt
	notice.visible=message_time>0
	hint.visible=hint.text!=""

func reset_gestures():
	pad_id=-1
	view_id=-1
	zoom_id=-1
	game.player.move=Vector2.ZERO
	game.player.jump=false
	knob.position=Vector2.ONE*(radius-32)

var heading
func panel(title):
	close()
	reset_gestures()
	modal=ColorRect.new()
	add_child(modal)
	modal.color=Color("071922aa")
	modal.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	var p=PanelContainer.new()
	modal.add_child(p)
	p.add_theme_stylebox_override("panel",skin("10252dfc",23,"72b4aa"))
	p.set_anchors_preset(Control.PRESET_CENTER)
	p.offset_left=-470
	p.offset_right=470
	p.offset_top=-315
	p.offset_bottom=315
	var v=VBoxContainer.new()
	p.add_child(v)
	v.add_theme_constant_override("separation",10)
	var top=line(v)
	heading=label(top,title,28)
	heading.size_flags_horizontal=Control.SIZE_EXPAND_FILL
	button(top,"  Voltar  ",close,true)
	var scroll=ScrollContainer.new()
	v.add_child(scroll)
	scroll.size_flags_vertical=Control.SIZE_EXPAND_FILL
	scroll.horizontal_scroll_mode=ScrollContainer.SCROLL_MODE_DISABLED
	rows=VBoxContainer.new()
	rows.size_flags_horizontal=Control.SIZE_EXPAND_FILL
	rows.add_theme_constant_override("separation",8)
	scroll.add_child(rows)
	return v

func line(parent):
	var h=HBoxContainer.new()
	h.add_theme_constant_override("separation",9)
	parent.add_child(h)
	return h

func close():
	if modal:
		modal.hide()
		modal.queue_free()
		modal=null

func _input(e):
	if game.arrival:
		if e is InputEventKey and e.pressed: game.arrival.finish()
		return
	if e is InputEventKey and e.pressed and not e.echo:
		if e.keycode==KEY_ESCAPE:
			if modal: close()
			elif game.work.pending: game.work.cancel()
			else: game.pause_menu()
		elif not modal: game.shortcut(e.keycode)
	if modal: return
	if e is InputEventScreenTouch:
		if e.pressed:
			for b in buttons:
				if b.is_visible_in_tree() and b.get_global_rect().has_point(e.position):
					get_viewport().set_input_as_handled()
					b.pressed.emit()
					return
			pad_center=joystick.position+Vector2.ONE*radius
			if pad_id<0 and e.position.distance_to(pad_center)<radius+32:
				pad_id=e.index
				stick(e.position)
			elif view_id<0:
				view_id=e.index
				first_touch=e.position
			elif zoom_id<0:
				zoom_id=e.index
				zoom_origin=e.position.distance_to(first_touch)
		else:
			if e.index==pad_id:
				pad_id=-1
				stick(pad_center)
			if e.index==view_id:
				view_id=-1
				zoom_id=-1
			if e.index==zoom_id: zoom_id=-1
		get_viewport().set_input_as_handled()
	elif e is InputEventScreenDrag:
		if e.index==pad_id: stick(e.position)
		elif e.index==view_id:
			first_touch=e.position
			if zoom_id<0: game.drag(e.relative,e.position)
		elif e.index==zoom_id:
			var distance=e.position.distance_to(first_touch)
			game.player.camera.fov=clampf(game.player.camera.fov+(zoom_origin-distance)*0.09,40,87)
			zoom_origin=distance
		get_viewport().set_input_as_handled()
	elif e is InputEventMouseMotion and (e.button_mask & MOUSE_BUTTON_MASK_RIGHT):
		game.player.look(e.relative,game.state.sens)

func stick(pos):
	game.player.move=((pos-pad_center)/radius).limit_length()
	knob.position=Vector2.ONE*(radius-32)+game.player.move*radius*0.75

var controls=[]
var regular=[]
var category="Madeira"
var amount=1
var mode="Mochila"
var search=""
var feedback

var placed=false
var toolbtn

func workshop_buttons():
	regular.append(layout(button(root,"Mochila",inventory),Vector2(0,0),Vector2(488,20),Vector2(134,58)))
	toolbtn=layout(button(root,"Usar",game.use_tool),Vector2.ONE,Vector2(-387,-111),Vector2(180,78))
	regular.append(toolbtn)
	for i in 4:
		var name_tool=["Trena","Serrote","Furadeira","Chave"][i]
		regular.append(layout(button(root,name_tool,game.equip.bind(name_tool)),Vector2(0.5,1),Vector2(-295+i*126,-87),Vector2(120,61)))
	var work=game.work
	var specs=[
		["Colocar",work.place],["Cancelar",work.cancel],
		["Girar X",work.rotate_step.bind(0)],["Girar Y",work.rotate_step.bind(1)],["Girar Z",work.rotate_step.bind(2)],
		["Grade",cycle_grid],["Encaixe",toggle_snap],["Alinhar",align_piece],
		["X −",nudge.bind(Vector3.LEFT)],["X +",nudge.bind(Vector3.RIGHT)],["Y −",nudge.bind(Vector3.DOWN)],["Y +",nudge.bind(Vector3.UP)],["Z −",nudge.bind(Vector3.FORWARD)],["Z +",nudge.bind(Vector3.BACK)]]
	for i in specs.size():
		var col=i%2
		var row=i/2
		var pos=Vector2(-300+col*142,-89-row*67)
		var b=layout(button(root,specs[i][0],specs[i][1],i==0),Vector2.ONE,pos,Vector2(134,59))
		controls.append(b)
		b.hide()

	var angle_btn=layout(button(root,"90°",step_angle),Vector2(0,0),Vector2(487,20),Vector2(134,58))
	angle_btn.hide()
	controls.append(angle_btn)

func cycle_grid():
	var w=game.work
	w.grid=0.01 if w.grid==0.05 else (0.0 if w.grid==0.01 else 0.05)

func align_piece():
	var w=game.work
	w.pending.p.rot=w.s.parts[w.mark].rot if w.s.parts.has(w.mark) else Basis.IDENTITY
	w.offset=Vector3.ZERO

func nudge(delta):
	var w=game.work
	w.offset+=delta*maxf(w.grid,0.005)

func toggle_snap():
	game.work.snap=not game.work.snap
	toast("Encaixe central ligado" if game.work.snap else "Encaixe desligado")

func placement(on):
	placed=on
	for b in controls: b.visible=on
	for b in regular: b.visible=not on

func inventory(kind="Mochila"):
	amount=1
	mode=kind
	search=""
	var v=panel(kind+"    /    $ "+str(game.state.cash))
	var header=line(v)
	v.move_child(header,1)
	var filter=LineEdit.new()
	filter.placeholder_text="Buscar em tudo"
	filter.custom_minimum_size=Vector2(245,60)
	filter.add_theme_font_size_override("font_size",21)
	header.add_child(filter)
	filter.text_changed.connect(func(t): search=t; refresh())
	var pick=OptionButton.new()
	pick.add_theme_font_size_override("font_size",21)
	for c in game.work.catalog.CATEGORIES: pick.add_item(c)
	pick.selected=game.work.catalog.CATEGORIES.find(category)
	pick.custom_minimum_size=Vector2(225,58)
	header.add_child(pick)
	pick.item_selected.connect(func(i): category=pick.get_item_text(i); filter.clear(); search=""; refresh())
	for count in [1,5,10]:
		button(header,"× "+str(count),func(): amount=count; refresh())
	feedback=label(v,"",20)
	v.move_child(feedback,2)
	refresh()

func refresh(msg=""):
	var w=game.work
	var s=w.s
	heading.text=mode+"    /    $ "+str(s.cash)
	feedback.text=msg if msg else "Quantidade selecionada   × %d     •     Saldo   $ %d" % [amount,s.cash]
	for n in rows.get_children(): w.clear_node(n)
	for id in w.catalog.items:
		var item=w.catalog.items[id]
		if search!="" and not id.to_lower().contains(search.to_lower()): continue
		if search=="" and category!=item.kind: continue
		var count=s.bag.get(id,0)
		if mode=="Mochila" and not count: continue
		var row=line(rows)
		var info=label(row,"%s   × %d\n%s" % [id,count,w.catalog.describe(id)],19)
		info.horizontal_alignment=HORIZONTAL_ALIGNMENT_LEFT
		info.size_flags_horizontal=Control.SIZE_EXPAND_FILL
		if mode=="Loja":
			button(row,"Comprar %d  •  $ %d" % [amount,item.price*amount],purchase.bind(id),true)
		elif mode=="Mochila":
			if item.dims!=Vector3.ZERO:
				button(row,"Posicionar",w.begin.bind(id),true)
			elif item.kind=="Ferramentas":
				button(row,"Guardar" if s.tool==id else "Equipar",game.equip.bind(id),true)
			elif item.kind=="Proteção":
				button(row,"Retirar" if id in s.gear else "Vestir",gear.bind(id),true)
		else:
			button(row,"Guardar",move_item.bind(id,true))
			button(row,"Retirar   •  %d" % s.storage.get(id,0),move_item.bind(id,false),true)
	if not rows.get_child_count(): label(rows,"Nenhum item nesta seção.")

func purchase(id):
	var ok=game.work.buy(id,amount)
	refresh(("Compra feita  •  %s × %d    /    $ %d disponíveis" % [id,amount,game.state.cash]) if ok else "Saldo insuficiente")

func move_item(id,deposit):
	var s=game.state
	var ok=game.work.transfer(id,amount,s.bag if deposit else s.storage,s.storage if deposit else s.bag)
	refresh("Transferência concluída" if ok else "Confira a quantidade ou retire o equipamento em uso")

func gear(id):
	var worn=game.state.gear
	if id in worn: worn.erase(id)
	else: worn.append(id)
	refresh("Equipado   /   "+", ".join(worn))

func piece(id):
	var w=game.work
	var p=w.s.parts[id]
	panel("%s    /    #%d" % [p.item,id])
	label(rows,"%.1f × %.1f × %.1f mm    •    %.2f kg    •    Peças no conjunto (%d)" % [p.size.x*1000,p.size.y*1000,p.size.z*1000,p.kg,w.group(id).size()])
	if p.item in w.catalog.REPAIRS.TASKS:
		label(rows,"Reparado" if p.get("repaired",false) else w.catalog.describe(p.item),20)
	if w.catalog.items[p.item].kind=="Elétrica":
		var ratings={"Fusível":"Rearmável • 250 mA","Resistor":"220 Ω • tolerância de 5%","LED":"2 V • limite de 30 mA","Bateria":"6 V CC • limite de 600 mA","Motor":"6 V • 200 mA nominais","Diodo":"Queda direta de 0,6 V"}
		if ratings.has(p.item): label(rows,ratings[p.item],20)
		if w.s.tool=="Multímetro": label(rows,w.circuit.reading(id),20)
		if p.item=="Interruptor": button(rows,"Desligar" if p.get("on",false) else "Ligar",w.toggle.bind(id),true)
		var pair=line(rows)
		for i in 2:
			var b=button(pair,"Terminal +   /   vermelho" if not i else "Terminal −   /   preto",terminal.bind(id,i))
			b.size_flags_horizontal=Control.SIZE_EXPAND_FILL
		label(rows,"Equipe Alicate ou Ferro de solda e toque nos dois terminais.",18)
		if w.pin: label(rows,"Primeiro terminal   /   #%d   %s" % [w.pin[0],"+" if not w.pin[1] else "−"],18)
	button(rows,"Avaliar e vender",evaluate.bind(id),true)
	var copies=line(rows)
	button(copies,"Salvar modelo",w.save_plan.bind(id))
	button(copies,"Duplicar com estoque",w.copy_plan.bind(w.blueprint(id)))
	button(rows,"Mover conjunto",w.begin.bind(p.item,id))
	button(rows,"Apoiar por gravidade",func(): close(); w.settle(id))
	if p.item in ["Dobradiça","Rolamento"]:
		button(rows,"Girar articulação",func(): close(); toast(w.adjust_joint(id)))
	button(rows,"Marcar como referência",func(): w.mark=id; close(); toast("Marcada • mire na segunda peça"))
	if w.s.tool and not (w.s.tool in ["Alicate","Ferro de solda"] and w.catalog.items[p.item].kind=="Elétrica"):
		button(rows,"Usar "+w.s.tool,func(): close(); game.use_on(id),true)
	button(rows,"Soltar uniões desta peça",func(): w.unlink(id); close())
	button(rows,"Guardar peça e soltar uniões",func(): close(); w.reclaim(id))
	if w.group(id).size()>1: button(rows,"Desmontar e guardar tudo",func(): close(); w.recover_all(id))

func terminal(id,side):
	game.sound.tool(game.state.tool)
	close()
	toast(game.work.terminal(id,side))

func evaluate(id):
	var q=game.work.market.quote(id)
	if q.is_empty():
		close()
		toast("Trabalhe ou monte a peça antes da venda")
		return
	panel("Avaliação    /    %d peças" % q.count)
	for row in [["Material consumido",q.cost],["Base garantida (2,5×)",q.base],["Complexidade e tamanho",q.complexity],["Acabamento",q.quality],["Funcionamento",q.function],["Trabalho",q.craft],["Serviço   "+q.service,q.extra],["LUCRO LÍQUIDO",q.profit]]:
		label(rows,"%s      $ %.2f" % row,22)
	button(rows,"Confirmar venda    /    $ %d" % q.total,func():
		close()
		toast("Vendido   + $ %d" % q.total if game.work.market.sell(id,q) else "Avaliação mudou • confira novamente"),true)

func plans():
	panel("Modelos    /    copiar usando estoque")
	for title in game.work.examples:
		var sample=game.work.examples[title]
		button(rows,"Exemplo    /    "+title,game.work.copy_plan.bind(sample),true)
	for title in game.state.plans:
		var plan=game.state.plans[title]
		button(rows,title+"     /     %d peças" % plan.parts.size(),game.work.copy_plan.bind(plan))
	if not game.state.plans: label(rows,"Os exemplos usam o estoque. Salve também seus próprios modelos.",19)

func request(person):
	var desc=game.work.market.JOBS[person]
	panel(person+"    /    "+desc[0])
	label(rows,desc[1])
	label(rows,"Pagamento adicional   $ %d     •     Sem prazo" % desc[2])
	label(rows,"Avalie e venda o conjunto pronto para receber o bônus.",20)
	var jobs=game.state.jobs
	button(rows,"Cancelar pedido" if person in jobs else "Aceitar pedido",func():
		if person in jobs: jobs.erase(person)
		else: jobs.append(person)
		close(),true)

var time_label
var health
var hunger
var zoom_id=-1
var first_touch
var zoom_origin
func gauge(pos,color):
	var g=ProgressBar.new()
	root.add_child(g)
	g.show_percentage=false
	g.add_theme_stylebox_override("background",skin("445456",3))
	g.add_theme_stylebox_override("fill",skin(color,3))
	g.mouse_filter=Control.MOUSE_FILTER_IGNORE
	return layout(g,Vector2.ZERO,pos,Vector2(110,6))

func settings():
	panel("Ajustes e ferramentas")
	var s=game.state
	label(rows,"Cor do pincel • selecione abaixo",18)
	for spec in [["Sensibilidade","sens",0.001,0.009,0.0005],["Controle","radius",54,105,1]]:
		var h=line(rows)
		label(h,spec[0]).custom_minimum_size=Vector2(240,65)
		var slider=HSlider.new()
		h.add_child(slider)
		slider.custom_minimum_size=Vector2(550,60)
		slider.min_value=spec[2]
		slider.max_value=spec[3]
		slider.step=spec[4]
		slider.value=s[spec[1]]
		slider.value_changed.connect(func(value): s[spec[1]]=value; pad(s.radius))
	button(rows,"Música   /   "+("ligada" if s.music else "desligada"),func(): s.music=not s.music; game.sound.tick(game); settings())
	button(rows,"Sombras   /   "+("ligadas" if s.shadow else "desligadas"),func(): s.shadow=not s.shadow; game.world.sun.shadow_enabled=s.shadow; settings())
	if s.tool:
		button(rows,"Manutenção  •  %s    /    desgaste %d%%    /    grátis" % [s.tool,s.wear.get(s.tool,0)],func(): s.wear[s.tool]=0; settings())
	var colors=line(rows)
	for color in [["Azul","227d88"],["Mostarda","e9a838"],["Tijolo","be4b35"],["Branco","f7efde"],["Preto","2a363d"]]:
		button(colors,color[0],func(): s.color=color[1]; settings(),s.color==color[1])

func help():
	panel("Guia rápido    /    oficina livre")
	for tip in [
		"Arraste para olhar. Use o círculo para andar e dois dedos para ampliar.",
		"Mire no centro ou toque com o mouse. Interagir abre opções da peça.",
		"Na mochila, posicione uma tábua. Arraste e confirme em Colocar.",
		"Marque a tábua em Interagir. Coloque outra peça encostada.",
		"Equipe Chave e use na segunda peça. Mover leva todo o conjunto.",
		"Grade alterna 5 cm, 1 cm e livre. Alinhar copia a orientação marcada.",
		"A trena mede. O serrote divide. O pincel usa a cor definida em Ajustes.",
		"Para soldar metais, vista a máscara em Proteção e marque o primeiro.",
		"Use luvas, óculos e avental. A cama fica no quarto, ao lado do depósito.",
		"Elétrica • equipe o alicate. Interaja em cada peça e escolha o terminal.",
		"Bateria +  →  chave +/−  →  resistor +/−  →  LED +/−  →  bateria −.",
		"Ligue o interruptor. Para um motor, ligue-o no lugar do resistor e LED.",
		"Avaliar e vender inclui todas as peças ligadas. Confirme só se quiser.",
		"A loja fica do outro lado da rua, sob o toldo laranja. Fale com os vizinhos.",
		"Use Modelos para recriar projetos. Cada cópia consome estoque.",
		"Godot Engine • godotengine.org/license    /    Kenney, Poly Haven e Poly Pizza • CC0"]:
		label(rows,tip,20).custom_minimum_size.y=44

func saved_pieces():
	panel("Peças trabalhadas")
	var items=game.state.get("offcuts",[])
	if items.is_empty(): label(rows,"Guarde uma peça cortada, furada ou acabada usando Interagir.")
	for i in items.size():
		var p=items[i]
		button(rows,"%s   /   %.1f × %.1f × %.1f cm     •     Posicionar" % [p.item,p.size.x*100,p.size.y*100,p.size.z*100],game.work.begin.bind(p.item,0,i),true)

func transfer_save():
	panel("Transferir partida")
	label(rows,"Use apenas códigos da sua própria partida. O código contém o progresso.",20)
	var msg=label(rows,"",19)
	button(rows,"Copiar partida",func():
		if game.save():
			DisplayServer.clipboard_set(game.archive.encode(game.state))
			msg.text="Código copiado. Cole num arquivo de texto ou no outro aparelho."
		else: msg.text="Não foi possível gravar")
	button(rows,"Ler código da área de transferência",func():
		var incoming=game.archive.decode(DisplayServer.clipboard_get())
		if not incoming:
			msg.text="Código inválido ou incompleto."
			return
		panel("Importar partida?")
		label(rows,"$ %d    /    %d peças. A partida atual ficará como cópia de segurança." % [incoming.cash,incoming.parts.size()],20)
		button(rows,"Substituir a partida neste aparelho",func():
			close()
			if game.save() and game.archive.write(incoming):
				game.restore()
				toast("Importação concluída")
			else: toast("Falha ao gravar a partida"),true))

func licenses():
	panel("Licenças e créditos")
	var block=RichTextLabel.new()
	block.custom_minimum_size=Vector2(866,498)
	block.add_theme_font_size_override("normal_font_size",18)
	rows.add_child(block)
	for path in ["LICENCAS.md","Ferramentas.md","Moveis.md","Bairro.md","KenneyFurniture.txt","LICENSE-city-kit-roads.txt","LICENSE-city-kit-suburban.txt","LICENSE-nature-kit.txt","Kenney.txt","Godot-LICENSE.txt","Godot-COPYRIGHT.txt"]:
		block.add_text(FileAccess.get_file_as_string("res://docs/"+path)+"\n")

func step_angle():
	var work=game.work
	work.angle=15 if work.angle==90 else (5 if work.angle==15 else 90)
	controls[-1].text=str(work.angle)+"°"
