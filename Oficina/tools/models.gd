extends RefCounted
const G=preload("res://world/geometry.gd")
const Props=preload("res://world/props.gd")

# Nome da malha, escala no painel e escala em primeira pessoa.
const ASSETS={
	"Pincel":["paint_brush",1.67,1.08],
	"Martelo":["wooden_hammer_01",1.58,1.05],
	"Martelo de chapa":["cross_pein_hammer",1.51,1.03],
	"Serrote":["handsaw_wood",0.92,0.72],
	"Arco de serra":["rusted_hacksaw",1.1,0.86],
	"Furadeira":["drill_01",1.93,1.48],
	"Chave":["flathead_screwdriver",1.73,1.04],
	"Chave de boca":["combination_wrench",1.38,0.93],
	"Alicate":["pliers",2.07,1.47],
	"Trena":["measuring_tape_01",2.6,1.5],
	"Multímetro":["retro_multimeter",1.25,0.82],
	"Soldador":["propane_torch_02",1.2,0.75],
	"Prensa":["bench_vice_01",0.95,0.65],
	"Cortadora":["bolt_cutters_01",0.59,0.47]
}

static func mount(host,id,side):
	var facing=PI if side>0 else 0.0
	if id not in ASSETS:
		var old=procedural(host,id)
		old.rotation.y=PI/2+facing
		old.scale*=1.05
		old.position.y=-0.07
		if id in ["Politriz","Esmeril","Lixadeira"]: old.position.x=-side*0.16
		return old
	var spec=ASSETS[id]
	var yaw=facing if id=="Multímetro" else facing+PI/2
	var y=-0.34 if id=="Prensa" else -0.055
	return Props.model(host,"ferramentas/"+spec[0],Vector3(0,y,0),yaw,spec[1])

static func make(host,id):
	if not id in ASSETS: return procedural(host,id)
	var pivot=Node3D.new()
	host.add_child(pivot)
	var spec=ASSETS[id]
	var tool=Props.model(pivot,"ferramentas/"+spec[0],Vector3.ZERO,0,spec[2])
	if id in ["Serrote","Arco de serra"]:
		tool.position.z=-0.16
	elif id=="Multímetro":
		tool.rotation.x=-0.25
		tool.rotation.y=-0.68
	elif id=="Prensa":
		tool.position.y=-0.13
		tool.rotation.y=PI/2
	elif id not in ["Furadeira","Trena"]:
		tool.rotation.x=-0.72
		tool.rotation.z=0.28
		if id in ["Alicate","Chave de boca","Cortadora"]: tool.rotate_object_local(Vector3.UP,PI/2)
	return pivot

static func procedural(host,id):
	var n=Node3D.new()
	host.add_child(n)
	var steel="a6bbc0"
	var orange="e88c26"
	var dark="223038"
	G.mesh(n,Vector3(0,-0.075,0),Vector3(0.065,0.25,0.063),dark)
	match id:
		"Serra elétrica":
			G.mesh(n,Vector3(0,0.04,-0.08),Vector3(0.15,0.17,0.25),orange)
			Props.model(n,"ferramentas/saw_blade",Vector3(0.065,0.01,-0.24),0,1.4)
			G.mesh(n,Vector3(0,-0.04,-0.19),Vector3(0.19,0.013,0.33),dark)
		"Estilete":
			G.mesh(n,Vector3(0,0.015,0),Vector3(0.04,0.22,0.05),orange)
			G.mesh(n,Vector3(0,0.148,0),Vector3(0.008,0.085,0.035),steel)
			n.rotation.x=-0.96
		"Esmeril","Politriz","Lixadeira":
			G.mesh(n,Vector3(0,0.07,-0.044),Vector3(0.12,0.13,0.23),"258381")
			G.mesh(n,Vector3(0,0.07,-0.18),Vector3(0.07,0.08,0.07),dark,"cyl").rotation.x=PI/2
			G.mesh(n,Vector3(0,0.07,-0.25),Vector3(0.02,0.02,0.17),steel)
			if id=="Lixadeira":
				G.mesh(n,Vector3(0,0.045,-0.28),Vector3(0.15,0.064,0.19),"b87845")
			else:
				G.mesh(n,Vector3(0,0.07,-0.3),Vector3(0.2,0.034,0.2),"e8e1cc" if id=="Politriz" else "43525a","cyl")
		_:
			G.mesh(n,Vector3(0,0.02,0),Vector3(0.08,0.12,0.075),orange)
			G.mesh(n,Vector3(0,0.19,0),Vector3(0.024,0.26,0.024),steel)
			n.rotation.x=-1.1
	return n
