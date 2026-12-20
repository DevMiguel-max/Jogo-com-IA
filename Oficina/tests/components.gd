extends SceneTree
func _initialize():
	run.call_deferred()
func run():
	root.size=Vector2i(1440,900)
	var g=load("res://world/geometry.gd")
	var m=load("res://electronics/models.gd")
	var stage=Node3D.new()
	root.add_child(stage)
	for i in 20:
		var id=["Resistor","Resistor 470 Ω","Resistor 1 kΩ","Diodo","Fusível","LED","LED azul","LED verde","Interruptor","Botão","Motor","Bateria","LDR","Reostato","Capacitor","Buzzer","Lâmpada","Conector","Placa","Lâmpada"][i]
		var p={"item":id,"size":Vector3(.32,.06,.22),"voltage":4.6,"setting":0.72,"on":true}
		var base=Node3D.new()
		stage.add_child(base)
		base.position=Vector3((i%5-2)*.37,0,(int(i/5)-1.5)*.3)
		g.mesh(base,Vector3.ZERO,p.size,"28584b")
		var on=i<19
		var rotor=m.build(base,p,{"ma":18.1,"v":6.0,"active":on})
		assert(is_instance_valid(rotor)==(id=="Motor"))
		var aabb=m.bodies[id+("-on" if i in [8,9] else "")].get_aabb()
		assert(aabb.size.y>26.0)
		var shell=base.get_node("Eletronica/Corpo")
		var old=shell.mesh
		p.on=false
		m.update(base,p,{"ma":0.0,"active":false})
		if i in [8,9]: assert(shell.mesh!=old)
		if i in [5,6,7,16]: assert(base.get_node("Eletronica/Vidro").material_override.emission_energy_multiplier==0.0)
		p.on=true
		m.update(base,p,{"ma":18.1,"v":6.0,"active":on})
		assert(shell.mesh==old)
	print("PASS 19 models, switch/button morph, LED and bulb refresh")
	var cam=Camera3D.new()
	cam.projection=Camera3D.PROJECTION_ORTHOGONAL
	cam.size=1.21
	stage.add_child(cam)
	cam.position=Vector3(0,3,1.2)
	cam.look_at(Vector3.ZERO)
	var sun=DirectionalLight3D.new()
	stage.add_child(sun)
	sun.rotation_degrees=Vector3(-60,-32,0)
	var w=WorldEnvironment.new()
	w.environment=Environment.new()
	w.environment.background_color=Color("685443")
	w.environment.ambient_light_source=Environment.AMBIENT_SOURCE_COLOR
	w.environment.ambient_light_color=Color("ffffee")
	w.environment.ambient_light_energy=.65
	stage.add_child(w)
	for i in 3: await process_frame
	if DisplayServer.get_name()!="headless":
		await RenderingServer.frame_post_draw
		root.get_texture().get_image().save_png("/tmp/elecmods.png")
	stage.queue_free()
	await process_frame
	quit()
