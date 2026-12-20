extends RefCounted
const C=preload("res://electronics/components.gd")
const LESSONS={
	"Campainha de bancada":"Aperte o botão e ouça o buzzer durante um segundo.",
	"Luz regulável":"Gire o reostato e observe a corrente no LED azul.",
	"Sensor de luz":"Mude a luz que incide no LDR e compare o brilho do LED verde.",
	"Reserva de carga":"Ligue por dois segundos. Desligue e acompanhe a descarga.",
	"Teste do fusível":"Ligue o motor. O fusível abre o circuito acima de 250 mA.",
	"Luminária de bancada":"Acenda o LED amarelo e confira a corrente de 18,2 mA.",
	"Motor com chave":"Ligue o motor e meça seu consumo de 200 mA."
}
var ui
var w
var display
var meter
var title
var action
var next_part
var hide_button
var zoom_button
var lens
var frame
var hidden=[]
var selected=0
var group=[]
var actuator=0

func _init(hud):
	ui=hud
	w=ui.game.work
	display=Panel.new()
	ui.root.add_child(display)
	ui.layout(display,Vector2.ZERO,Vector2(24,152),Vector2(320,215))
	display.add_theme_stylebox_override("panel",ui.skin("0c252ef3",18,"58b6a7"))
	display.mouse_filter=Control.MOUSE_FILTER_IGNORE
	title=ui.label(display,"",20)
	title.position=Vector2(19,9)
	title.size=Vector2(229,42)
	title.horizontal_alignment=HORIZONTAL_ALIGNMENT_LEFT
	meter=ui.label(display,"",22)
	meter.position=Vector2(10,55)
	meter.size=Vector2(300,76)
	meter.add_theme_color_override("font_color",Color("8ff2c6"))
	hide_button=ui.layout(ui.button(ui.root,"×",stop),Vector2.ZERO,Vector2(279,155),Vector2(58,58))
	action=ui.layout(ui.button(ui.root,"",operate,true),Vector2.ZERO,Vector2(36,296),Vector2(153,58))
	next_part=ui.layout(ui.button(ui.root,"Medir  ›",cycle),Vector2.ZERO,Vector2(198,296),Vector2(132,58))
	zoom_button=ui.layout(ui.button(ui.root,"Ampliar bancada",zoom),Vector2.ZERO,Vector2(24,376),Vector2(320,58))
	stop()

func visibility(show):
	for item in [display,hide_button,action,next_part,zoom_button]: item.visible=show

func stop():
	leave_view()
	selected=0
	group.clear()
	actuator=0
	visibility(false)

func monitor(id):
	stop()
	if not w.s.parts.has(id): return
	selected=id
	for key in w.group(id):
		var item=w.s.parts[key].item
		if item not in C.RATINGS: continue
		group.append(key)
		if item in ["Botão","Interruptor","LDR","Reostato"] and (not actuator or key==id): actuator=key
	if not group: return stop()
	if not selected in group: selected=group[0]
	ui.close()
	update()

func focus(id):
	monitor(id)
	for item in ["Capacitor","Buzzer","LED azul","LED verde","LED","Lâmpada","Motor"]:
		for key in group:
			if w.s.parts[key].item==item:
				selected=key
				return

func cycle():
	if group:
		selected=group[(group.find(selected)+1)%group.size()]
		update()

func operate():
	if not w.s.parts.has(selected): return stop()
	if not actuator or not w.s.parts.has(actuator):
		leave_view()
		return ui.piece(selected)
	var p=w.s.parts[actuator]
	if p.item in ["Interruptor","Botão"]: w.toggle(actuator)
	else:
		var v=p.get("setting",0.5)
		w.adjust(actuator,0.0 if v>=1.0 else minf(v+0.25,1.0))
	update()

func update():
	if not selected: return
	if not w.s.parts.has(selected): return stop()
	if ui.modal or w.pending or ui.game.arrival or (not lens and ui.game.player.pivot.global_position.distance_to(w.s.parts[selected].pos)>3.8):
		visibility(false)
		return
	visibility(true)
	var p=w.s.parts[selected]
	var reading=w.circuits.get(selected,{"ma":0.0,"v":0.0,"status":"Sem alimentação"})
	title.text="CC    /    "+p.item+"  #"+str(selected)
	var status=reading.status
	for key in group:
		var state=w.circuits.get(key,{}).get("status","")
		if state.begins_with("Curto") or state in ["Fusível desarmado","Capacitor invertido","Rede complexa"]:
			status=state
			break
	if status=="Curto ou sobrecarga no LED": status="Sobrecarga no LED"
	if status.length()>23: status="Confira a alimentação"
	meter.text="%.2f V     %.1f mA\n%s" % [reading.v,reading.ma,status]
	next_part.disabled=group.size()<2
	if lens:
		ui.hint.hide()
		frame.transform=Transform3D(p.rot,p.pos+p.rot.y*(p.size.y*0.5+0.002))
	action.text="Inspecionar"
	if actuator and w.s.parts.has(actuator):
		var a=w.s.parts[actuator]
		match a.item:
			"Botão": action.text="Pressionar"
			"Interruptor": action.text="Desligar" if a.get("on",false) else "Ligar"
			"LDR": action.text="Luz  %d%%  ›" % roundi(100*a.get("setting",0.5))
			"Reostato": action.text="%d Ω  ›" % roundi(1000*a.get("setting",0.5))

func open():
	ui.panel("Bancada elétrica    /    6 V")
	var top=ui.line(ui.rows)
	ui.button(top,"  Componentes  ",inventory,true)
	ui.button(top,"  Usar alicate  ",equip.bind("Alicate"))
	ui.button(top,"  Multímetro  ",equip.bind("Multímetro"))
	ui.button(top,"  Guia  ",guide)
	ui.label(ui.rows,"Escolha uma montagem. O jogo desconta os materiais ao posicionar.",20)
	for name_item in LESSONS:
		var plan=w.examples[name_item]
		var row=ui.line(ui.rows)
		var b=ui.button(row,name_item,w.copy_plan.bind(plan))
		b.custom_minimum_size.x=316
		var note=ui.label(row,LESSONS[name_item],18)
		note.custom_minimum_size.x=540
		note.autowrap_mode=TextServer.AUTOWRAP_WORD_SMART
		note.horizontal_alignment=HORIZONTAL_ALIGNMENT_LEFT

func guide():
	ui.panel("Da bateria ao circuito")
	for text in [
		"1    A bateria cria uma diferença de 6 V entre os bornes. Para haver corrente, o caminho precisa voltar ao outro polo.",
		"2    Use o alicate. Inspecione uma peça, escolha um borne e repita na outra. O ferro de solda consome estanho.",
		"3    Experimente bateria, resistor de 220 Ω e LED amarelo em série. O LED precisa de um resistor e tem polaridade. A faixa do diodo indica o cátodo.",
		"4    O LED usa cerca de 2 V. Sobram 4 V no resistor. Divida 4 por 220 para obter 0,0182 A, ou seja, 18,2 mA.",
		"5    O painel acompanha o circuito enquanto você joga. Use Medir para alternar a peça observada. A ficha da peça permite reabrir o painel.",
		"6    O capacitor guarda carga. Feche a chave, espere e abra. Veja a tensão diminuir enquanto o LED consome a energia acumulada.",
		"7    Curto ou polaridade incorreta? Desfaça a conexão na ficha da peça. A bancada simula baixa tensão e não serve para orientar instalações reais."]:
		var n=ui.label(ui.rows,text,21)
		n.autowrap_mode=TextServer.AUTOWRAP_WORD_SMART
		n.custom_minimum_size.x=856
		n.horizontal_alignment=HORIZONTAL_ALIGNMENT_LEFT
	ui.button(ui.rows,"Ver montagens",open,true)

func equip(tool):
	if w.s.bag.get(tool,0)<1: return ui.toast("Retire a ferramenta do depósito ou compre na loja")
	if w.s.tool==tool: ui.close()
	else: ui.game.equip(tool)

func inventory():
	ui.category="Elétrica"
	ui.inventory()

func inspect(id):
	var p=w.s.parts[id]
	ui.label(ui.rows,C.RATINGS[p.item],20)
	if p.item in ["Reostato","LDR"]:
		var level=p.get("setting",0.5)
		ui.label(ui.rows,"Ajuste de %d%%    •    %.0f Ω" % [level*100,C.ohms(p.item,level)],20)
		var row=ui.line(ui.rows)
		for i in 5:
			var b=ui.button(row,"%d%%" % (i*25),set_level.bind(id,i*0.25),is_equal_approx(level,i*0.25))
			b.size_flags_horizontal=Control.SIZE_EXPAND_FILL
	if w.s.tool=="Multímetro": ui.label(ui.rows,w.circuit.reading(id),20)
	var controls=ui.line(ui.rows)
	if p.item=="Interruptor": ui.button(controls,"Desligar" if p.get("on",false) else "Ligar",w.toggle.bind(id),true)
	if p.item=="Botão": ui.button(controls,"Pressionar por 1 s",w.toggle.bind(id),true)
	ui.button(controls,"Monitorar circuito",monitor.bind(id))
	ui.button(controls,"Bancada de 6 V",open)
	var pair=ui.line(ui.rows)
	for i in 2:
		var mark=("−" if i else "+") if p.item in C.POLAR else ("B" if i else "A")
		if p.item=="Diodo": mark="K" if i else "A"
		var b=ui.button(pair,"Terminal "+mark+("   /   preto" if i else "   /   vermelho"),ui.terminal.bind(id,i))
		b.size_flags_horizontal=Control.SIZE_EXPAND_FILL
	ui.label(ui.rows,"Use alicate ou ferro de solda e selecione um borne em cada peça.",18)
	if w.pin: ui.label(ui.rows,"Primeiro borne   /   #%d   %s" % [w.pin[0],"vermelho" if not w.pin[1] else "preto"],18)

func set_level(id,level):
	w.adjust(id,level)
	monitor(id)

# Câmera externa no próprio mundo. A medida e os controles continuam ao vivo.
func zoom():
	if lens:
		leave_view()
		return
	if not selected or w.pending: return
	ui.reset_gestures()
	var base=w.s.parts[group[0]]
	var bounds=AABB(-base.size*0.5,base.size)
	for key in group:
		var p=w.s.parts[key]
		var rel=Transform3D(base.rot.transposed()*p.rot,base.rot.transposed()*(p.pos-base.pos))
		bounds=bounds.merge(rel*AABB(-p.size*0.5,p.size))
	var h=bounds.size
	var aspect=ui.root.size.aspect()
	var span=maxf(0.56,maxf((h.x+0.24)/(aspect*0.63),h.z+0.39+h.y*0.4))
	lens=Camera3D.new()
	ui.game.add_child(lens)
	lens.projection=Camera3D.PROJECTION_ORTHOGONAL
	lens.size=span
	lens.near=0.012
	lens.far=8+h.length()
	var center=base.pos+base.rot*(bounds.get_center()+Vector3(-0.125*aspect*span,0.055,0))
	var direction=base.rot*Vector3(0,1,0.36).normalized()
	lens.position=center+direction*(0.35+h.y/2.0+h.z*0.18)
	lens.look_at(center,base.rot.y)
	lens.current=true
	frame=Node3D.new()
	ui.game.add_child(frame)
	var paint=StandardMaterial3D.new()
	paint.shading_mode=BaseMaterial3D.SHADING_MODE_UNSHADED
	paint.albedo_color=Color("69efc9")
	for side in [-1,1]:
		for axis in [0,1]:
			var offset=Vector3(side*0.163,0,0) if axis==0 else Vector3(0,0,side*0.113)
			var dims=Vector3(0.007,0.004,0.232) if axis==0 else Vector3(0.326,0.004,0.007)
			var edge=w.G.mesh(frame,offset,dims,"69efc9")
			edge.material_override=paint
			edge.cast_shadow=GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	update()
	for n in ui.buttons+[ui.joystick,ui.root.get_child(1),ui.game.held,ui.game.player.avatar]:
		if n and n.visible and n not in [zoom_button,action,next_part,hide_button]:
			hidden.append(n)
			n.hide()
	zoom_button.text="Voltar à oficina"
	ui.toast("Toque em uma peça para medir")

func leave_view():
	if not lens: return
	ui.game.player.camera.current=true
	lens.queue_free()
	frame.queue_free()
	frame=null
	lens=null
	ui.reset_gestures()
	for n in hidden:
		if is_instance_valid(n): n.show()
	hidden.clear()
	zoom_button.text="Ampliar bancada"

func tap_view(point):
	for b in [zoom_button,action,next_part,hide_button]:
		if b.visible and not b.disabled and b.get_global_rect().has_point(point):
			b.pressed.emit()
			return
	var hit=ui.game.player.ray(lens.project_ray_origin(point),lens.project_ray_normal(point)*lens.far,2)
	if not hit: return
	var id=hit.collider.get_meta("id",0)
	if id not in group: return
	selected=id
	if w.s.parts[id].item in ["Interruptor","Botão","LDR","Reostato"]: actuator=id
	ui.game.sound.play("ui")
	update()
