extends Node3D
const G=preload("res://world/geometry.gd")
const Profiles=preload("res://construction/profiles.gd")
var game
var s
var catalog=preload("res://materials/catalog.gd").new()
var nodes={}
var ghost
var pending={}
var can_place=false
var grid=0.05
var snap=true
var offset=Vector3.ZERO
var cursor=Vector2.ZERO
var mark=0
var examples={}
var angle=90
var selected=0
var circuits={}
var wires=Node3D.new()

func _ready():
	game=get_parent()
	market.w=self
	examples=preload("res://construction/patterns.gd").new().examples(self)
	add_child(wires)

func init_state(data):
	data.merge({"bag":catalog.starter(),"storage":{"Tábua":8,"Bateria":3},"parts":{},"links":[],"next":1,"tool":"Trena","wear":{},"gear":[],"radius":76.0,"clock":510.0,"music":true,"shadow":false,"jobs":[],"intro":false,"plans":{},"color":"227d88"})

func restore(data):
	pin=[]
	cancel()
	mark=0
	selected=0
	s=data
	rebuild()

func clear_node(n):
	n.get_parent().remove_child(n)
	n.queue_free()

func cool(id):
	var body=nodes[id]
	for child in body.get_children():
		if child is MeshInstance3D: clear_node(child)
	visual(body,s.parts[id])

func rebuild():
	game.ui.lab.stop()
	game.target={}
	game.action=""
	if pending: cancel()
	if not s.parts.has(mark): mark=0
	if pin and not s.parts.has(pin[0]): pin=[]
	rotors.clear()
	motors.clear()
	buzzers.clear()
	pulses.clear()
	step_time=0
	circuits=circuit.evaluate(s)
	for n in nodes.values(): clear_node(n)
	nodes.clear()
	for id in s.parts:
		var p=s.parts[id]
		var body=G.body(self,p.pos,p.size,p.item,2)
		body.basis=p.rot
		body.set_meta("id",id)
		nodes[id]=body
		visual(body,p)
		if catalog.items[p.item].kind=="Elétrica": electronics(body,p,id)
	draw_links()
	sync_outputs(false)

func visual(n,p):
	var item=catalog.items[p.item]
	var color=p.get("paint",item.color)
	if p.get("liso",false): color=Color(color).lightened(0.15)
	if p.get("polido",false) and not p.has("paint"): color="d4e4ed"
	if p.heat>45: color="eb632c"
	var d=p.size
	if item.kind=="Madeira" and not p.has("paint"):
		for end in [-1,1]: G.mesh(n,Vector3(end*d.x*0.5,0,0),Vector3(0.002,d.y,d.z),"c99260")
	if p.item=="Banco":
		for x in [-0.18,0.18]:
			for z in [-0.11,0.11]: G.mesh(n,Vector3(x,-0.04, z),Vector3(0.05,0.05,0.05),"693e27")
	if item.shape=="rod":
		Profiles.pipe(n,d,color)
	else: G.mesh(n,Vector3.ZERO,d,color,item.shape)
	if item.kind=="Consertos": catalog.REPAIRS.visual(n,p)
	if p.item=="Engrenagem":
		for j in 12:
			var angle_j=j*TAU/12.0
			G.mesh(n,Vector3(0.09,0,0).rotated(Vector3.UP,angle_j),Vector3(0.03,0.072,0.027),"65767b").rotation.y=angle_j
	if p.item in ["Dobradiça","Rolamento","Polia","Engrenagem"]:
		G.mesh(n,Vector3(0,0.048,0),Vector3(0.058,0.018,0.058),"293b41","cyl")
	if p.item=="Dobradiça":
		G.mesh(n,Vector3(0,0.04,0),Vector3(0.19,0.018,0.058),"dbb96b")
	if item.kind=="Madeira" and not p.has("paint"):
		for i in [-0.3,0.15,0.34]:
			G.mesh(n,Vector3(i*0.1,d.y/2,d.z*i),Vector3(d.x*0.6,0.001,0.003),Color(color).darkened(0.16))
	if p.get("holes",0):
		for i in p.holes:
			G.mesh(n,Vector3((i-2)*d.x/6,d.y/2,0),Vector3(0.026,0.003,0.026),"251f1c","cyl")

func transfer(item,count,from,to):
	if count<1 or from.get(item,0)<count: return false
	if from==s.bag and (item==s.tool or item in s.gear) and from[item]==count: return false
	from[item]-=count
	to[item]=to.get(item,0)+count
	return true

func buy(item,count):
	var price=catalog.items[item].price*count
	if count<1 or s.cash<price: return false
	s.cash-=price
	s.bag[item]=s.bag.get(item,0)+count
	return true

func group(id):
	if not s.parts.has(id): return []
	var result=[id]
	var i=0
	while i<result.size():
		for link in s.links:
			if link.a==result[i] and not result.has(link.b): result.append(link.b)
			if link.b==result[i] and not result.has(link.a): result.append(link.a)
		i+=1
	return result

func new_part(item):
	var spec=catalog.items[item]
	var part={"item":item,"pos":Vector3.ZERO,"size":spec.dims,"rot":Basis.IDENTITY,"cost":float(spec.price),"kg":spec.kg,"used":{},"labor":0.0,"quality":0,"heat":0.0,"holes":0}
	if item in ["LDR","Reostato"]: part.setting=0.5
	if item=="Capacitor": part.voltage=0.0
	if item=="Botão": part.pulse=0.0
	return part

func begin(item,id=0,stored=-1):
	game.ui.lab.leave_view()
	cancel()
	if not id and stored<0 and (s.bag.get(item,0)<1 or catalog.items[item].dims==Vector3.ZERO): return false
	var piece=s.parts[id].duplicate(true) if id else new_part(item)
	var ids=group(id)
	if stored>=0: piece=s.offcuts[stored].duplicate(true)
	pending={"id":id,"p":piece,"ids":ids,"skip":[]}
	pending.stored=stored
	pending.members=[]
	ghost=Node3D.new()
	add_child(ghost)
	visual(ghost,piece)
	if catalog.items[piece.item].kind=="Elétrica": Models.build(ghost,piece,{})
	for wire in wires.get_children():
		if wire.get_meta("start",0) in ids: wire.hide()
	for other in ids:
		pending.skip.append(nodes[other].get_rid())
		nodes[other].hide()
		if id==other: continue
		var sub=Node3D.new()
		ghost.add_child(sub)
		sub.transform=nodes[id].transform.affine_inverse()*nodes[other].transform
		visual(sub,s.parts[other])
		if catalog.items[s.parts[other].item].kind=="Elétrica": Models.build(sub,s.parts[other],{})
		pending.members.append({"local":sub.transform,"size":s.parts[other].size})
	cursor=game.get_viewport().get_visible_rect().size*0.5
	offset=Vector3.ZERO
	game.ui.close()
	game.ui.placement(true)
	update_preview()
	return true

func cancel():
	if ghost: clear_node(ghost)
	ghost=null
	pending={}
	can_place=false
	for n in nodes.values(): n.show()
	for wire in wires.get_children(): wire.show()
	if game: game.ui.placement(false)

func turn(i,amount):
	if pending:
		pending.p.rot=pending.p.rot.rotated([Vector3.RIGHT,Vector3.UP,Vector3.BACK][i],deg_to_rad(amount)).orthonormalized()

func update_preview():
	var hit=game.player.aim(cursor,pending.skip)
	can_place=false
	ghost.visible=not hit.is_empty()
	if not hit: return
	var p=pending.p
	var point=hit.position
	var normal=hit.normal
	var ref_id=hit.collider.get_meta("id",0)
	if ref_id and snap:
		var ref=s.parts[ref_id]
		var local=ref.rot.inverse()*(point-ref.pos)
		for i in 3:
			if abs(local[i])<ref.size[i]*0.26: local[i]=0
		point=ref.pos+ref.rot*local
	elif grid>0:
		var on_grid=point.snapped(Vector3.ONE*grid)
		point=on_grid+normal*normal.dot(point-on_grid)
	# Apoia o ponto mais baixo de todo o conjunto na face atingida.
	var distance=(p.rot.inverse()*normal).abs().dot(p.size)*0.5
	for member in pending.members:
		var rel=Transform3D(p.rot,Vector3.ZERO)*member.local
		var extent=(rel.basis.inverse()*normal).abs().dot(member.size)*0.5
		distance=maxf(distance,extent-rel.origin.dot(normal))
	p.pos=point+normal*(distance+0.002)+offset
	ghost.transform=Transform3D(p.rot,p.pos)
	can_place=free_at(ghost.transform,p.size)
	for member in pending.members:
		if not can_place: break
		can_place=free_at(ghost.transform*member.local,member.size)
	shade_preview()
	game.ui.hint.text=("%s  •  %s  •  %s" % [p.item,"Encaixar" if can_place else "Ocupado", "livre" if not grid else "%d cm" % (grid*100)])

func free_at(t,size,omit=null):
	var query=PhysicsShapeQueryParameters3D.new()
	var shape=BoxShape3D.new()
	shape.size=size*0.985
	query.shape=shape
	query.transform=t
	query.exclude=pending.skip if omit==null else omit
	return get_world_3d().direct_space_state.intersect_shape(query,1).is_empty()

func place():
	if not pending: return false
	update_preview()
	if not can_place:
		game.ui.toast("Mire numa superfície livre ao alcance")
		return false
	var p=pending.p
	if pending.has("plan"):
		if not instantiate_plan(pending.plan): return false
	elif pending.id:
		var change=ghost.transform*nodes[pending.id].transform.affine_inverse()
		for id in pending.ids:
			var t=change*nodes[id].transform
			s.parts[id].pos=t.origin
			s.parts[id].rot=t.basis.orthonormalized()
		selected=pending.id
	else:
		if pending.stored>=0:
			s.offcuts.remove_at(pending.stored)
		else:
			if s.bag[p.item]<1: return false
			s.bag[p.item]-=1
		selected=s.next
		s.parts[selected]=p
		s.next+=1
	var demo=pending.has("plan") and catalog.items[p.item].kind=="Elétrica"
	cancel()
	rebuild()
	if demo: game.ui.lab.focus(selected)
	game.sound.play("colocar")
	game.ui.toast("Posicionado • "+p.item)
	return true

func reclaim(id):
	if s.parts.has(id): store_parts([id])

func store_parts(ids):
	detach(ids)
	var modified=0
	for id in ids:
		var p=s.parts[id]
		if p.size!=catalog.items[p.item].dims or p.holes or p.quality:
			s.get_or_add("offcuts",[]).append(p.duplicate(true))
			modified+=1
		else:
			s.bag[p.item]=s.bag.get(p.item,0)+1
		s.parts.erase(id)
	rebuild()
	game.ui.toast("Peças guardadas    •    %d na mochila    /    %d trabalhadas" % [ids.size()-modified,modified])

func detach(ids):
	var keep=[]
	for l in s.links:
		if l.a in ids or l.b in ids:
			for k in l.used: s.bag[k]=s.bag.get(k,0)+l.used[k]
		else: keep.append(l)
	s.links=keep

func unlink(id):
	detach([id])
	rebuild()

var circuit=preload("res://electronics/circuit.gd").new()
var pin=[]
var rotors=[]
const Models=preload("res://electronics/models.gd")
var motors={}
var buzzers=[]
var pulses=[]
var step_time=0.0
func pin_position(p,side):
	return p.pos+p.rot*Vector3(-0.115 if side==0 else 0.115,p.size.y/2+0.028,0)

func electronics(n,p,id):
	var rotor=Models.build(n,p,circuits.get(id,{}))
	if rotor: motors[id]=rotor

# Atualiza só os indicadores, sem destruir os colisores ao carregar um capacitor.
func sync_outputs(refresh=true):
	rotors.clear()
	buzzers.clear()
	pulses.clear()
	for id in nodes:
		var p=s.parts[id]
		if catalog.items[p.item].kind!="Elétrica": continue
		var reading=circuits.get(id,{})
		if refresh: Models.update(nodes[id],p,reading)
		if p.item=="Botão" and p.get("on",false): pulses.append(id)
		if reading.get("active",false):
			if motors.has(id): rotors.append(motors[id])
			if p.item=="Buzzer": buzzers.append(id)

func adjust(id,value):
	var p=s.parts[id]
	if p.item not in ["Reostato","LDR"]: return
	p.setting=clampf(value,0,1)
	circuits=circuit.evaluate(s)
	sync_outputs()

func advance(dt):
	var refresh=false
	for id in pulses:
		var p=s.parts[id]
		p.pulse=maxf(0,p.get("pulse",0.0)-dt)
		if p.pulse<0.00001:
			p.on=false
			p.pulse=0.0
			refresh=true
	if refresh: circuits=circuit.evaluate(s)
	if circuit.charging:
		step_time+=minf(dt,0.25)
		while step_time>=circuit.STEP and circuit.charging:
			step_time-=circuit.STEP
			circuits=circuit.advance(s)
			refresh=true
	else: step_time=0
	if refresh: sync_outputs()

func draw_links():
	for n in wires.get_children(): clear_node(n)
	for link in s.links:
		var a=s.parts[link.a]
		var b=s.parts[link.b]
		if link.type=="Fio":
			var start=pin_position(a,link.pa)
			var end=pin_position(b,link.pb)
			var positive=(a.item=="Bateria" and link.pa==0) or (b.item=="Bateria" and link.pb==0)
			var negative=(a.item=="Bateria" and link.pa==1) or (b.item=="Bateria" and link.pb==1)
			var bend=Vector3.ZERO
			if absf((end-start).dot(a.rot.x))>0.28 and a.rot.y.dot(b.rot.y)>0.9:
				bend=a.rot*Vector3(0,0.135,0.31 if negative else -0.22)
			var lead=Profiles.cable(wires,start,end,"df3722" if positive else ("151c25" if negative else "f39921"),bend)
			lead.set_meta("start",link.a)
		else:
			var center=a.pos+a.rot*((a.rot.inverse()*(b.pos-a.pos)).clamp(-a.size/2,a.size/2))
			G.mesh(wires,center,Vector3(0.052,0.065,0.052),"b68449" if link.type=="Solda" else "384958","cyl").set_meta("start",link.a)

func terminal(id,side):
	if s.tool not in ["Alicate","Ferro de solda"]: return "Equipe o alicate ou o ferro de solda"
	if pin.is_empty() or not s.parts.has(pin[0]):
		pin=[id,side]
		return "Terminal marcado • selecione o outro polo"
	var start=pin[0]
	var pa=pin[1]
	pin=[]
	if id==start: return "Escolha dois componentes distintos"
	for link in s.links:
		if link.type!="Fio": continue
		if [start,pa,id,side] in [[link.a,link.pa,link.b,link.pb],[link.b,link.pb,link.a,link.pa]]: return "Cabo já conectado"
	if pin_position(s.parts[start],pa).distance_to(pin_position(s.parts[id],side))>3: return "Cabo curto • máximo 3 m"
	var materials={"Fio":1}
	if s.tool=="Ferro de solda": materials["Estanho"]=1
	var ops=game.ops
	ops.w=self
	ops.s=s
	if s.wear.get(s.tool,0)>=100: return "Faça manutenção no menu"
	if not ops.consume(materials): return "Confira o estoque de fios e estanho"
	s.links.append({"type":"Fio","a":start,"pa":pa,"b":id,"pb":side,"used":materials,"cost":ops.cost(materials)})
	s.parts[id].labor+=1
	s.wear[s.tool]=s.wear.get(s.tool,0)+1
	if materials.has("Estanho"): s.parts[id].quality=1
	rebuild()
	return status(id)

func status(id):
	for other in group(id):
		if s.parts[other].item=="Bateria":
			var r=circuits[other]
			if r.status.begins_with("Curto") and not "Luvas" in s.gear:
				s.hp=maxf(1,s.hp-4)
			return circuit.reading(other)
	return "Ligação feita • falta alimentação"

func toggle(id):
	var p=s.parts[id]
	if p.item=="Botão":
		p.on=true
		p.pulse=1.0
	elif p.item=="Interruptor": p.on=not p.get("on",false)
	else: return
	circuits=circuit.evaluate(s)
	sync_outputs()
	game.ui.close()
	if not game.ui.lab.selected: game.ui.lab.focus(id)
	game.ui.toast(status(id))

func _process(dt):
	if game.ui.modal or game.exiting or game.arrival or pending: return
	advance(dt)
	for rotor in rotors:
		rotor.rotate_y(13*dt)

var market=preload("res://economy/market.gd").new()

func blueprint(id):
	var ids=group(id)
	var plan={"parts":{},"links":[],"first":id,"needs":{}}
	for key in ids:
		var p=s.parts[key].duplicate(true)
		p.pos-=s.parts[id].pos
		if p.item=="Capacitor": p.voltage=0.0
		if p.item=="Botão":
			p.on=false
			p.pulse=0.0
		p.heat=0.0
		plan.parts[key]=p
		plan.needs[p.item]=plan.needs.get(p.item,0)+1
		for k in p.used: plan.needs[k]=plan.needs.get(k,0)+p.used[k]
		# Um recorte copiado usa uma peça inteira e incorpora a sobra como perda.
		p.cost=float(catalog.items[p.item].price)
		for k in p.used: p.cost+=catalog.items[k].price*p.used[k]
	for link in s.links:
		if link.a in ids:
			plan.links.append(link.duplicate(true))
			for k in link.used: plan.needs[k]=plan.needs.get(k,0)+link.used[k]
	return plan

func save_plan(id):
	var title="%s • %d" % [s.parts[id].item,s.plans.size()+1]
	s.plans[title]=blueprint(id)
	game.ui.close()
	game.ui.toast("Modelo salvo • "+title)

func copy_plan(plan):
	for item in plan.needs:
		if s.bag.get(item,0)<plan.needs[item]:
			game.ui.close()
			game.ui.toast("Falta %s • precisa de %d" % [item,plan.needs[item]])
			return
	if not begin(plan.parts[plan.first].item): return
	pending.plan=plan
	pending.p=plan.parts[plan.first].duplicate(true)
	clear_node(ghost)
	ghost=Node3D.new()
	add_child(ghost)
	for p in plan.parts.values():
		var sub=Node3D.new()
		ghost.add_child(sub)
		sub.transform=Transform3D(plan.parts[plan.first].rot.inverse())*Transform3D(p.rot,p.pos)
		visual(sub,p)
		if catalog.items[p.item].kind=="Elétrica": Models.build(sub,p,{})
		pending.members.append({"local":sub.transform,"size":p.size})
	update_preview()

func instantiate_plan(plan):
	var op=game.ops
	op.w=self
	op.s=s
	if not op.consume(plan.needs): return false
	var mapping={}
	for id in plan.parts:
		var p=plan.parts[id].duplicate(true)
		var t=ghost.transform*Transform3D(plan.parts[plan.first].rot.inverse())*Transform3D(p.rot,p.pos)
		p.pos=t.origin
		p.rot=t.basis
		mapping[id]=s.next
		s.parts[s.next]=p
		s.next+=1
	for saved in plan.links:
		var l=saved.duplicate(true)
		l.a=mapping[l.a]
		l.b=mapping[l.b]
		s.links.append(l)
	selected=mapping[plan.first]
	return true

# Solta o conjunto verticalmente, usando o primeiro apoio sob qualquer membro.
func settle(id):
	var ids=group(id)
	var omit=[]
	for key in ids: omit.append(nodes[key].get_rid())
	var dist=s.parts[id].pos.y+2.0
	for key in ids:
		var query=PhysicsShapeQueryParameters3D.new()
		var shape=BoxShape3D.new()
		shape.size=s.parts[key].size*0.997
		query.shape=shape
		query.transform=nodes[key].transform
		query.exclude=omit
		query.motion=Vector3.DOWN*dist
		var travel=get_world_3d().direct_space_state.cast_motion(query)
		if travel.size()==2: dist*=travel[0]
	if dist>=s.parts[id].pos.y+1.99 or dist<0.003: return
	for key in ids: s.parts[key].pos.y-=maxf(0,dist-0.003)
	rebuild()
	game.sound.play("colocar")

func recover_all(id):
	store_parts(group(id))

func adjust_joint(id):
	var p=s.parts[id]
	var moving=0
	for l in s.links:
		if id in [l.a,l.b] and l.type!="Fio":
			moving=l.b if l.a==id else l.a
	if not moving: return "Una uma peça à articulação"
	var ids=[moving]
	var index=0
	while index<ids.size():
		for link in s.links:
			if id in [link.a,link.b]: continue
			if link.a==ids[index] and not link.b in ids: ids.append(link.b)
			if link.b==ids[index] and not link.a in ids: ids.append(link.a)
		index+=1
	var turn_axis=p.rot.y
	var change=Transform3D(Basis(turn_axis,PI/2),Vector3.ZERO)
	var moved={}
	var skip=[nodes[id].get_rid()]
	for key in ids: skip.append(nodes[key].get_rid())
	for key in ids:
		var t=nodes[key].transform
		t.origin-=p.pos
		t=change*t
		t.origin+=p.pos
		if not free_at(t,s.parts[key].size,skip): return "Giro bloqueado"
		moved[key]=t
	for key in moved:
		s.parts[key].pos=moved[key].origin
		s.parts[key].rot=moved[key].basis.orthonormalized()
	rebuild()
	return "Articulação girada • 90°"

func rotate_step(i):
	turn(i,angle)

var preview_paints={}
func shade_preview():
	if ghost.has_meta("clear") and ghost.get_meta("clear")==can_place: return
	ghost.set_meta("clear",can_place)
	if not preview_paints.has(can_place):
		var material=StandardMaterial3D.new()
		material.albedo_color=Color("43e7bcbb" if can_place else "ef6144cc")
		material.transparency=BaseMaterial3D.TRANSPARENCY_ALPHA
		material.shading_mode=BaseMaterial3D.SHADING_MODE_UNSHADED
		preview_paints[can_place]=material
	for mesh in ghost.find_children("*","MeshInstance3D",true,false):
		mesh.material_override=preview_paints[can_place]
