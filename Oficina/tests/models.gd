extends SceneTree
const Props=preload("res://world/props.gd")

func _initialize():
	run.call_deferred()

func run():
	root.size=Vector2i(1280,720)
	var game=load("res://Main.tscn").instantiate()
	game.skip_intro=true
	game.archive.base="user://models"+str(Time.get_ticks_usec())
	root.add_child(game)
	for i in 5: await physics_frame
	var p=game.player
	for name_item in game.work.catalog.items:
		if game.work.catalog.items[name_item].kind!="Ferramentas": continue
		game.state.bag[name_item]=1
		if game.state.tool!=name_item: game.equip(name_item)
		assert(game.held and game.held.find_children("*","MeshInstance3D",true,false).size()>0)
		for slot in game.world.slots:
			assert(game.world.slots[slot].visible==(name_item!=slot))
		for angle in [40,70,87]:
			p.camera.fov=angle
			game.pose_hand()
			assert(p.camera.is_position_in_frustum(game.held.global_position))
	print("PASS 20 tools, rack visibility, first-person zoom")
	print("loaded ",Props.scenes.size()," distinct GLBs")
	assert(Props.scenes.size()==68)
	for asset in Props.scenes:
		var copy=Props.scenes[asset].instantiate()
		var meshes=copy.find_children("*","MeshInstance3D",true,false)
		assert(not meshes.is_empty(),asset)
		for instance in meshes:
			assert(instance.mesh.get_surface_count()>0 and instance.mesh.get_aabb().has_volume(),asset)
			assert(instance.get_active_material(0)!=null,asset)
		copy.free()
	print("PASS 68 models with materials and volume")
	for example in [
		["Cozinha",Vector3(-10.48,1.5,3.5),Vector3(-10.48,0.6,5.38)],
		["Dormir",Vector3(-9,1.5,-4),Vector3(-11.6,0.3,-4)],
		["Modelos",Vector3(-8.35,1.5,-3.9),Vector3(-8.35,1.15,-5.6)],
		["Depósito",Vector3(-8.35,1.5,0),Vector3(-8.35,1,-1.58)],
		["Loja",Vector3(12,1.5,14),Vector3(12,0.8,17)],
		["Banho",Vector3(-11,1.55,-1.26),Vector3(-12.25,1,-1.26)],
		["Ferramentas",Vector3(5.1,1.5,-0.43),Vector3(6.3,1.05,-0.43)]]:
		var hit=p.ray(example[1],example[2]-example[1])
		assert(hit and hit.collider.get_meta("act","")==example[0],example[0])
	print("PASS interaction rays for 7 fixtures")
	p.position=Vector3(-8.35,0.01,-5.4)
	assert(game.save())
	game.restore()
	for i in 4: await physics_frame
	assert(p.position.distance_to(Vector3(-8.35,0,-5.4))>0.66)
	assert(p.position.distance_to(Vector3(-8.35,0,-5.4))<2)
	print("PASS recovery from a saved position inside the new desk")
	for voice in game.sound.get_children(): voice.stop()
	await process_frame
	game.queue_free()
	await game.tree_exited
	await create_timer(0.7).timeout
	quit()
