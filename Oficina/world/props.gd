extends RefCounted
const G=preload("res://world/geometry.gd")
static var scenes={}
static var shade_mesh

# A origem dos itens de cenário fica no chão. Caixas de colisão são independentes da malha.
static func model(host,path,pos,yaw=0.0,factor=1.0):
	if not scenes.has(path):
		scenes[path]=load("res://assets/"+path+".glb")
	var n=scenes[path].instantiate()
	n.set_meta("model",path)
	n.position=pos
	n.rotation.y=yaw
	n.scale*=factor
	host.add_child(n)
	return n

static func item(host,path,pos,box,action="",yaw=0.0,factor=1.0):
	var body=G.body(host,pos+Vector3.UP*box.y*0.5,box,action)
	body.rotation.y=yaw
	model(body,path,Vector3.DOWN*box.y*0.5,0,factor)
	if absf(pos.y)<0.04:
		shade(host,pos,Vector2(box.x,box.z)*1.54,yaw)
	return body

# Sombra de contato suave, também nos aparelhos com sombras dinâmicas desligadas.
static func shade(host,pos,dims,yaw=0.0):
	if not shade_mesh:
		var grad=Gradient.new()
		grad.colors=PackedColorArray([Color(0.07,0.08,0.1,0.49),Color(0.07,0.08,0.1,0)])
		var tex=GradientTexture2D.new()
		tex.width=64
		tex.height=64
		tex.gradient=grad
		tex.fill=GradientTexture2D.FILL_RADIAL
		tex.fill_from=Vector2(0.5,0.5)
		tex.fill_to=Vector2(1,0.5)
		var mat=StandardMaterial3D.new()
		mat.albedo_texture=tex
		mat.transparency=BaseMaterial3D.TRANSPARENCY_ALPHA
		mat.shading_mode=BaseMaterial3D.SHADING_MODE_UNSHADED
		shade_mesh=PlaneMesh.new()
		shade_mesh.size=Vector2.ONE
		shade_mesh.material=mat
	var shadow=MeshInstance3D.new()
	shadow.mesh=shade_mesh
	shadow.cast_shadow=GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	shadow.position=pos+Vector3.UP*0.008
	shadow.rotation.y=yaw
	shadow.scale=Vector3(dims.x,1,dims.y)
	host.add_child(shadow)
