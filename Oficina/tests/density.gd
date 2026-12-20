extends SceneTree

func _initialize():
	run.call_deferred()

func run():
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://density"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 5: await physics_frame
	var w=game.work
	var items=w.catalog.items
	assert(is_equal_approx(items["Tábua"].kg,17.9712))
	assert(is_equal_approx(items["MDF"].kg,23.76))
	assert(is_equal_approx(items["Aço"].kg,65.626))
	assert(is_equal_approx(items["Barra"].kg,32.499))
	assert(is_equal_approx(items["Tubo"].kg,4.8496844))
	assert(is_equal_approx(items["Eixo"].kg,17.9782352))
	assert(is_equal_approx(items["Vidro"].kg,26.1))
	assert(items["Espuma"].kg<items["Borracha"].kg)
	for id in items:
		assert(is_finite(items[id].kg) and items[id].kg>0)
	for menu in ["Loja","Mochila","Depósito"]:
		game.ui.category="Metal"
		game.ui.inventory(menu)
		var visible_tube=false
		for row in game.ui.rows.get_children():
			var label=row.get_child(0)
			if label.text.begins_with("Tubo "):
				assert(label.text.contains("4.85 kg") and label.text.contains("3 mm"))
				visible_tube=true
		assert(visible_tube)
		game.ui.close()
	print("PASS density, shaft and hollow tube, dimensions and mass in inventory")
	assert(w.begin("Tubo") and w.place())
	game.equip("Arco de serra")
	game.use_on(1)
	assert(game.state.parts.size()==2)
	assert(game.save())
	game.restore()
	var halves=game.state.parts
	assert(is_equal_approx(halves[1].kg+halves[2].kg+items["Tubo"].kg*0.001/1.15,items["Tubo"].kg))
	assert(is_equal_approx(halves[1].kg,halves[2].kg))
	assert(halves[1].cost+halves[2].cost==13)
	print("PASS tube mass including 1 mm kerf and full cost after reload")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
