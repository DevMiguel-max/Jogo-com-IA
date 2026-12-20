extends RefCounted
const G=preload("res://world/geometry.gd")
static var tube
# Lotes pequenos por peça, inclusive no cabo curvo. A colisão usa a caixa da peça.
static func band(st,ring_a,ring_b,reverse=false):
	for i in ring_a.size():
		var j=(i+1)%ring_a.size()
		var quad=[ring_a[i],ring_b[i],ring_b[j],ring_a[j]]
		for k in [0,1,2,0,2,3]:
			st.add_vertex(quad[3-k if reverse else k])

static func profile_node(parent,mesh,color):
	var instance=MeshInstance3D.new()
	instance.mesh=mesh
	instance.material_override=G.paint(color)
	parent.add_child(instance)
	return instance

static func pipe(parent,dims,color):
	if not tube:
		# Tubo de aço Ø60, interno Ø54, comprimento e deformação por instância.
		var st=SurfaceTool.new()
		st.begin(Mesh.PRIMITIVE_TRIANGLES)
		var rings=[[],[],[],[]]
		for i in 20:
			var radial=Vector3(0,cos(i*TAU/20),sin(i*TAU/20))
			for side in 2:
				var center=Vector3(side-0.5,0,0)
				rings[side].append(center+radial*0.5)
				rings[side+2].append(center+radial*0.45)
		band(st,rings[0],rings[1])
		band(st,rings[3],rings[2])
		band(st,rings[2],rings[0])
		band(st,rings[1],rings[3])
		st.generate_normals()
		st.index()
		tube=st.commit()
	var n=profile_node(parent,tube,color)
	n.scale=dims
	return n

static func cable(parent,a,b,color):
	var st=SurfaceTool.new()
	st.begin(Mesh.PRIMITIVE_TRIANGLES)
	var delta=b-a
	var side=delta.cross(Vector3.UP)
	if side.length()<0.0001: side=Vector3.RIGHT
	side=side.normalized()
	var height=clampf(delta.length()*0.26,0.055,0.18)
	var previous=[]
	for step in 9:
		var t=step/8.0
		var center=a+delta*t+Vector3.UP*height*4*t*(1-t)
		var tangent=(delta+Vector3.UP*height*4*(1-2*t)).normalized()
		var up=tangent.cross(side)
		var ring=[]
		for i in 6:
			var angle=i*TAU/6.0
			ring.append(center+(side*cos(angle)+up*sin(angle))*0.005)
		if previous: band(st,previous,ring)
		previous=ring
	st.generate_normals()
	st.index()
	return profile_node(parent,st.commit(),color)
