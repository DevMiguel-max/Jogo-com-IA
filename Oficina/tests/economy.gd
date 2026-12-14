extends SceneTree
func _initialize():
	run.call_deferred()
func run():
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://sales"+str(Time.get_ticks_usec())
	root.add_child(game)
	var w=game.work
	var s=game.state
	for i in 4: await physics_frame
	var a=w.new_part("Tábua")
	var b=w.new_part("Ripa")
	a.pos=Vector3(-1.5,1,-2)
	b.pos=Vector3(-1.5,1.075,-2)
	s.parts={1:a,2:b}
	s.next=3
	w.rebuild()
	assert(w.market.quote(1).is_empty())
	w.mark=1
	game.equip("Chave")
	game.use_on(2)
	game.equip("Pincel")
	game.use_on(1)
	s.jobs.append("Lia")
	var q=w.market.quote(1)
	assert(q.cost==22 and q.extra==420 and q.total>=55)
	game.ui.evaluate(1)
	game.ui.close()
	w.save_plan(1)
	w.copy_plan(w.blueprint(1))
	assert(w.place())
	assert(s.parts.size()==4 and s.bag["Parafuso"]==18 and s.bag["Tinta"]==18)
	assert(w.market.quote(3).cost==22)
	assert(w.market.sell(1,q))
	assert(not w.market.sell(1,q))
	assert(s.cash==2800+q.total and s.jobs.is_empty())
	w.unlink(3)
	game.equip("Serrote")
	game.use_on(3)
	var total=0.0
	for id in [3,5]:
		var quote=w.market.quote(id)
		total+=quote.cost
		assert(quote.total>=quote.cost*2.5)
	assert(total==15)
	for i in 1000:
		s.parts[3].cost=i*1.137+0.012
		q=w.market.quote(3)
		assert(q.total>=q.cost*2.5 and q.profit>0)
	print("PASS quote, sale, job, duplicate, split, 1000 price floors")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
