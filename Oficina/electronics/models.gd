extends RefCounted
# Dimensões locais em milímetros, ampliadas em relação aos componentes avulsos.
const G=preload("res://world/geometry.gd")
const METAL="c4cbd0"
const GOLD="e0aa40"
const BLACK="151f29"
const RED="c4271e"
const BROWN="6d3119"
const BANDS={
	"Resistor":[RED,RED,BROWN,GOLD],
	"Resistor 470 Ω":["f6c619","932986",BROWN,GOLD],
	"Resistor 1 kΩ":[BROWN,"101316",RED,GOLD]
}
const LIGHTS={"LED":"ffbb0b","LED azul":"2489ff","LED verde":"32d752"}
const TEXT={
	"LED":"LED   2 V", "LED azul":"LED   3,2 V", "LED verde":"LED   2,2 V",
	"Bateria":"4 × AA   6 V", "Interruptor":"I   /   O", "Motor":"M   6 V",
	"Resistor":"220 Ω", "Resistor 470 Ω":"470 Ω", "Resistor 1 kΩ":"1 kΩ",
	"Diodo":"1N4007", "Fusível":"250 mA", "Reostato":"B1K",
	"Capacitor":"1000 µF 16 V", "Buzzer":"6 V CC", "Lâmpada":"6 V   0,6 W",
	"LDR":"GL5528", "Botão":"NA", "Placa":"PCB", "Conector":"PONTE"
}
const POLAR=["LED","LED azul","LED verde","Capacitor","Bateria","Buzzer","Motor"]
static var bodies={}
static var colors_material

static func body_mesh(id,on):
	var pressed=id in ["Botão","Interruptor"] and on
	var key=id+("-on" if pressed else "")
	if not bodies.has(key):
		var shapes=Node3D.new()
		common(shapes,id)
		component(shapes,id,pressed)
		bodies[key]=merge(shapes)
		shapes.free()
	return bodies[key]

static func build(n,p,reading):
	var module=Node3D.new()
	module.name="Eletronica"
	module.position.y=p.size.y*0.5
	module.scale=Vector3.ONE*0.001
	n.add_child(module)
	var id=p.item
	var shell=MeshInstance3D.new()
	shell.name="Corpo"
	shell.mesh=body_mesh(id,p.get("on",false))
	module.add_child(shell)
	var label=G.sign3(module,Vector3(0,3.2,88),TEXT.get(id,"LED"),0,0.42)
	label.name="Legenda"
	label.rotation.x=-PI/2
	label.outline_size=1
	label.cast_shadow=GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	if LIGHTS.has(id):
		dome(module,LIGHTS[id])
	elif id=="Lâmpada":
		dome(module,"ffaf34",true)
	elif id=="Motor":
		var rotor=Node3D.new()
		module.add_child(rotor)
		rotor.position.y=68
		G.mesh(rotor,Vector3.ZERO,Vector3(178,10,24),"ff9722").rotation.x=0.19
		G.mesh(rotor,Vector3(0,5,0),Vector3(29,14,29),METAL,"cyl")
		return rotor
	elif id=="Reostato":
		var mark=G.mesh(module,Vector3(0,70,0),Vector3(7,4,33),"fff9de")
		mark.name="Ponteiro"
	update(n,p,reading)
	return null

# Atualização de elementos dinâmicos sem reconstruir a malha do módulo.
static func update(n,p,reading):
	var m=n.get_node_or_null("Eletronica")
	if not m: return
	var id=p.item
	var setting=clampf(p.get("setting",0.5),0.0,1.0)
	var current=absf(reading.get("ma",0.0))
	var volts=absf(reading.get("v",0.0))
	var active=reading.get("active",current>0.001)
	if id in ["Botão","Interruptor"]:
		m.get_node("Corpo").mesh=body_mesh(id,p.get("on",false))
	elif LIGHTS.has(id):
		var intensity=sqrt(clampf(current/20.0,0.0,1.0)) if active else 0.0
		m.get_node("Vidro").material_override.emission_energy_multiplier=1.7*intensity
	elif id=="Lâmpada":
		var intensity=clampf(volts/6.0,0,1) if active else 0.0
		var glass=m.get_node("Vidro").material_override
		glass.albedo_color=Color("cedfe6",0.32).lerp(Color("ffb44a",0.66),intensity)
		glass.emission_energy_multiplier=2.0*intensity*intensity
		m.get_node("Filamento").material_override.emission_energy_multiplier=3.0*intensity
	elif id=="Buzzer":
		m.get_node("Legenda").text="6 V CC   ♪" if reading.get("active",volts>=3.0) else "6 V CC"
	elif id=="Capacitor":
		m.get_node("Legenda").text="1000 µF  %.1f V" % p.get("voltage",0.0)
	elif id=="LDR":
		m.get_node("Legenda").text="GL5528  %d%%" % roundi(setting*100.0)
	elif id=="Reostato":
		m.get_node("Legenda").text="B1K  %d%%" % roundi(setting*100.0)
		var mark=m.get_node("Ponteiro")
		mark.rotation.y=lerpf(-0.8,-TAU+0.8,setting)
		mark.position=Vector3(0,70,0)+mark.basis.z.normalized()*18.0

static func common(m,id):
	G.mesh(m,Vector3(0,1.2,88),Vector3(202,2,36),"112327")
	for side in [-1,1]:
		var x=side*115
		G.mesh(m,Vector3(x,14,0),Vector3(46,28,46),"ed3923" if side<0 else "10141b","cyl")
		G.mesh(m,Vector3(x,28,0),Vector3(28,5,28),METAL,"cyl")
		G.mesh(m,Vector3(x,31,0),Vector3(13,2,13),BLACK,"cyl")
		if id in POLAR:
			G.mesh(m,Vector3(x,2,41),Vector3(24,3,6),"f8f6de")
			if side<0: G.mesh(m,Vector3(x,2,41),Vector3(6,3,24),"f8f6de")
		# As trilhas terminam em contatos separados sob o componente.
		G.mesh(m,Vector3(side*61,1.1,0),Vector3(96,2,10),"ad753e")

static func component(m,id,pressed):
	if BANDS.has(id) or id=="Diodo":
		var diode=id=="Diodo"
		axial(m,0,222,7,METAL)
		axial(m,0,143,48 if diode else 58,BLACK if diode else "e4bf89")
		if diode:
			axial(m,52,14,50,"dedfe3")
		else:
			for i in 4:
				axial(m,[-51,-24,3,50][i],13,60,BANDS[id][i])
		return
	if LIGHTS.has(id):
		leads(m)
		G.mesh(m,Vector3(0,32,0),Vector3(83,9,83),LIGHTS[id],"cyl")
		G.mesh(m,Vector3(37,32,0),Vector3(10,10,41),BLACK)
		G.mesh(m,Vector3(0,55,0),Vector3(29,40,29),METAL,"cyl")
		return
	match id:
		"Bateria":
			G.mesh(m,Vector3(0,5,-5),Vector3(164,9,135),BLACK)
			for i in 4:
				var x=i*39-58.5
				var side=1 if i%2 else -1
				G.mesh(m,Vector3(x,26,-5),Vector3(36,118,36),"33424d","cyl").rotation.x=PI/2
				G.mesh(m,Vector3(x,26,-5+side*44),Vector3(37,31,37),"da823e","cyl").rotation.x=PI/2
				G.mesh(m,Vector3(x,26,-5+side*61),Vector3(14,6,14),METAL,"cyl").rotation.x=PI/2
		"Fusível":
			leads(m)
			G.mesh(m,Vector3(0,59,0),Vector3(83,23,83),"f5bb17","cyl").rotation.x=PI/2
		"LDR":
			G.mesh(m,Vector3(0,16,0),Vector3(102,27,102),"a85332","cyl")
			G.mesh(m,Vector3(0,30,0),Vector3(97,3,97),"eace98","cyl")
			for i in 5:
				var z=i*14-28
				G.mesh(m,Vector3(0,33,z),Vector3(61,2,5),BROWN)
				if i<4: G.mesh(m,Vector3(28 if i%2 else -28,33,z+7),Vector3(5,2,10),BROWN)
		"Reostato":
			for i in [-1,0,1]: G.mesh(m,Vector3(i*25,7,48),Vector3(10,7,33),METAL)
			G.mesh(m,Vector3(0,17,0),Vector3(110,30,110),METAL,"cyl")
			G.mesh(m,Vector3(0,50,0),Vector3(80,38,80),BLACK,"cyl")
		"Capacitor":
			leads(m)
			G.mesh(m,Vector3(0,68,0),Vector3(81,106,81),"194778","cyl")
			G.mesh(m,Vector3(35,68,0),Vector3(12,105,34),"e2ecd7")
			for height in [40,67,94]:
				G.mesh(m,Vector3(42,height,0),Vector3(2,5,18),BLACK)
			G.mesh(m,Vector3(0,122,0),Vector3(71,3,71),METAL,"cyl")
			for a in [-0.78,0.78]:
				G.mesh(m,Vector3(0,124,0),Vector3(4,1,61),"58646c").rotation.y=a
		"Lâmpada":
			G.mesh(m,Vector3(0,13,0),Vector3(98,22,98),"fcf1d8","cyl")
			G.mesh(m,Vector3(0,36,0),Vector3(65,29,65),BLACK,"cyl")
			for y in [26,35,44]: G.mesh(m,Vector3(0,y,0),Vector3(68,6,68),METAL,"cyl")
			for side in [-1,1]: G.mesh(m,Vector3(18*side,64,0),Vector3(4,44,4),METAL)
		"Buzzer":
			G.mesh(m,Vector3(0,34,0),Vector3(115,66,115),BLACK,"cyl")
			G.mesh(m,Vector3(0,68,0),Vector3(35,3,35),"4d5658","cyl")
			G.mesh(m,Vector3(0,70,0),Vector3(26,2,26),"040509","cyl")
			for a in [0,PI/2]: G.mesh(m,Vector3(-36,68,0),Vector3(20,2,5),"e6ecdd").rotation.y=a
		"Interruptor":
			G.mesh(m,Vector3(0,14,0),Vector3(107,24,134),BLACK)
			var rocker=Node3D.new()
			m.add_child(rocker)
			rocker.position.y=36
			rocker.rotation.x=0.29 if pressed else -0.29
			G.mesh(rocker,Vector3.ZERO,Vector3(90,30,116),"26754d" if pressed else "ac3a26")
			G.mesh(rocker,Vector3(0,16,30),Vector3(6,3,23),"fffbe5")
			G.mesh(rocker,Vector3(0,16,-28),Vector3(26,3,26),"fffbe5","cyl")
			G.mesh(rocker,Vector3(0,18,-28),Vector3(15,2,15),BLACK,"cyl")
		"Botão":
			G.mesh(m,Vector3(0,18,0),Vector3(101,32,101),BLACK)
			G.mesh(m,Vector3(0,36,0),Vector3(93,6,93),METAL)
			G.mesh(m,Vector3(0,40 if pressed else 57,0),Vector3(60,37,60),RED,"cyl")
		"Motor":
			G.mesh(m,Vector3(0,23,0),Vector3(128,40,128),METAL,"cyl")
			G.mesh(m,Vector3(0,45,0),Vector3(95,8,95),"293c46","cyl")
			G.mesh(m,Vector3(0,56,0),Vector3(20,19,20),GOLD,"cyl")
		"Conector":
			G.mesh(m,Vector3(0,19,0),Vector3(153,34,91),"2675a7")
			for side in [-1,1]:
				G.mesh(m,Vector3(side*37,38,0),Vector3(45,8,45),METAL,"cyl")
				G.mesh(m,Vector3(side*37,43,0),Vector3(34,2,7),BLACK).rotation.y=0.4
		"Placa":
			for i in [-1,1]:
				G.mesh(m,Vector3(0,3,43*i),Vector3(159,4,18),BLACK)
				for j in range(-3,4): G.mesh(m,Vector3(j*23,6,43*i),Vector3(9,6,9),GOLD)
			for x in [-65,0,65]: G.mesh(m,Vector3(x,2,0),Vector3(8,2,88),GOLD)

static func axial(m,x,length,diameter,tint):
	G.mesh(m,Vector3(x,30,0),Vector3(diameter,length,diameter),tint,"cyl").rotation.z=PI/2

static func leads(m):
	for side in [-1,1]:
		G.mesh(m,Vector3(16*side,17,0),Vector3(6,32,6),METAL,"cyl")

static func dome(m,tint,bulb=false):
	var glass=G.mesh(m,Vector3(0,84 if bulb else 68,0),Vector3(101,100,101) if bulb else Vector3(73,84,73),tint,"ball")
	glass.name="Vidro"
	var mat=glass.material_override.duplicate()
	mat.transparency=BaseMaterial3D.TRANSPARENCY_ALPHA
	mat.albedo_color=Color("cedfe6",0.36) if bulb else Color(tint,0.86)
	mat.roughness=0.16
	mat.emission_enabled=true
	mat.emission=Color(tint)
	mat.emission_energy_multiplier=1.7
	glass.material_override=mat
	if bulb:
		var filament=G.mesh(m,Vector3(0,86,0),Vector3(42,6,6),"835338")
		filament.name="Filamento"
		filament.material_override=filament.material_override.duplicate()
		filament.material_override.emission_enabled=true
		filament.material_override.emission=Color("ffd673")

# Uma superfície por corpo estático, com cores de vértice e geometria compartilhada.
static func merge(host):
	var verts=PackedVector3Array()
	var normals=PackedVector3Array()
	var indices=PackedInt32Array()
	var colors=PackedColorArray()
	for node in host.find_children("*","MeshInstance3D",true,false):
		var trans=node.transform
		var parent=node.get_parent()
		while parent!=host:
			trans=parent.transform*trans
			parent=parent.get_parent()
		var normal_matrix=trans.basis.inverse().transposed()
		var src=node.mesh.get_mesh_arrays()
		var first=verts.size()
		for i in src[Mesh.ARRAY_INDEX]: indices.append(first+i)
		for v in src[Mesh.ARRAY_VERTEX]:
			verts.append(trans*v)
			colors.append(node.material_override.albedo_color)
		for v in src[Mesh.ARRAY_NORMAL]: normals.append((normal_matrix*v).normalized())
	var arrays=[]
	arrays.resize(Mesh.ARRAY_MAX)
	arrays[Mesh.ARRAY_VERTEX]=verts
	arrays[Mesh.ARRAY_NORMAL]=normals
	arrays[Mesh.ARRAY_COLOR]=colors
	arrays[Mesh.ARRAY_INDEX]=indices
	if colors_material==null:
		colors_material=StandardMaterial3D.new()
		colors_material.vertex_color_use_as_albedo=true
		colors_material.vertex_color_is_srgb=true
		colors_material.roughness=0.61
	var mesh=ArrayMesh.new()
	mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES,arrays)
	mesh.surface_set_material(0,colors_material)
	return mesh
