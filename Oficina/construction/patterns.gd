extends RefCounted
var w
var result

func start():
	result={"first":1,"parts":{},"links":[],"needs":{}}

func add(item,pos,angle=0.0):
	var p=w.new_part(item)
	p.pos=pos
	p.rot=Basis(Vector3.BACK,angle)
	result.parts[result.parts.size()+1]=p
	result.needs[item]=result.needs.get(item,0)+1

func attach(a,b,kind,pa=1,pb=0):
	result.links.append({"a":a,"b":b,"type":kind,"pa":pa,"pb":pb,"used":{kind:1},"cost":w.catalog.items[kind].price})
	result.needs[kind]=result.needs.get(kind,0)+1

func examples(shop):
	w=shop
	var plans={}
	start()
	add("Ripa",Vector3.ZERO,PI/2)
	for pt in [Vector3(0.98,0,0),Vector3(0.98,0,0.62),Vector3(0,0,0.62)]:
		add("Ripa",pt,PI/2)
	add("Painel",Vector3(0.49,0.532,0.31))
	for leg in range(1,5): attach(leg,5,"Parafuso")
	plans["Mesa de trabalho"]=result
	start()
	for name_item in ["Bateria","Interruptor","Resistor","LED"]:
		add(name_item,Vector3(result.parts.size()*0.39,-0.00 if name_item=="Bateria" else -0.04,0))
	attach(1,2,"Fio",0,0)
	attach(2,3,"Fio")
	attach(3,4,"Fio")
	attach(4,1,"Fio",1,1)
	plans["Luminária de bancada"]=result
	start()
	add("Bateria",Vector3.ZERO)
	add("Interruptor",Vector3(0.39,-0.04,0))
	add("Motor",Vector3(0.78,0,0))
	attach(1,2,"Fio",0,0)
	attach(2,3,"Fio")
	attach(3,1,"Fio",1,1)
	plans["Motor com chave"]=result
	return plans
