extends SceneTree
var game
func _initialize(): run.call_deferred()
func snap(title):
	for i in 4: await process_frame
	await RenderingServer.frame_post_draw
	root.get_texture().get_image().save_png("/tmp/"+title+".png")
	print(title," draws ",RenderingServer.get_rendering_info(RenderingServer.RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME))
func run():
	root.size=Vector2i(1280,720)
	game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://renderlab"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 4: await physics_frame
	var ui=game.ui
	var w=game.work
	ui.lab.open()
	await snap("labmenu")
	ui.lab.guide()
	await snap("labguide")
	ui.lab.inventory()
	await snap("labparts")
	ui.close()
	game.equip("Trena")
	game.player.camera.fov=46
	for title in ui.lab.LESSONS:
		w.copy_plan(w.examples[title])
		assert(w.place())
		var id=w.selected
		if title in ["Luminária de bancada","Reserva de carga","Motor com chave","Campainha de bancada"]: w.toggle(id+1)
		if title=="Sensor de luz": w.adjust(id+1,1.0)
		if title=="Luz regulável":
			ui.piece(id+1)
			await snap("labpiece")
			ui.close()
		if title=="Reserva de carga":
			for i in 40: w.advance(0.05)
		ui.message_time=0
		await snap(title)
		if title in ["Sensor de luz","Luz regulável","Reserva de carga","Teste do fusível"]:
			ui.lab.zoom()
			await snap("zoom"+title)
			ui.lab.leave_view()
		if title=="Reserva de carga":
			var cam=Camera3D.new()
			game.add_child(cam)
			cam.position=Vector3(1.59,1.88,0.75)
			cam.fov=45
			cam.look_at(Vector3(1.59,1.08,-0.16))
			cam.current=true
			ui.root.hide()
			await snap("labreserve")
			cam.queue_free()
			ui.root.show()
			game.player.camera.current=true
		w.recover_all(id)
		await physics_frame
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.6).timeout
	quit()
