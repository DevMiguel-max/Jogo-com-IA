extends RefCounted
const JOBS={
	"Lia":["Prateleira","Duas peças de madeira unidas, com acabamento.",420],
	"Caio":["Suporte de aço","Duas peças de metal soldadas, com ao menos um furo.",850],
	"Nina":["Luminária","LED aceso com interruptor e resistor.",1250],
	"Rui":["Ventilador","Motor em funcionamento com interruptor.",1050]
}
var w
func quote(id):
	var ids=w.group(id)
	if ids.is_empty(): return {}
	var s=w.s
	var raw=0.0
	var quality=0
	var function=0
	var labor=0.0
	var size=0.0
	var wood=0
	var metal=0
	var weld=false
	var holes=0
	var lit=false
	var motor=false
	var names=[]
	var links=0
	for key in ids:
		var p=s.parts[key]
		names.append(p.item)
		raw+=p.cost
		size+=p.size.length()
		var kind=w.catalog.items[p.item].kind
		if kind=="Madeira": wood+=1
		if kind=="Metal": metal+=1
		quality+=p.quality*15
		if p.get("repaired",false): function+=145
		holes+=p.holes
		labor+=p.labor
		if w.circuits.has(key) and w.circuits[key].ma>0:
			if p.item=="Motor":
				function+=125
				motor=true
			elif p.item=="LED":
				function+=70
				lit=true
			else: function+=8
	for link in s.links:
		if link.a in ids:
			raw+=link.cost
			links+=1
			if link.type=="Solda": weld=true
	if not links and not quality and not labor and not holes and s.parts[id].size==w.catalog.items[s.parts[id].item].dims:
		return {}
	var complexity=roundi(size*3)+links*18+ids.size()*3+holes*2
	var craft=ceili(labor*3)
	var base=ceili(raw*2.5)
	var service=""
	for name_npc in s.jobs:
		match name_npc:
			"Lia":
				if wood>=2 and quality>0: service=name_npc
			"Caio":
				if metal>=2 and weld and holes: service=name_npc
			"Nina":
				if lit and "Interruptor" in names and "Resistor" in names: service=name_npc
			"Rui":
				if motor and "Interruptor" in names: service=name_npc
		if service: break
	var extra=JOBS[service][2] if service else 0
	var total=base+complexity+quality+function+craft+extra
	return {"cost":raw,"base":base,"complexity":complexity,"quality":quality,"function":function,"craft":craft,"total":total,"profit":total-raw,"service":service,"extra":extra,"count":ids.size()}

func sell(id,expected):
	var q=quote(id)
	if q.is_empty() or q!=expected or q.total<ceil(q.cost*2.5): return false
	var s=w.s
	var ids=w.group(id)
	for link in s.links.duplicate():
		if link.a in ids: s.links.erase(link)
	for key in ids: s.parts.erase(key)
	s.cash+=q.total
	if q.service: s.jobs.erase(q.service)
	w.mark=0
	w.pin=[]
	w.rebuild()
	return true
