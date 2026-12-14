extends SceneTree
var game
var w
var s
func _initialize():
	run.call_deferred()
func add(id,x):
	var p=w.new_part(id)
	p.pos=Vector3(x,1.1,0)
	s.parts[s.next]=p
	s.bag[id]-=1
	s.next+=1
func wire(i,j):
	w.terminal(i,0 if i==1 else 1)
	w.terminal(j,1 if j==1 else 0)
func run():
	game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://adv"+str(Time.get_ticks_usec())
	root.add_child(game)
	w=game.work
	s=game.state
	for i in 4: await physics_frame
	for name_item in ["Bateria","Interruptor","Resistor","LED","Motor","LED"]: add(name_item,s.next*0.4)
	game.equip("Alicate")
	wire(1,2)
	wire(2,3)
	wire(3,4)
	wire(4,1)
	assert(w.circuits[1].ma==0)
	w.toggle(2)
	assert(w.circuits[4].ma>18 and w.circuits[4].ma<19)
	game.equip("Ferro de solda")
	wire(2,5)
	wire(5,1)
	assert(w.circuits[5].ma==200 and w.rotors.size()==1)
	wire(3,6)
	wire(6,1)
	assert(w.circuits[6].ma>0 and s.bag["Estanho"]==16)
	w.terminal(2,1)
	w.terminal(1,1)
	assert(w.circuits[1].status.begins_with("Curto"))
	w.unlink(2)
	print("PASS LED, switch, motor, solder, parallel, short")
	add("Aço",-1)
	add("Aço",-1.88)
	w.rebuild()
	w.mark=7
	game.equip("Soldador")
	game.use_on(8)
	assert(w.group(7).size()==1 and s.hp<100)
	s.gear=["Máscara","Luvas","Avental","Óculos"]
	game.use_on(8)
	assert(w.group(7).size()==2 and s.parts[8].heat>0)
	w.unlink(8)
	game.equip("Esmeril")
	game.use_on(8)
	assert(s.parts[8].size.z<0.38 and s.wear["Esmeril"]==3)
	game.equip("Arco de serra")
	game.use_on(8)
	assert(s.parts[8].size.x<0.45)
	print("PASS metal, heat, wear, protection")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
