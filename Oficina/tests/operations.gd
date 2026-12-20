extends SceneTree

func _initialize():
	run.call_deferred()

func run():
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://operations"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 4: await physics_frame
	var w=game.work
	var s=game.state
	var ops=game.ops
	for item in ["Tábua","Aço","Vidro","Ripa","Ripa"]:
		s.parts[s.next]=w.new_part(item)
		s.parts[s.next].pos=Vector3(-2+s.next,1.15,2.9)
		s.next+=1
	w.rebuild()
	var wood=s.parts[1]
	wood.rot=Basis(Vector3.UP,PI/2)
	var start=wood.pos
	var length=wood.size.x
	var kg=wood.kg
	ops.apply(w,1,"Soldador")
	assert(not ops.changed and s.hp==100)
	ops.apply(w,3,"Estilete")
	assert(not ops.changed)
	ops.apply(w,1,"Serrote")
	var offcut=s.parts[6]
	assert(is_equal_approx(wood.size.x+offcut.size.x+0.002,length))
	assert(is_equal_approx(wood.kg+offcut.kg,kg*(length-0.002)/length))
	assert(is_equal_approx((offcut.pos-wood.pos).length(),wood.size.x+0.002))
	assert((wood.pos-wood.rot.x*wood.size.x/2).is_equal_approx(start-wood.rot.x*length/2))
	assert(wood.cost+offcut.cost==12)
	assert(s.wear["Serrote"]>1)
	print("PASS rotated saw kerf, mass, cost, wear, glass and PPE")
	var a=s.parts[4]
	var b=s.parts[5]
	b.rot=Basis(Vector3.UP,PI/2)
	b.pos=a.pos+Vector3(0,0.10,0)
	w.mark=4
	ops.apply(w,5,"Martelo")
	assert(not ops.changed and s.bag["Prego"]==20)
	b.pos=a.pos+Vector3(0,0.072,0)
	ops.apply(w,5,"Martelo")
	assert(ops.changed)
	var measure=ops.apply(w,4,"Trena")
	assert(measure.contains("1000 × 142 × 1000 mm"))
	var steel=s.parts[2]
	steel.heat=88.0
	s.gear=["Óculos","Luvas","Avental","Máscara"]
	ops.apply(w,2,"Esmeril")
	assert(steel.heat>=88.0 and steel.size.z>0.377)
	ops.apply(w,2,"Arco de serra")
	assert(steel.heat>=88.0 and s.parts[7].heat>=88.0)
	s.wear["Arco de serra"]=100
	ops.apply(w,2,"Arco de serra")
	assert(not ops.changed and s.next==8)
	await physics_frame
	var volume=steel.size.x*steel.size.y*steel.size.z
	var thickness=steel.size.y
	ops.apply(w,2,"Martelo de chapa")
	assert(ops.changed and steel.size.y<thickness)
	assert(is_equal_approx(volume,steel.size.x*steel.size.y*steel.size.z))
	assert(game.save())
	print("PASS assembly envelope, residual heat and worn tools")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
