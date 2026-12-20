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
	game.ui.message_time=0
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
	var cam=Camera3D.new()
	game.add_child(cam)
	cam.current=true
	game.ui.root.hide()
	var pipe=game.work.new_part("Tubo")
	pipe.pos=Vector3(0.1,1.003,0.43)
	game.state.parts[game.state.next]=pipe
	game.state.next+=1
	game.work.rebuild()
	var views=[
		["pipe",Vector3(0.89,1.064,0.52),Vector3(0.62,1.01,0.41)],
		["closeup",Vector3(1.79,1.58,1.14),Vector3(1.5,1.07,0)],
		["kitchen",Vector3(-4.51,1.91,2.46),Vector3(-9,1.35,4.55)],
		["bedroom",Vector3(-5.4,1.86,-3.05),Vector3(-10,1.18,-4.25)],
		["bath",Vector3(-9.64,1.65,0),Vector3(-12.5,1.3,0)],
		["street",Vector3(-3,2,7.67),Vector3(1,2,20)],
		["metal",Vector3(2.5,1.84,-2.68),Vector3(4.72,1.45,-5.2)],
		["home",Vector3(9,3.83,15.6),Vector3(-2,1.04,4)],
		["electronics",Vector3(3,1.75,2),Vector3(-0.2,1.62,5.1)],
		["welding",Vector3(4.5,1.8,2.4),Vector3(4.86,1.57,5.2)]]
	for view in views:
		cam.position=view[1]
		cam.look_at(view[2])
		await capture(view[0])
	for lighting in [[2430,"rain"],[1310,"night"]]:
		game.state.clock=lighting[0]
		game.world.street.tick(lighting[0],Vector3(0,0,10),game.world)
		cam.position=Vector3(6,2.7,12.8)
		cam.look_at(Vector3(0,1,4))
		await capture(lighting[1])
	game.state.clock=510
	game.world.street.tick(510,game.player.position,game.world)
	game.state.parts.erase(game.state.next-1)
	game.work.rebuild()
	cam.queue_free()
	game.ui.root.show()
	game.player.camera.current=true
	for tool in ["Furadeira","Chave","Alicate","Serrote","Martelo","Multímetro","Pincel"]:
		game.equip(tool)
		game.ui.message_time=0
		await capture(tool)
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
