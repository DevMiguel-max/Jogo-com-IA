extends SceneTree
var game
func _initialize():
	run.call_deferred()
func capture(path):
	for i in 3: await process_frame
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("/tmp/"+path+".png")
	print(path," draw calls ",RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME))
func run():
	game=load("res://Main.tscn").instantiate()
	game.archive.base="user://render"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 5:
		game.arrival.clock=3.8*i+0.01
		await capture("shot"+str(i))
	game.arrival.finish()
	await capture("workshop")
	game.ui.inventory()
	await capture("menu")
	game.ui.close()
	game.work.begin("Tábua")
	await capture("build")
	game.work.cancel()
	game.work.copy_plan(game.work.examples["Luminária de bancada"])
	assert(game.work.place())
	game.work.toggle(2)
	game.ui.message_time=0
	game.player.camera.fov=49
	await capture("circuit")
	game.ui.evaluate(1)
	await capture("sale")
	game.ui.close()
	game.player.camera.fov=70
	root.size=Vector2i(1440,648)
	game.ui.help()
	await capture("help")
	game.ui.close()
	await capture("wide")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
