extends SceneTree
var game
var w
var lab
var sim=preload("res://electronics/circuit.gd").new()
func _initialize(): run.call_deferred()

func touch(button):
	for pressed in [true,false]:
		var event=InputEventScreenTouch.new()
		event.position=button.get_global_rect().get_center()
		event.pressed=pressed
		Input.parse_input_event(event)
		for i in 3: await process_frame

func place(name_item):
	w.copy_plan(w.examples[name_item])
	assert(w.place(),name_item)
	assert(lab.selected and lab.display.visible)
	return w.selected

func reset_parts():
	w.recover_all(w.s.parts.keys()[0])
	assert(w.s.parts.is_empty() and not lab.selected)
	await physics_frame

func setup(items,links):
	var data={"parts":{},"links":[]}
	for item in items: data.parts[data.parts.size()+1]=w.new_part(item)
	for row in links:
		data.links.append({"type":"Fio","a":row[0],"pa":row[1],"b":row[2],"pb":row[3]})
	return data

func run():
	root.size=Vector2i(1280,720)
	game=load("res://Main.tscn").instantiate()
	game.archive.base="user://lab"+str(Time.get_ticks_usec())
	game.skip_intro=true
	root.add_child(game)
	for i in 6: await physics_frame
	w=game.work
	lab=game.ui.lab
	var kit=game.state.duplicate(true)
	for id in w.catalog.Components.EXTRAS: kit.bag.erase(id)
	assert(game.archive.write(kit))
	game.restore()
	for id in w.catalog.Components.EXTRAS:
		assert(w.s.bag[id]==4)
		assert(w.buy(id,1) and w.s.bag[id]==5)
		w.s.bag[id]=4
	print("PASS upgrade kit, 10 purchases and legacy save")
	var rc=setup(["Bateria","Resistor 1 kΩ","Capacitor"],[[1,0,2,0],[2,1,3,0],[3,1,1,1]])
	sim.evaluate(rc)
	for i in 20: sim.advance(rc)
	assert(absf(rc.parts[3].voltage-3.79)<0.06)
	print("RC t=1 s  ",rc.parts[3].voltage)
	for i in 80: sim.advance(rc)
	assert(absf(rc.parts[3].voltage-5.96)<0.01)
	rc.links=[{"a":2,"pa":0,"b":3,"pb":1,"type":"Fio"},{"a":2,"pa":1,"b":3,"pb":0,"type":"Fio"}]
	sim.evaluate(rc)
	for i in 20: sim.advance(rc)
	assert(rc.parts[3].voltage>2.15 and rc.parts[3].voltage<2.3)
	var reverse=setup(["Bateria","Capacitor"],[[1,0,2,1],[1,1,2,0]])
	assert(sim.evaluate(reverse)[1].status=="Capacitor invertido")
	var parallel=setup(["Bateria","Buzzer","Lâmpada"],[[1,0,2,0],[2,1,1,1],[1,0,3,0],[3,1,1,1]])
	assert(sim.evaluate(parallel)[1].ma==130)
	assert(sim.results[2].active and sim.results[3].active)
	print("PASS RC charge and discharge, reversed capacitor, parallel lamp and buzzer")
	await physics_frame
	lab.open()
	for i in 5: await process_frame
	await touch(game.ui.rows.get_child(2).get_child(0))
	assert(w.pending)
	await touch(game.ui.controls[0])
	assert(lab.selected==3 and lab.actuator==2)
	await touch(lab.zoom_button)
	assert(lab.lens and lab.lens.current and not game.ui.joystick.visible)
	for i in 3: await physics_frame
	lab.tap_view(lab.lens.unproject_position(w.s.parts[1].pos))
	assert(lab.selected==1 and lab.actuator==2)
	await touch(lab.action)
	assert(w.circuits[3].ma==30 and game.sound.alarm.playing and w.s.parts[2].on)
	await create_timer(1.12).timeout
	assert(not w.s.parts[2].on and not game.sound.alarm.playing)
	await touch(lab.zoom_button)
	assert(not lab.lens and game.player.camera.current and game.ui.joystick.visible)
	print("PASS live workbench camera, ray selection, return to first person")
	print("PASS touch lab, bell, timed button, audio starts and stops")
	await reset_parts()
	var id=place("Luz regulável")
	w.adjust(id+1,0.0)
	assert(w.circuits[id+3].ma==6.0)
	w.adjust(id+1,1.0)
	assert(w.circuits[id+3].ma==1.9)
	var q=w.market.quote(id)
	assert(q.total>=q.cost*2.5)
	await reset_parts()
	id=place("Sensor de luz")
	w.adjust(id+1,0.0)
	assert(w.circuits[id+2].ma==0)
	w.adjust(id+1,1.0)
	assert(w.circuits[id+2].ma==7.6)
	game.ui.piece(id+1)
	assert(game.ui.modal)
	lab.set_level(id+1,0.75)
	assert(w.s.parts[id+1].setting==0.75 and not game.ui.modal)
	print("PASS blue and green LEDs, rheostat and LDR controls, sale floor")
	await reset_parts()
	id=place("Reserva de carga")
	w.toggle(id+1)
	for i in 30: w.advance(0.05)
	assert(w.s.parts[id+3].voltage>5.1 and w.circuits[id+5].active)
	var saved_v=w.s.parts[id+3].voltage
	assert(game.save())
	w.toggle(id+1)
	for i in 20: w.advance(0.05)
	assert(w.s.parts[id+3].voltage<3.6 and w.circuits[id+5].active)
	game.restore()
	assert(is_equal_approx(saved_v,w.s.parts[id+3].voltage))
	assert(w.blueprint(id).parts[id+3].voltage==0.0)
	var corrupt=w.s.duplicate(true)
	corrupt.parts[id+3].voltage=NAN
	assert(not game.validator.valid(corrupt))
	print("PASS live discharge, saved voltage, no copied charge, invalid voltage rejected")
	await reset_parts()
	id=place("Teste do fusível")
	assert(w.circuits[id+2].ma==100)
	w.toggle(id+3)
	assert(w.circuits[id+1].status=="Fusível desarmado" and w.circuits[id+2].ma==0)
	w.toggle(id+3)
	assert(w.circuits[id+2].ma==100)
	var count=0
	for item in w.catalog.items:
		if w.catalog.items[item].kind!="Elétrica": continue
		var host=Node3D.new()
		var part=w.new_part(item)
		w.Models.build(host,part,{})
		assert(host.has_node("Eletronica/Corpo") and host.get_node("Eletronica/Corpo").mesh.get_surface_count()==1)
		host.free()
		count+=1
	assert(count==19)
	print("PASS 19 distinct component modules and fuse reset")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.6).timeout
	quit()
