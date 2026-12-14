extends SceneTree
var game
var w
var s
func _initialize():
	run.call_deferred()
func run():
	game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://play"+str(Time.get_ticks_usec())
	root.add_child(game)
	w=game.work
	s=game.state
	for i in 6: await physics_frame
	game.ui.inventory("Loja")
	game.ui.purchase("Tábua")
	assert(s.bag["Tábua"]==5 and s.cash==2788)
	game.ui.inventory("Depósito")
	game.ui.move_item("Tábua",true)
	assert(s.bag["Tábua"]==4 and s.storage["Tábua"]==9)
	assert(w.begin("Tábua"))
	assert(w.place())
	await physics_frame
	assert(s.parts.size()==1 and s.bag["Tábua"]==3)
	game.player.pivot.rotation.x=-0.27
	assert(w.begin("Ripa"))
	w.turn(1,90)
	assert(w.place())
	await physics_frame
	assert(s.parts[2].pos.y>s.parts[1].pos.y)
	assert(game.save())
	print("PASS stock, placement, rotation")
	game.use_on(1)
	w.mark=1
	game.equip("Chave")
	game.use_on(2)
	assert(s.links.size()==1 and s.bag["Parafuso"]==19)
	assert(w.begin("Ripa",2))
	w.cancel()
	w.unlink(2)
	assert(s.bag["Parafuso"]==20)
	game.equip("Furadeira")
	game.use_on(1)
	assert(s.parts[1].holes==1)
	game.equip("Serrote")
	game.use_on(1)
	assert(s.parts.size()==3 and s.parts[1].cost+s.parts[3].cost==12)
	assert(game.save())
	game.restore()
	assert(game.state.parts.size()==3)
	print("PASS assembly, drill, cut, save")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
