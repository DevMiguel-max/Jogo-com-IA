extends RefCounted

# Rede CC de bancada. Cada terminal par é vermelho e cada ímpar é preto.
# Fios ideais unem nós. Uma resistência pequena nos contatos permite medir corrente.
const Components=preload("res://electronics/components.gd")
const STEP=0.05
const CAPACITANCE=0.001
const SUPPLY=6.0
const CONTACT=0.001
const FUSE_LIMIT=0.25
const MAX_NODES=68
const OHMS={"Motor":30.0,"Resistor":220.0,"Fusível":CONTACT,"LED":CONTACT,
	"Diodo":CONTACT,"Conector":CONTACT,"Interruptor":CONTACT,"Placa":CONTACT,
	"Resistor 470 Ω":470.0,"Resistor 1 kΩ":1000.0,"LED azul":CONTACT,"LED verde":CONTACT,
	"Lâmpada":60.0,"Buzzer":200.0,"LDR":100000.0,"Reostato":500.0,"Botão":CONTACT,
	"Capacitor":STEP/CAPACITANCE}
const DROP={"LED":2.0,"LED azul":3.2,"LED verde":2.2,"Diodo":0.6}
var results={}
var charging=false

# Euler implícito. Somente o relógio da simulação altera a carga, nunca a
# consulta do multímetro, da venda ou do modelo salvo.
func advance(s):
	for id in results:
		var r=results[id]
		if r.has("next_voltage") and s.parts.has(id):
			s.parts[id].voltage=r.next_voltage
	return evaluate(s)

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
	charging=false
	results={}
	var cables={}
	var groups={}
	for link in s.links:
		if link.type!="Fio": continue
		connect_pair(cables,link.a*2+link.pa,link.b*2+link.pb)
		connect_pair(groups,link.a,link.b)
	var seen={}
	for id in s.parts:
		if s.parts[id].item not in ["Bateria","Capacitor"] or seen.has(id): continue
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
			for key in group:
				if key not in batteries and s.parts[key].item!="Capacitor": continue
				results[key]={"v":SUPPLY if key in batteries else parts_voltage(s.parts[key]),"ma":0.0,"status":status,"active":false}
	return results

func parts_voltage(piece):
	return piece.get("voltage",0.0) if piece.item=="Capacitor" else 0.0

func solve(parts,group,nets,count,batteries):
	if count>MAX_NODES: return "Rede complexa"
	var pos=-1
	var neg=nets[group[0]*2+1]
	if batteries:
		pos=nets[batteries[0]*2]
		neg=nets[batteries[0]*2+1]
	if pos==neg: return "Curto na bateria"
	for id in batteries:
		if nets[id*2]!=pos or nets[id*2+1]!=neg:
			return "Use baterias em paralelo (+ com +)"
	var branches=[]
	for key in group:
		var item=parts[key].item
		if not OHMS.has(item): continue
		var resistance=OHMS[item]
		if item in ["Reostato","LDR"]:
			resistance=maxf(CONTACT,Components.ohms(item,parts[key].get("setting",0.5)))
		branches.append({"id":key,"item":item,"a":nets[key*2],"b":nets[key*2+1],
			"r":resistance,"drop":DROP.get(item,parts_voltage(parts[key])),
			"closed":item not in ["Interruptor","Botão"] or parts[key].get("on",false)})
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
			if (e.item in DROP or e.item=="Buzzer") and ((e.closed and e.dv<e.drop-1e-8) or (not e.closed and e.dv>e.drop+1e-8)):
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
			if e.item=="Capacitor" and e.dv< -0.01: return "Capacitor invertido"
			if e.item in Components.LEDS and e.current>0.0300001: return "Curto ou sobrecarga no LED"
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
				elif e.item in ["Interruptor","Botão"]: state=e.item+" aberto"
				elif e.dv<0: state="Polaridade invertida"
			var reading={"v":absf(e.dv),"ma":ma,"status":state,"active":ma>0}
			if e.item=="Capacitor":
				var target=clampf(e.dv,0.0,SUPPLY)
				var delta_v=target-e.drop
				reading.next_voltage=target
				reading.v=e.drop
				reading.status="Carga estável"
				if absf(delta_v)>0.00001:
					charging=true
					reading.status="Carregando" if delta_v>0 else "Descarregando"
			elif e.item=="Buzzer":
				reading.active=e.dv>=2.99999 and ma>0
				if not reading.active and ma: reading.status="Tensão insuficiente"
			elif e.item=="Lâmpada":
				reading.active=reading.v>=0.6
			results[e.id]=reading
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
	for fixed in ([pos,neg] if pos>=0 else [neg]):
		rows[fixed].fill(0.0)
		rows[fixed][fixed]=1.0
	if pos>=0: rows[pos][n]=SUPPLY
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
