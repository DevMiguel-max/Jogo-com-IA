extends RefCounted
const TASKS={
	"Rádio":["Módulo de rádio","Ferro de solda","Estanho","Contato partido","693e27"],
	"Banco":["Banco baixo","Chave","Parafuso","Travessa solta","cd9559"],
	"Caixa":["Caixa de aço","Soldador","Eletrodo","Fissura na tampa","65767b"]
}
const G=preload("res://world/geometry.gd")
static func visual(n,p):
	var fault=not p.get("repaired",false)
	match p.item:
		"Rádio":
			G.mesh(n,Vector3(-0.082,0,0.113),Vector3(0.156,0.025,0.156),"23343e","cyl").rotation.x=PI/2
			for i in 4:
				G.mesh(n,Vector3(-0.082,i*0.03-0.045,0.13),Vector3(0.14,0.008,0.01),"afbab3")
			G.mesh(n,Vector3(0.1,0.027,0.113),Vector3(0.115,0.05,0.012),"8c2719" if fault else "5ee398")
			G.mesh(n,Vector3(0.1,-0.052,0.12),Vector3(0.05,0.044,0.05),"b7c2bc","cyl").rotation.x=PI/2
		"Banco":
			G.mesh(n,Vector3(0,0.045,0),Vector3(0.56,0.05,0.4),"cf8953").rotation.z=0.17 if fault else 0.0
		"Caixa":
			G.mesh(n,Vector3(0,0.123,0),Vector3(0.51,0.04,0.35),"263e45").rotation.z=-0.09 if fault else 0.0
			G.mesh(n,Vector3(0,0.153,0),Vector3(0.15,0.05,0.055),"e09327")

static func repair(op,p,tool):
	if p.get("repaired",false): return "Reparo concluído"
	var task=TASKS[p.item]
	if tool!=task[1]: return task[3]+" • use "+task[1]
	var materials={}
	materials[task[2]]=1
	var message=op.finish(p,"repaired",materials,"Reparado • "+task[0])
	if op.changed and tool=="Soldador": p.heat=90.0
	return message
