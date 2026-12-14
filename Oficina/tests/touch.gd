extends SceneTree
func _initialize(): run.call_deferred()
func touch(pos):
	for pressed in [true,false]:
		var tap=InputEventScreenTouch.new()
		tap.position=pos
		tap.pressed=pressed
		Input.parse_input_event(tap)
		for i in 2: await process_frame
func run():
	root.size=Vector2i(1280,720)
	var game=load("res://Main.tscn").instantiate()
	game.archive.base="user://touch"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 6: await process_frame
	await touch(Vector2(1139,642))
	assert(not game.arrival)
	await touch(Vector2(538,53))
	assert(game.ui.modal)
	var first=game.ui.rows.get_child(0).get_child(1)
	await touch(first.get_global_rect().get_center())
	assert(game.work.pending and not game.ui.modal)
	await touch(game.ui.controls[0].get_global_rect().get_center())
	assert(game.state.parts.size()==1 and not game.work.pending)
	for i in 3: await physics_frame
	await touch(Vector2(1100,646))
	assert(game.ui.modal)
	print("PASS touchscreen intro, inventory, select, place and inspect")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
