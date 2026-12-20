extends SceneTree
var failures=[]
func check(ok,what):
	print(("PASS " if ok else "FAIL ")+what)
	if not ok: failures.append(what)

func _initialize():
	run.call_deferred()

func run():
	root.size=Vector2i(1280,720)
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://regression"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 5: await physics_frame
	var s=game.state
	var w=game.work
	var hud=game.ui
	var names=[]
	for slot in game.world.benches:
		for body in game.world.get_children():
			if body is StaticBody3D and abs(body.position.x-slot.position.x)<1.5 and abs(body.position.z-slot.position.z)<0.7 and body.get_meta("act","") in ["Alicate","Esmeril"]:
				names.append([slot.get_meta("act"),body.get_meta("act")])
	check(["Metal","Esmeril"] in names and ["Eletrônica","Alicate"] in names,"ferramentas nas respectivas bancadas")
	hud.inventory("Loja")
	hud.purchase("Tábua")
	check(hud.modal.get_child(0).get_child(0).get_child(0).get_child(0).text.contains(str(s.cash)),"saldo atualizado no título da loja")
	hud.close()
	hud.pad_id=2
	game.player.move=Vector2.ONE
	game.notification(Node.NOTIFICATION_APPLICATION_PAUSED)
	check(game.player.move==Vector2.ZERO and hud.pad_id==-1,"pausa solta joystick")
	game.player.move=Vector2.ZERO
	w.begin("Tábua")
	w.offset=Vector3(0,0.2,0)
	w.place()
	var piece=s.parts[1]
	piece.heat=45.01
	w.rebuild()
	w.begin("Viga")
	await physics_frame
	await physics_frame
	w.cancel()
	check(w.nodes[1].get_child(3).material_override.albedo_color!=Color("eb632c"),"resfriamento durante prévia")
	w.mark=1
	piece.holes=1
	w.reclaim(1)
	check(w.mark==0,"limpa referência ao guardar retalho")
	w.copy_plan(w.examples["Mesa de trabalho"])
	check(w.place(),"montar mesa")
	await physics_frame
	var tabletop=w.selected+4
	w.begin("Painel",tabletop)
	w.update_preview()
	check(w.can_place and w.pending.p.pos.y>1.9,"mover mesa pelo tampo preserva pés acima da superfície")
	w.cancel()
	w.recover_all(tabletop)
	var invalid=s.duplicate(true)
	invalid.radius=-1.0
	check(not game.validator.valid(invalid),"recusa joystick inválido")
	invalid=s.duplicate(true)
	invalid.plans["cópia"]=w.examples["Motor com chave"].duplicate(true)
	invalid.plans["cópia"].needs={}
	check(not game.validator.valid(invalid),"recusa modelo sem materiais")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit(0 if failures.is_empty() else 1)
