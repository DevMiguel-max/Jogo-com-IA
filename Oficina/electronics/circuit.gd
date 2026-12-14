extends RefCounted
# 6 V. Terminais pares positivos, ímpares negativos. Percorre malhas simples.
var graph={}
var results={}
var parts
var budget
var shorted=false
var paths=[]
func edge(a,b,id=0):
	if not graph.has(a): graph[a]=[]
	graph[a].append([b,id])

func evaluate(s):
	parts=s.parts
	graph={}
	results={}
	var sources=[]
	for id in parts:
		var item=parts[id].item
		if item=="Bateria":
			sources.append(id)
			results[id]={"v":6.0,"ma":0.0,"status":"Circuito aberto"}
			continue
		if item=="Interruptor" and not parts[id].get("on",false): continue
		if item in ["LED","Diodo","Interruptor","Motor","Resistor","Fusível","Conector","Placa"]:
			edge(id*2,id*2+1,id)
			if item not in ["LED","Diodo"]: edge(id*2+1,id*2,id)
	for link in s.links:
		if link.type=="Fio":
			var a=link.a*2+link.pa
			var b=link.b*2+link.pb
			edge(a,b)
			edge(b,a)
	for id in sources:
		budget=1500
		shorted=false
		paths=[]
		walk(id*2,id*2+1,[],[],0.0,0.0)
		if shorted or budget<=0:
			results[id].status="Curto ou sobrecarga" if shorted else "Rede complexa"
			continue
		for path in paths:
			var amps=path[1]
			results[id].ma+=amps*1000
			results[id].status="Em operação"
			for part in path[0]:
				var item=parts[part].item
				var v={"LED":2.0,"Diodo":0.6,"Motor":amps*30,"Resistor":amps*220}.get(item,0.0)
				results[part]={"v":v,"ma":amps*1000,"status":"Em operação"}
	return results

func walk(vertex,end,seen,loads,ohms,drop):
	if vertex in seen or seen.size()>64 or budget<=0: return
	budget-=1
	if vertex==end:
		if drop>=6: return
		if ohms<10:
			shorted=true
			return
		var amps=(6.0-drop)/ohms
		for id in loads:
			if parts[id].item=="LED" and amps>0.03:
				shorted=true
				return
		paths.append([loads,amps])
		return
	for pair in graph.get(vertex,[]):
		var id=pair[1]
		var item=parts[id].item if id else ""
		var r={"Resistor":220,"Motor":30}.get(item,0)
		var dv={"LED":2,"Diodo":0.6}.get(item,0.0)
		walk(pair[0],end,seen+[vertex],loads+[id] if id else loads,ohms+r,drop+dv)

func reading(id):
	var r=results.get(id,{"v":0.0,"ma":0.0,"status":"Sem corrente"})
	return "%s    •    %.2f V    /    %.1f mA" % [r.status,r.v,r.ma]
