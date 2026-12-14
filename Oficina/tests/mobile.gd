extends SceneTree
var game
func _initialize():
	run.call_deferred()
func tap(i,pos,pressed=true):
	var event=InputEventScreenTouch.new()
	event.index=i
	event.position=pos
	event.pressed=pressed
	root.push_input(event,true)
func drag(i,pos,delta):
	var event=InputEventScreenDrag.new()
	event.index=i
	event.position=pos
	event.relative=delta
	root.push_input(event,true)
func run():
	root.size=Vector2i(1280,720)
	game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://mobile"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 5: await physics_frame
	var p=game.player
	var hud=game.ui
	var point=hud.joystick.position+Vector2(hud.radius,8)
	tap(0,point)
	tap(1,Vector2(900,300))
	drag(1,Vector2(980,290),Vector2(80,-10))
	var z=p.position.z
	for i in 8: await physics_frame
	assert(p.position.z<z and p.rotation.y<0)
	tap(2,Vector2(770,300))
	drag(2,Vector2(680,300),Vector2(-90,0))
	assert(p.camera.fov<70)
	tap(2,Vector2.ZERO,false)
	tap(1,Vector2.ZERO,false)
	tap(0,point,false)
	assert(p.move==Vector2.ZERO)
	tap(0,Vector2(540,45))
	assert(hud.modal)
	tap(0,Vector2(540,45),false)
	hud.close()
	print("PASS multi-touch, zoom, bag button")
	p.rotation.y=0
	p.position=Vector3(1,0.05,2.1)
	p.pivot.rotation.x=-0.31
	for i in 3: await physics_frame
	game.work.begin("Tábua")
	for button in hud.regular: assert(not button.visible)
	for button in hud.controls: assert(button.visible)
	tap(0,Vector2(640,360))
	drag(0,Vector2(675,360),Vector2(35,0))
	tap(0,Vector2(675,360),false)
	assert(game.work.cursor.x==675)
	tap(0,hud.controls[0].get_global_rect().get_center())
	tap(0,Vector2.ZERO,false)
	assert(game.state.parts.size()==1)
	print("PASS drag and confirm")
	p.position=Vector3(2,0.01,2)
	p.move=Vector2.DOWN
	for i in 225: await physics_frame
	print("street ",p.position)
	assert(p.position.z>14)
	p.move=Vector2.UP
	for i in 225: await physics_frame
	print("return ",p.position)
	assert(p.position.z<5)
	p.move=Vector2.ZERO
	p.position=Vector3(-2,0.1,0)
	p.move=Vector2.LEFT
	for i in 60: await physics_frame
	assert(p.position.x< -4)
	p.move=Vector2.ZERO
	print("PASS walking inside and out")
	game.state.food=15.0
	game.life.kitchen()
	game.life.cook(["Ovos",4,46])
	assert(game.state.food==61.0)
	game.state.clock=1440.0
	game.life.tick(1)
	assert(game.world.street.weather=="Chuva")
	game.life.rest()
	assert(int(game.state.clock)%1440==420)
	game.ui.settings()
	game.ui.close()
	game.ui.request("Nina")
	game.ui.close()
	print("PASS food, rain, sleep")
	assert(game.save())
	game.state.cash+=17
	assert(game.save())
	var f=FileAccess.open(game.archive.base+".sav",FileAccess.WRITE)
	f.store_string("bad")
	f.close()
	game.restore()
	assert(game.state.cash==2796)
	assert(game.save())
	print("PASS backup after corruption")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
