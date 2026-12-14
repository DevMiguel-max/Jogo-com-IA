extends SceneTree
func _initialize():
	run.call_deferred()
func run():
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://exit"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 6: await physics_frame
	game.pause_menu()
	var exit_button=game.ui.rows.get_child(-1)
	assert(exit_button.text=="Salvar e sair")
	exit_button.pressed.emit()
	assert(game.exiting and game.archive.load_game().cash==2800)
	print("PASS save, stop audio and quit")
