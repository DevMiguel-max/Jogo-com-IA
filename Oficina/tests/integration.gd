extends SceneTree
func _initialize():
	run.call_deferred()
func run():
	var game=load("res://Main.tscn").instantiate()
	game.archive.base="user://full"+str(Time.get_ticks_usec())
	root.add_child(game)
	assert(game.arrival)
	for i in 5:
		game.arrival.clock=3.8*i+0.01
		game.arrival.update_shot()
		assert(game.arrival.shot==i)
	game.arrival.finish()
	var w=game.work
	for i in 4: await physics_frame
	game.ui.plans()
	w.copy_plan(w.examples["Luminária de bancada"])
	assert(w.place())
	var s=game.state
	assert(s.parts.size()==4)
	w.toggle(2)
	assert(w.circuits[4].ma>0)
	s.jobs.append("Nina")
	# Uma chave desviada por um fio já não controla a lâmpada.
	s.links.append({"a":1,"pa":0,"b":3,"pb":0,"type":"Fio","used":{"Fio":1},"cost":1})
	w.rebuild()
	assert(w.circuits[4].ma>0 and w.market.quote(1).extra==0)
	s.links.pop_back()
	w.rebuild()
	assert(w.market.quote(1).extra==1250)
	print("PASS job requires a functional light switch")
	w.save_plan(1)
	assert(game.save())
	var export_code=game.archive.encode(s)
	var data=game.archive.decode(export_code)
	assert(data.parts.size()==4 and data.jobs==["Nina"])
	data.parts.erase(2)
	assert(not game.archive.write(data))
	game.restore()
	s=game.state
	assert(w.circuits[4].ma>0)
	var q=w.market.quote(1)
	assert(q.extra==1250 and q.cost==38)
	assert(w.market.sell(1,q))
	print("PASS intro, lamp, switch, transfer, broken link rejected, reload and sale")
	for i in 3: await physics_frame
	assert(w.begin("Tábua"))
	w.offset.y=0.45
	assert(w.place())
	await physics_frame
	w.settle(5)
	assert(s.parts[5].pos.y<1.05)
	game.equip("Serrote")
	game.use_on(5)
	w.reclaim(5)
	assert(s.offcuts.size()==1)
	game.ui.saved_pieces()
	assert(w.begin("Tábua",0,0))
	w.offset.x=-0.8
	assert(w.place())
	assert(s.offcuts.is_empty() and s.parts[7].cost==6)
	assert(game.save())
	print("PASS gravity, stored offcut, cost retained")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
