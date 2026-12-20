extends Node3D
var life=preload("res://world/life.gd").new()
var sound=preload("res://audio/sound.gd").new()
var player=preload("res://player/controller.gd").new()
var world=preload("res://world/house.gd").new()
var ui=preload("res://ui/hud.gd").new()
var archive=preload("res://save/archive.gd").new()
var state={"version":1,"pos":Vector3(1,0.05,2.1),"yaw":0.0,"pitch":-0.31,"sens":0.004,"cash":2800,"hp":100.0,"food":92.0}
var work=preload("res://construction/workshop.gd").new()
var ops=preload("res://tools/operations.gd").new()
var held
var hand=Node3D.new()
var recover_spawn=false
var swing
var tool_model=preload("res://tools/models.gd")
var target={}
var action=""
var elapsed=0.0
var arrival
var skip_intro=false
var ready_to_save=false
var exiting=false

var validator=preload("res://save/validation.gd").new()

func _ready():
	work.init_state(state)
	validator.catalog=work.catalog
	validator.schema=state.duplicate(true)
	archive.validate=validator.valid
	add_child(sound)
	life.game=self
	add_child(world)
	add_child(player)
	player.camera.add_child(hand)
	add_child(work)
	add_child(ui)
	restore()
	ready_to_save=true
	get_tree().auto_accept_quit=false
	if not skip_intro and not state.intro:
		arrival=preload("res://ui/arrival.gd").new()
		add_child(arrival)

func restore():
	var data=archive.load_game()
	if data: state=data

	elif ready_to_save:
		ui.close()
		ui.toast("Nenhuma partida válida encontrada")
		return
	for key in work.catalog.items:
		if not state.bag.has(key):
			# Kit de expansão para partidas antigas. Zero em estoque permanece zero.
			state.bag[key]=4 if key in work.catalog.Components.EXTRAS else 0
	life.s=state
	world.sun.shadow_enabled=state.shadow
	player.position=state.pos
	recover_spawn=true
	player.third=state.get("view",false)
	player.rotation.y=state.yaw
	player.pivot.rotation.x=state.pitch
	player.velocity=Vector3.ZERO
	ui.close()
	work.restore(state)
	draw_tool()
	ui.pad(state.radius)

func save():
	if not ready_to_save: return false
	state.pos=player.position
	state.view=player.third
	state.yaw=player.rotation.y
	state.pitch=player.pivot.rotation.x
	return archive.write(state)

func _notification(what):
	if ready_to_save and what in [NOTIFICATION_APPLICATION_PAUSED,NOTIFICATION_APPLICATION_FOCUS_OUT]:
		ui.reset_gestures()
		save()
	if what==NOTIFICATION_WM_CLOSE_REQUEST and ready_to_save: exit_game()
	if what==NOTIFICATION_WM_GO_BACK_REQUEST and ready_to_save:
		if arrival:
			arrival.finish()
			return
		if ui.lab.lens: ui.lab.leave_view()
		elif ui.modal: ui.close()
		elif work.pending: work.cancel()
		else: pause_menu()

func _physics_process(dt):
	if exiting: return
	if recover_spawn:
		player.recover_position()
		recover_spawn=false
	if arrival:
		sound.tick(self)
		return
	sound.buzzer(self)
	if ui.modal or ui.lab.lens: return
	player.step(dt,3.5 if state.food>10 else 2.6)
	life.tick(dt)
	sound.tick(self)
	if held:
		held.visible=not player.third and not work.pending
		pose_hand()
	for key in state.parts:
		var part=state.parts[key]
		if part.heat>0:
			var hot=part.heat>45
			part.heat=maxf(0,part.heat-dt*3)
			if hot and part.heat<=45: work.cool(key)
	target=player.aim(get_viewport().get_visible_rect().size*0.5)
	action=target.collider.get_meta("act","") if target else ""
	ui.hint.text=action
	if target and is_instance_valid(target.collider) and target.collider.has_meta("id"):
		var id=target.collider.get_meta("id")
		ui.hint.text=action+"   #"+str(id)
		if work.mark: ui.hint.text+="    /    Referência #"+str(work.mark)
		if state.parts[id].heat>45: ui.hint.text+="    •    Quente"
	ui.toolbtn.text=state.tool if state.tool else "Mãos livres"
	if work.pending:
		ui.hint.text="Arraste até uma superfície"
		work.update_preview()
	ui.bar.text="Vida %d     Saciedade %d      $ %d" % [state.hp,state.food,state.cash]
	elapsed+=dt
	if elapsed>45:
		elapsed=0
		if not save(): ui.toast("Erro ao gravar a partida")

func drag(delta,_point):
	if work.pending: work.cursor=_point
	else: player.look(delta,state.sens)

func shortcut(code):
	if work.pending and code not in [KEY_E,KEY_R,KEY_V,KEY_SPACE]: return
	match code:
		KEY_E: interact()
		KEY_I: ui.inventory()
		KEY_F: use_tool()
		KEY_R: work.rotate_step(1)
		KEY_1,KEY_2,KEY_3,KEY_4: equip(["Trena","Serrote","Furadeira","Chave"][code-KEY_1])
		KEY_SPACE: player.jump=true
		KEY_V: player.third=not player.third

func interact():
	if work.pending:
		work.place()
		return
	if target and is_instance_valid(target.collider) and target.collider.has_meta("id"):
		ui.piece(target.collider.get_meta("id"))
		return
	if action in ["Depósito","Armário","Loja"]:
		ui.inventory(action)
	elif action=="Dormir":
		life.rest()
	elif action=="Cozinha": life.kitchen()
	elif action=="Eletrônica": ui.lab.open()
	elif action=="Modelos": ui.plans()
	elif action=="Ferramentas":
		ui.category="Ferramentas"
		ui.inventory()
	elif action in ["Banho","Lavar"]:
		state.hp=minf(100,state.hp+(8 if action=="Banho" else 2))
		state.clock+=10 if action=="Banho" else 1
		ui.toast("Banho tomado" if action=="Banho" else "Mãos lavadas")
	elif action in work.market.JOBS: ui.request(action)
	elif work.catalog.items.has(action): equip(action)
	elif action:
		ui.category={"Eletrônica":"Elétrica","Madeira":"Madeira","Metal":"Metal","Soldagem":"Proteção"}.get(action,"Madeira")
		ui.toast("Oficina  /  "+action)
		ui.inventory()
	else: ui.toast("Aproxime-se e mire no objeto")

func pause_menu():
	ui.panel("Open Workshop Simulator")
	ui.button(ui.rows,"Guia rápido",ui.help)
	ui.button(ui.rows,"Bancada elétrica    /    6 V",ui.lab.open,true)
	ui.button(ui.rows,"Salvar partida",func():
		ui.close()
		ui.toast("Partida salva" if save() else "Falha ao salvar"))
	ui.button(ui.rows,"Carregar último salvamento",restore)
	ui.button(ui.rows,"Modelos e exemplos",ui.plans)
	ui.button(ui.rows,"Peças trabalhadas",ui.saved_pieces)
	ui.button(ui.rows,"Ajustes, pintura e manutenção",ui.settings)
	ui.button(ui.rows,"Transferir partida",ui.transfer_save)
	ui.button(ui.rows,"Licenças e créditos",ui.licenses)
	ui.button(ui.rows,"Salvar e sair",exit_game)

func exit_game():
	if exiting: return
	if not save():
		ui.close()
		ui.toast("Falha ao salvar • confira o espaço disponível")
		return
	exiting=true
	ui.set_process_input(false)
	if arrival: arrival.set_process(false)
	for voice in sound.get_children(): voice.stop()
	# O servidor de áudio libera as reproduções no próximo ciclo de mixagem.
	await get_tree().create_timer(0.45).timeout
	get_tree().quit()

func equip(id):
	if state.bag.get(id,0)<1:
		ui.toast("Ferramenta no depósito ou na loja")
		return
	state.tool=id if state.tool!=id else ""
	draw_tool()
	ui.close()
	ui.toast("Em mãos • "+state.tool if state.tool else "Ferramenta guardada")

func use_tool():
	if target and is_instance_valid(target.collider) and target.collider.has_meta("id"): use_on(target.collider.get_meta("id"))
	else: ui.toast("Mire na peça a trabalhar")

func use_on(id):
	if not state.parts.has(id): return
	if state.tool in ["Alicate","Ferro de solda"] and work.catalog.items[state.parts[id].item].kind=="Elétrica":
		ui.piece(id)
		return
	ui.toast(ops.apply(work,id,state.tool))
	if ops.changed or state.tool in ["Trena","Multímetro"]:
		sound.tool(state.tool)
		if state.parts[id].item=="Rádio" and ops.changed: sound.play("teste")
		if state.tool in ["Esmeril","Soldador","Cortadora","Arco de serra"]:
			sparks(state.parts[id].pos)
	if held:
		if swing and swing.is_valid(): swing.kill()
		held.position.z=-0.47
		held.rotation.z=0
		var tween=held.create_tween()
		swing=tween
		if state.tool in ["Martelo","Martelo de chapa","Chave"]:
			tween.tween_property(held,"rotation:z",0.75,0.11)
			tween.tween_property(held,"rotation:z",0.0,0.13)
		elif state.tool in ["Serrote","Arco de serra"]: tween.set_loops(2)
		tween.tween_property(held,"position:z",-0.74 if state.tool=="Serrote" else -0.6,0.12)
		tween.tween_property(held,"position:z",-0.47,0.22)

func _unhandled_input(event):
	if arrival or exiting or ui.lab.lens: return
	if event.device!=InputEvent.DEVICE_ID_EMULATION and event is InputEventMouseButton and event.pressed and not ui.modal:
		if event.button_index==MOUSE_BUTTON_LEFT:
			if work.pending:
				work.cursor=event.position
				work.place()
			else:
				target=player.aim(event.position)
				action=target.collider.get_meta("act","") if target else ""
				interact()

func pose_hand():
	# A mão fica perto da câmera e acompanha o zoom de dois dedos.
	var zoom=tan(deg_to_rad(35.0))/tan(deg_to_rad(player.camera.fov*0.5))
	var size=get_viewport().get_visible_rect().size
	var ratio=clampf(size.aspect()/(16.0/9.0),0.72,1.2)
	hand.scale=Vector3.ONE*0.29
	hand.position=Vector3(0.301*ratio,-0.148,0.47*(1.0-zoom))*0.29

func draw_tool():
	for title in world.slots:
		world.slots[title].visible=state.tool!=title
	if held: work.clear_node(held)
	held=null
	if state.tool:
		pose_hand()
		held=tool_model.make(hand,state.tool)
		held.position=Vector3(0,0,-0.47)
		held.scale=Vector3.ONE*(1.0 if state.tool in tool_model.ASSETS else 0.74)
		held.rotation.y=0.39

func sparks(point):
	var fx=CPUParticles3D.new()
	fx.amount=20
	fx.one_shot=true
	fx.lifetime=0.4
	fx.explosiveness=0.94
	fx.position=point+Vector3.UP*0.06
	fx.direction=Vector3.UP
	fx.spread=65
	fx.initial_velocity_min=0.6
	fx.initial_velocity_max=2.3
	fx.mesh=BoxMesh.new()
	fx.mesh.size=Vector3(0.012,0.043,0.012)
	fx.mesh.material=preload("res://world/geometry.gd").paint("ffaf39")
	add_child(fx)
	fx.finished.connect(fx.queue_free)
	fx.emitting=true
