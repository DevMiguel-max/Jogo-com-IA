extends RefCounted
static var paints = {}

static func paint(color):
	if not paints.has(color):
		var m = StandardMaterial3D.new()
		m.albedo_color = Color(color)
		m.roughness = 0.78
		if color in ["cf8953","da9450","f0c18b","af6338","dbad75","b58759","edb974","c5864b","8b5132"]:
			m.albedo_texture=preload("res://assets/wood.jpg")
			m.albedo_color=Color(color).lightened(0.62)
			m.emission_enabled=true
			m.emission=Color(color)
			m.emission_energy_multiplier=0.19
			m.uv1_scale=Vector3(1,2,1)
		if color in ["a6bbc0","65767b","43525a"]:
			m.metallic = 0.35
			m.roughness = 0.32
		paints[color]=m
	return paints[color]

static func mesh(host, pos, dims, color, shape="box"):
	var n=MeshInstance3D.new()
	match shape:
		"box": n.mesh=BoxMesh.new()
		"ball":
			n.mesh=SphereMesh.new()
			n.mesh.radial_segments=12
			n.mesh.rings=6
		_:
			n.mesh=CylinderMesh.new()
			n.mesh.radial_segments=12
			if shape=="cone": n.mesh.top_radius=0
	n.position=pos
	n.scale=dims/n.mesh.get_aabb().size
	n.material_override=paint(color)
	host.add_child(n)
	return n

static func body(host,pos,dims,action="",layer=1):
	var n=StaticBody3D.new()
	n.collision_layer=layer
	n.position=pos
	n.set_meta("act",action)
	host.add_child(n)
	var collider=CollisionShape3D.new()
	collider.shape=BoxShape3D.new()
	collider.shape.size=dims
	n.add_child(collider)
	return n

static func block(host,pos,dims,color,action=""):
	var n=body(host,pos,dims,action)
	mesh(n,Vector3.ZERO,dims,color)
	return n

static func sign3(host,pos,caption,angle=0,scale_factor=0.005):
	var n=Label3D.new()
	n.text=caption
	n.pixel_size=scale_factor
	n.font_size=52
	n.outline_size=8
	n.modulate=Color("fff1cd")
	n.position=pos
	n.rotation.y=angle
	host.add_child(n)
	return n
