extends RefCounted
var catalog
var schema

func inventory(values):
	if not values is Dictionary: return false
	for id in values:
		if not catalog.items.has(id) or not values[id] is int or values[id]<0: return false
	return true

func part(p):
	if not p is Dictionary or not catalog.items.has(p.get("item")): return false
	if not p.get("size") is Vector3 or not p.get("rot") is Basis or not p.get("pos") is Vector3: return false
	if not p.pos.is_finite() or not p.size.is_finite() or not p.rot.is_finite(): return false
	if p.size[p.size.min_axis_index()]<=0 or p.size.length()>6 or p.pos.length()>100: return false
	if abs(p.rot.determinant()-1.0)>0.01: return false
	for k in ["cost","kg","labor","heat","quality","holes"]:
		if not p.get(k) is float and not p.get(k) is int: return false
		if not is_finite(p[k]) or p[k]<0: return false
	if not p.holes is int or p.holes>5 or not p.quality is int: return false
	if not p.get("paint","") is String or not p.get("on",false) is bool: return false
	for field in ["setting","voltage","pulse"]:
		if not p.has(field): continue
		var limit=6.0 if field=="voltage" else 1.0
		if typeof(p[field]) not in [TYPE_FLOAT,TYPE_INT] or not is_finite(p[field]) or p[field]<0 or p[field]>limit: return false
	if p.has("paint") and not p.paint.is_valid_html_color(): return false
	if catalog.items[p.item].dims==Vector3.ZERO: return false
	return inventory(p.get("used"))

func assembly(parts,links):
	if not parts is Dictionary or not links is Array: return false
	for key in parts:
		if not key is int or key<=0 or not part(parts[key]): return false
	for link in links:
		if not link is Dictionary or not link.get("type") is String: return false
		if not parts.has(link.get("a")) or not parts.has(link.get("b")) or link.a==link.b: return false
		if not inventory(link.get("used")) or not link.get("cost") is int or link.cost<0: return false
		if link.type=="Fio":
			for key in [link.a,link.b]:
				if catalog.items[parts[key].item].kind!="Elétrica": return false
		if link.type=="Fio" and (not link.get("pa") in [0,1] or not link.get("pb") in [0,1]): return false
	return true

func valid(d):
	if not d is Dictionary: return false
	for k in schema:
		if not d.has(k) or typeof(d[k])!=typeof(schema[k]): return false
		if d[k] is float and not is_finite(d[k]): return false
	if d.radius<54 or d.radius>105 or d.sens<0.0009 or d.sens>0.0091: return false
	if not d.color.is_valid_html_color(): return false
	if d.version!=1 or not d.pos.is_finite() or d.pos.length()>100 or d.cash<0 or d.next<1: return false
	if d.hp<0 or d.hp>100 or d.food<0 or d.food>100 or d.clock<0: return false
	if not inventory(d.bag) or not inventory(d.storage) or not inventory(d.wear): return false
	if d.tool and (not catalog.items.has(d.tool) or catalog.items[d.tool].kind!="Ferramentas"): return false
	for id in d.gear:
		if not catalog.items.has(id) or catalog.items[id].kind!="Proteção": return false
	if not assembly(d.parts,d.links): return false
	for key in d.parts:
		if key>=d.next: return false
	if not d.get("offcuts",[]) is Array or not d.get("view",false) is bool: return false
	for p in d.get("offcuts",[]):
		if not part(p): return false
	for title in d.plans:
		var plan=d.plans[title]
		if not title is String or not plan is Dictionary or not inventory(plan.get("needs")): return false
		if not assembly(plan.get("parts"),plan.get("links")) or not plan.parts.has(plan.get("first")): return false
		var needs={}
		for piece in plan.parts.values():
			needs[piece.item]=needs.get(piece.item,0)+1
			for k in piece.used: needs[k]=needs.get(k,0)+piece.used[k]
		for link in plan.links:
			for k in link.used: needs[k]=needs.get(k,0)+link.used[k]
		if needs!=plan.needs: return false
	return true
