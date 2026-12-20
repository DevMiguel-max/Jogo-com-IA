extends RefCounted
var w
var s
var changed=false
const JOIN={
	"Chave":["Parafuso",{"Parafuso":1},["Madeira","Metal","Oficina","Ferragens","Elétrica"]],
	"Martelo":["Prego",{"Prego":1},["Madeira"]],
	"Chave de boca":["Porca",{"Parafuso":1,"Porca":1,"Arruela":1},["Metal","Ferragens"]],
	"Prensa":["Cola",{"Cola":1},["Madeira","Oficina"]],
	"Soldador":["Solda",{"Eletrodo":1},["Metal","Ferragens"]]
}
# Largura do sulco removido pela lâmina em metros.
const KERF={"Serrote":0.002,"Serra elétrica":0.003,"Arco de serra":0.001,"Cortadora":0.002,"Estilete":0.0}
const HARD={"Aço":3,"Inox":4,"Ferro":3,"Barra":2,"Alumínio":1,"Cobre":1}

func consume(materials):
	for k in materials:
		if s.bag.get(k,0)<materials[k]: return false
	for k in materials: s.bag[k]-=materials[k]
	return true

func cost(materials):
	var total=0
	for k in materials: total+=w.catalog.items[k].price*materials[k]
	return total

func nearby(a,b,tolerance):
	# Teste dos 15 eixos de separação das caixas orientadas.
	var axes=[a.rot.x,a.rot.y,a.rot.z,b.rot.x,b.rot.y,b.rot.z]
	for i in 3:
		for j in range(3,6):
			var n=axes[i].cross(axes[j])
			if n.length_squared()>0.00001: axes.append(n.normalized())
	for axis in axes:
		var extent=((a.rot.inverse()*axis).abs().dot(a.size)+(b.rot.inverse()*axis).abs().dot(b.size))*0.5
		if abs((a.pos-b.pos).dot(axis))>extent+tolerance: return false
	return true

func join_parts(id,tool):
	if not s.parts.has(w.mark) or w.mark==id: return "Marque a primeira peça e mire na segunda"
	if s.parts[w.mark].heat>45 and not "Luvas" in s.gear: return "Peça marcada quente • use luvas"
	var a=s.parts[w.mark]
	var b=s.parts[id]
	var spec=JOIN[tool]
	for p in [a,b]:
		if not w.catalog.items[p.item].kind in spec[2]: return "Materiais incompatíveis com "+tool
	var gap=0.005 if tool in ["Prensa","Soldador"] else 0.012
	if not nearby(a,b,gap): return "Aproxime as faces até %d mm" % roundi(gap*1000)
	for link in s.links:
		if link.type!="Fio" and id in [link.a,link.b] and w.mark in [link.a,link.b]: return "Já estão unidas"
	if tool=="Soldador" and not "Máscara" in s.gear: return mask_warning()
	if not consume(spec[1]): return "Faltam insumos • "+", ".join(spec[1].keys())
	s.links.append({"a":w.mark,"b":id,"type":spec[0],"used":spec[1].duplicate(),"cost":cost(spec[1])})
	if tool=="Soldador":
		a.heat=90.0
		b.heat=90.0
	changed=true
	return "União feita • "+spec[0]

func mask_warning():
	s.hp=maxf(s.hp-3,1)
	return "Proteja os olhos • vista a máscara na mochila"

# Medida nas direções locais da peça selecionada, mesmo após girar o conjunto.
func measure(id):
	var ids=w.group(id)
	var base=s.parts[id]
	var inverse=base.rot.transposed()
	var bounds=AABB(-base.size*0.5,base.size)
	var mass=0.0
	for key in ids:
		var piece=s.parts[key]
		var transform=Transform3D(inverse*piece.rot,inverse*(piece.pos-base.pos))
		bounds=bounds.merge(transform*AABB(-piece.size*0.5,piece.size))
		mass+=piece.kg
	var d=(bounds.size*1000).round()
	var label="Conjunto" if ids.size()>1 else base.item
	return "%s • %d × %d × %d mm • ≈ %.2f kg" % [label,d.x,d.y,d.z,mass]

func cut(id,tool):
	var p=s.parts[id]
	if w.group(id).size()>1: return "Desmonte as uniões antes do corte"
	if p.size.x<0.17: return "Peça curta demais"
	var other=p.duplicate(true)
	var dir=p.rot.x
	# Mantém as extremidades fixas e desconta a serragem só da massa.
	var kerf=KERF[tool]
	var shift=dir*(p.size.x+kerf)*0.25
	p.size.x=(p.size.x-kerf)*0.5
	p.cost*=0.5
	p.kg*=p.size.x/other.size.x
	p.labor*=0.5
	p.holes=mini(p.holes,2)
	other.holes-=p.holes
	other.size=p.size
	other.cost=p.cost
	other.kg=p.kg
	other.labor=p.labor
	p.pos-=shift
	other.pos+=shift
	s.parts[s.next]=other
	s.next+=1
	changed=true
	return "2 × %.1f mm • sulco %.1f mm" % [p.size.x*1000,kerf*1000]

func apply(work,id,tool):
	w=work
	s=w.s
	changed=false
	if not s.parts.has(id): return "Selecione uma peça"
	var p=s.parts[id]
	var kind=w.catalog.items[p.item].kind
	if tool=="Multímetro" and kind=="Elétrica": return w.circuit.reading(id)
	if tool=="Trena": return measure(id)
	if tool=="Multímetro" and p.item=="Rádio": return "6 V • contato íntegro" if p.get("repaired",false) else "0 V • contato partido"
	if tool=="": return "Equipe uma ferramenta"
	if s.bag.get(tool,0)<1: return "Ferramenta indisponível"
	if s.wear.get(tool,0)>=100: return "Faça manutenção no menu"
	if tool=="Soldador" and p.item=="Caixa" and not p.get("repaired",false) and not "Máscara" in s.gear: return mask_warning()
	if p.heat>45 and not "Luvas" in s.gear:
		s.hp=maxf(s.hp-2,1)
		return "Peça quente • use luvas"
	var msg="Ferramenta incompatível"
	var metal=kind=="Metal" or p.item=="Caixa"
	var wood=kind=="Madeira"
	var hard=HARD.get(p.item,2) if metal else 1
	if kind=="Consertos": msg=w.catalog.REPAIRS.repair(self,p,tool)
	elif JOIN.has(tool): msg=join_parts(id,tool)
	elif p.item=="Vidro" and tool in ["Estilete","Furadeira"]: return "Vidro exige ferramenta específica"
	elif (wood and tool in ["Serrote","Serra elétrica"]) or (metal and tool in ["Arco de serra","Cortadora"]) or (kind=="Oficina" and tool=="Estilete"):
		# O esforço aumenta com a seção atravessada. Tubos são ocos.
		var section=p.size.y*p.size.z*(0.25 if p.item=="Tubo" else 1.0)
		hard*=clampi(ceili(section/0.015),1,3)
		msg=cut(id,tool)
		if changed and metal:
			p.heat=maxf(p.heat,38.0)
			s.parts[s.next-1].heat=p.heat
	elif tool=="Furadeira" and (wood or metal or kind=="Oficina"):
		if p.holes>=5: return "Limite de cinco furos"
		p.holes+=1
		changed=true
		msg="Furação • %d / 5" % p.holes
	elif tool=="Lixadeira" and (wood or metal):
		msg=finish(p,"liso",{"Lixa":1},"Superfície lixada")
	elif tool=="Pincel" and (wood or metal or kind=="Oficina"):
		if p.get("paint","")==s.color: return "Cor já aplicada"
		msg=finish(p,"paint",{"Tinta":1},"Pintura concluída",s.color)
	elif metal and tool=="Esmeril":
		msg=finish(p,"rebarba",{},"Rebarbas removidas")
		if changed:
			p.heat=maxf(p.heat,60.0)
			# Remove meio milímetro por aresta.
			p.kg*=(p.size.z-0.001)/p.size.z
			p.size.z-=0.001
	elif metal and tool=="Politriz":
		msg=finish(p,"polido",{},"Metal polido")
	elif metal and tool=="Martelo de chapa":
		if p.size.y*0.95<0.014: return "Espessura mínima"
		if w.group(id).size()>1: return "Separe a chapa antes de conformar"
		# Deformação plástica com volume constante.
		var shape=Vector3(p.size.x,p.size.y*0.95,p.size.z/0.95)
		if not w.free_at(Transform3D(p.rot,p.pos),shape,[w.nodes[id].get_rid()]):
			return "Deixe espaço para alargar a chapa"
		p.size=shape
		p.heat=maxf(p.heat,35.0)
		changed=true
		msg="Chapa conformada • %.1f mm" % (p.size.y*1000)
	if changed:
		s.wear[tool]=mini(100,s.wear.get(tool,0)+hard)
		p.labor+=hard
		if tool in ["Furadeira","Serra elétrica","Estilete"] and not "Óculos" in s.gear: s.hp=maxf(1,s.hp-0.5)
		if metal and tool in ["Soldador","Esmeril","Cortadora","Arco de serra"]:
			for gear in ["Luvas","Avental","Óculos"]:
				if not gear in s.gear and not (gear=="Óculos" and "Máscara" in s.gear): s.hp=maxf(1,s.hp-1)
		w.rebuild()
	return msg

func finish(p,key,materials,msg,value=true):
	if p.get(key)==value: return "Acabamento já aplicado"
	if not consume(materials): return "Falta "+", ".join(materials.keys())
	p.cost+=cost(materials)
	for k in materials: p.used[k]=p.used.get(k,0)+materials[k]
	if not p.has(key): p.quality+=1
	p[key]=value
	changed=true
	return msg
