extends SceneTree
func _initialize():
	run.call_deferred()
func run():
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://repairs"+str(Time.get_ticks_usec())
	root.add_child(game)
	var s=game.state
	var w=game.work
	s.gear=["Máscara","Luvas","Avental"]
	for i in 4: await physics_frame
	for item in ["Caixa","Banco","Rádio"]:
		assert(w.begin(item))
		assert(w.place())
		var id=w.selected
		assert(w.market.quote(id).is_empty())
		var task=w.catalog.REPAIRS.TASKS[item]
		game.equip(task[1])
		game.use_on(id)
		assert(s.parts[id].repaired)
		var q=w.market.quote(id)
		assert(q.function==145 and q.cost==24+w.catalog.items[task[2]].price)
		assert(w.market.sell(id,q))
		await physics_frame
	print("PASS repair work and valuation")
	var a=w.new_part("Dobradiça")
	var b=w.new_part("Ripa")
	a.pos=Vector3(0,1.5,0)
	b.pos=Vector3(0.592,1.5,0)
	s.parts={4:a,5:b}
	s.next=6
	w.rebuild()
	w.mark=4
	game.equip("Chave")
	game.use_on(5)
	assert(w.group(4).size()==2)
	assert(w.adjust_joint(4).begins_with("Articulação"))
	assert(b.pos.z< -0.58)
	print("PASS hinged rotation")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
