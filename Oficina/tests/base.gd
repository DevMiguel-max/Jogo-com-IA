extends SceneTree
func _initialize():
	run.call_deferred()
func run():
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://base"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 5: await physics_frame
	assert(game.action=="Montagem")
	game.interact()
	game.ui.close()
	assert(game.ui.notice.text.contains("Montagem"))
	var p=game.player.position
	game.player.move=Vector2(0,-1)
	for i in 12: await physics_frame
	assert(game.player.position.z<p.z)
	assert(game.save())
	game.player.position.x=15
	game.restore()
	assert(game.player.position.x==1)
	print("PASS base")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
