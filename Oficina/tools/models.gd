extends RefCounted
const G=preload("res://world/geometry.gd")
static func make(host,id):
	var n=Node3D.new()
	host.add_child(n)
	var steel="a6bbc0"
	var orange="e88c26"
	var dark="223038"

	G.mesh(n,Vector3(0,-0.075,0),Vector3(0.065,0.25,0.063),dark)
	match id:
		"Serrote","Arco de serra","Serra elétrica","Estilete":
			G.mesh(n,Vector3(0,0.05,-0.19),Vector3(0.018,0.11,0.4),steel)
			for i in 10: G.mesh(n,Vector3(0,-0.012,-0.04-i*0.035),Vector3(0.016,0.024,0.024),steel).rotation.x=0.78
			G.mesh(n,Vector3(0,0.03,0),Vector3(0.075,0.14,0.08),orange)
		"Furadeira","Soldador","Esmeril","Cortadora","Politriz","Lixadeira":
			G.mesh(n,Vector3(0,0.07,-0.044),Vector3(0.12,0.13,0.23),"258381")
			G.mesh(n,Vector3(0,0.07,-0.18),Vector3(0.07,0.08,0.07),dark,"cyl").rotation.x=PI/2
			G.mesh(n,Vector3(0,0.07,-0.28),Vector3(0.02,0.02,0.2),steel)
			if id not in ["Furadeira","Soldador"]: G.mesh(n,Vector3(0,0.07,-0.3),Vector3(0.2,0.024,0.2),"43525a","cyl")
		"Martelo","Martelo de chapa":
			G.mesh(n,Vector3(0,0.11,0),Vector3(0.08,0.19,0.06),"c08245")
			G.mesh(n,Vector3(0,0.22,0),Vector3(0.085,0.087,0.25),steel)
		"Trena","Multímetro":
			G.mesh(n,Vector3.ZERO,Vector3(0.135,0.135,0.11),orange)
			G.mesh(n,Vector3(0,0,0.058),Vector3(0.095,0.056,0.01),dark)
			G.mesh(n,Vector3(0.07,0,0),Vector3(0.012,0.09,0.09),dark,"cyl").rotation.z=PI/2
			for j in 7: G.mesh(n,Vector3(0.01,0.025,-0.083-j*0.025),Vector3(0.023,0.004,0.004),dark)
			G.mesh(n,Vector3(0,0.018,-0.15),Vector3(0.045,0.01,0.23),"f6ce76")
		_:
			G.mesh(n,Vector3(0,0.02,0),Vector3(0.08,0.12,0.075),orange)
			G.mesh(n,Vector3(0,0.19,0),Vector3(0.024,0.26,0.024),steel)
			if id=="Pincel": G.mesh(n,Vector3(0,0.31,0),Vector3(0.11,0.13,0.05),"e5d3af")
			n.rotation.x=-1.1
	return n
