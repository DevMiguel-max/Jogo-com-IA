extends RefCounted

# Rede CC de bancada. Cada terminal par é vermelho e cada ímpar é preto.
# Fios ideais unem nós. Uma resistência pequena nos contatos permite medir corrente.
const SUPPLY=6.0
const CONTACT=0.001
const FUSE_LIMIT=0.25
const MAX_NODES=68
const OHMS={"Motor":30.0,"Resistor":220.0,"Fusível":CONTACT,"LED":CONTACT,
	"Diodo":CONTACT,"Conector":CONTACT,"Interruptor":CONTACT,"Placa":CONTACT}
const DROP={"LED":2.0,"Diodo":0.6}
var results={}

func connect_pair(graph,a,b):
	if not graph.has(a): graph[a]=[]
	if not graph.has(b): graph[b]=[]
	graph[a].append(b)
	graph[b].append(a)

func flood(graph,start,visited,tag):
	var stack=[start]
	var found=[]
	while stack:
		var key=stack.pop_back()
		if visited.has(key): continue
		visited[key]=tag
		found.append(key)
		stack.append_array(graph.get(key,[]))
	return found

func evaluate(s):
	results={}
	var cables={}
	var groups={}
	for link in s.links:
		if link.type!="Fio": continue
		connect_pair(cables,link.a*2+link.pa,link.b*2+link.pb)
		connect_pair(groups,link.a,link.b)
	var seen={}
	for id in s.parts:
		if s.parts[id].item!="Bateria" or seen.has(id): continue
		var group=flood(groups,id,seen,id)
		var nets={}
		var count=0
		var batteries=[]
		for key in group:
			if s.parts[key].item=="Bateria": batteries.append(key)
			for pin in [key*2,key*2+1]:
				if not nets.has(pin):
					flood(cables,pin,nets,count)
					count+=1
		var status=solve(s.parts,group,nets,count,batteries)
		if status:
			for battery in batteries:
				results[battery]={"v":SUPPLY,"ma":0.0,"status":status}
	return results

func solve(parts,group,nets,count,batteries):
	if count>MAX_NODES: return "Rede complexa"
	var pos=nets[batteries[0]*2]
	var neg=nets[batteries[0]*2+1]
	if pos==neg: return "Curto na bateria"
	for id in batteries:
		if nets[id*2]!=pos or nets[id*2+1]!=neg:
			return "Use baterias em paralelo (+ com +)"
	var branches=[]
	for key in group:
		var item=parts[key].item
		if not OHMS.has(item): continue
		branches.append({"id":key,"item":item,"a":nets[key*2],"b":nets[key*2+1],
			"r":OHMS[item],"drop":DROP.get(item,0.0),
			"closed":item!="Interruptor" or parts[key].get("on",false)})
	var tripped=false
	# Diodos conduzem apenas com polarização direta. Ao abrir um fusível,
	# recalculamos as tensões para manter os outros ramos em funcionamento.
	for attempt in 20:
		var volts=voltages(count,branches,pos,neg)
		if not volts: return "Rede complexa"
		var changed=false
		for e in branches:
			e.dv=volts[e.a]-volts[e.b]
			e.current=(e.dv-e.drop)/e.r if e.closed else 0.0
			if e.drop and ((e.closed and e.dv<e.drop-1e-8) or (not e.closed and e.dv>e.drop+1e-8)):
				e.closed=not e.closed
				changed=true
		if changed: continue
		for e in branches:
			if e.item=="Fusível" and absf(e.current)>FUSE_LIMIT+1e-7:
				e.closed=false
				changed=true
				tripped=true
		if changed: continue
		var total=0.0
		for e in branches:
			if e.item=="LED" and e.current>0.0300001: return "Curto ou sobrecarga no LED"
			if e.a==pos: total+=e.current
			if e.b==pos: total-=e.current
		if total>0.6000001: return "Curto ou sobrecarga"
		var status="Em operação" if total>0.00005 else "Circuito aberto"
		if tripped: status="Fusível desarmado"
		for id in batteries:
			results[id]={"v":SUPPLY,"ma":milliamps(total/batteries.size()),"status":status}
		for e in branches:
			var ma=milliamps(e.current)
			var state="Em operação" if ma else "Sem corrente"
			if not e.closed:
				if e.item=="Fusível": state="Fusível desarmado"
				elif e.item=="Interruptor": state="Interruptor aberto"
				elif e.dv<0: state="Polaridade invertida"
			results[e.id]={"v":absf(e.dv),"ma":ma,"status":state}
		return ""
	return "Rede complexa"

func milliamps(amps):
	return roundf(absf(amps)*10000.0)/10.0

# Soma de correntes em cada nó (Kirchhoff). Linhas de alimentação fixam 0 e 6 V.
# A fuga de 0,1 nS evita uma matriz singular nos terminais flutuantes.
func voltages(n,branches,pos,neg):
	var rows=[]
	for k in n:
		var row=PackedFloat64Array()
		row.resize(n+1)
		row[k]=1e-10
		rows.append(row)
	for e in branches:
		if not e.closed or e.a==e.b: continue
		var g=1.0/e.r
		rows[e.a][e.a]+=g
		rows[e.b][e.b]+=g
		rows[e.a][e.b]-=g
		rows[e.b][e.a]-=g
		rows[e.a][n]+=e.drop*g
		rows[e.b][n]-=e.drop*g
	for fixed in [pos,neg]:
		rows[fixed].fill(0.0)
		rows[fixed][fixed]=1.0
	rows[pos][n]=SUPPLY
	# Eliminação de Gauss com pivotamento parcial.
	for k in n:
		var pivot=k
		for i in range(k+1,n):
			if absf(rows[i][k])>absf(rows[pivot][k]): pivot=i
		if absf(rows[pivot][k])<1e-14: return []
		var tmp=rows[k]
		rows[k]=rows[pivot]
		rows[pivot]=tmp
		for i in range(k+1,n):
			if rows[i][k]==0: continue
			var ratio=rows[i][k]/rows[k][k]
			for j in range(k+1,n+1):
				rows[i][j]-=ratio*rows[k][j]
	var values=PackedFloat64Array()
	values.resize(n)
	for i in range(n-1,-1,-1):
		var value=rows[i][n]
		for j in range(i+1,n): value-=rows[i][j]*values[j]
		values[i]=value/rows[i][i]
	return values

func reading(id):
	var r=results.get(id,{"v":0.0,"ma":0.0,"status":"Sem corrente"})
	return "%s    •    %.2f V    /    %.1f mA" % [r.status,r.v,r.ma]
