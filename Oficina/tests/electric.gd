extends SceneTree
var simulation=preload("res://electronics/circuit.gd").new()
var s={"parts":{},"links":[]}

func setup(items,wires):
	s.parts.clear()
	s.links.clear()
	for item in items:
		s.parts[s.parts.size()+1]={"item":item,"on":true}
	for pins in wires:
		s.links.append({"type":"Fio","a":pins[0],"pa":pins[1],"b":pins[2],"pb":pins[3]})
	return simulation.evaluate(s)

func _initialize():
	var r=setup(["Bateria","Interruptor","Resistor","LED","LED","Motor"],
		[[1,0,2,0],[2,1,3,0],[3,1,4,0],[4,1,1,1],[3,1,5,0],[5,1,1,1],[2,1,6,0],[6,1,1,1]])
	assert(r[1].ma==218.2 and r[2].ma==218.2 and r[6].ma==200.0)
	assert(r[3].ma==18.2 and r[4].ma==9.1 and r[5].ma==9.1)
	assert(absf(r[3].v-4.0)<0.001 and absf(r[4].v-2.0)<0.001)
	s.parts[2].on=false
	r=simulation.evaluate(s)
	assert(r[1].ma==0 and r[6].ma==0 and absf(r[2].v-6.0)<0.001)
	print("PASS series, parallel, total current, shared LED resistor, open switch voltage")
	r=setup(["Bateria","LED"],[[1,0,2,1],[2,0,1,1]])
	assert(r[2].ma==0 and r[2].status.contains("invertida"))
	r=setup(["Bateria","LED"],[[1,0,2,0],[2,1,1,1]])
	assert(r[1].status.begins_with("Curto") and not r.has(2))
	r=setup(["Bateria","Resistor","Diodo","LED"],[[1,0,2,0],[2,1,3,0],[3,1,4,0],[4,1,1,1]])
	assert(r[4].ma==15.5 and r[2].ma==r[3].ma and absf(r[3].v-0.6)<0.001)
	print("PASS reversed polarity, LED overload, diode forward drop")
	r=setup(["Bateria","Fusível","Motor","Motor","Resistor"],
		[[1,0,2,0],[2,1,3,0],[3,1,1,1],[2,1,4,0],[4,1,1,1],[1,0,5,0],[5,1,1,1]])
	assert(r[2].status=="Fusível desarmado" and r[2].ma==0 and r[4].ma==0)
	assert(r[1].ma==27.3 and r[5].ma==27.3)
	s.links.remove_at(3)
	r=simulation.evaluate(s)
	assert(r[2].ma==200 and r[3].ma==200 and r[1].ma==227.3)
	print("PASS fuse isolation and reset")
	r=setup(["Bateria","Bateria","Motor"],[[1,0,2,0],[1,1,2,1],[1,0,3,0],[3,1,2,1]])
	assert(r[3].ma==200 and r[1].ma==100 and r[2].ma==100)
	r=setup(["Bateria","Motor","Bateria","Resistor"],[[1,0,2,0],[2,1,1,1],[3,0,4,0],[4,1,3,1]])
	assert(r[1].ma==200 and r[3].ma==27.3)
	print("PASS batteries in parallel and independent projects")
	r=setup(["Bateria","Resistor","Motor"],[[1,0,2,1],[2,0,3,1],[3,0,1,1]])
	assert(r[1].ma==24.0 and r[3].ma==24.0 and absf(r[2].v-5.28)<0.001)
	r=setup(["Bateria","Conector","Interruptor"],[[1,0,2,0],[2,1,3,1],[3,0,1,1]])
	assert(r[1].status.begins_with("Curto"))
	s.parts[3].on=false
	r=simulation.evaluate(s)
	assert(r[1].ma==0.0 and r[1].status=="Circuito aberto")
	print("PASS reverse non-polar loads, short protection and recovery")
	var items=["Bateria"]
	var links=[]
	for i in range(2,72):
		items.append("Resistor")
		links.append([i-1,0,i,1])
	r=setup(items,links)
	assert(r[1].status=="Rede complexa")
	print("PASS network size guard")
	quit()
