extends RefCounted
# Agrupa elementos imóveis por material e malha. Colisores continuam independentes.
static func bake(parent,exclude):
	var groups={}
	for n in parent.find_children("*","MeshInstance3D",true,false):
		var moving=false
		for actor in exclude:
			if actor==n or actor.is_ancestor_of(n): moving=true
		if moving or not n.mesh: continue
		var key=[n.material_override,n.mesh.get_class()]
		# Somente instâncias do mesmo modelo podem compartilhar o lote.
		if n.mesh is ArrayMesh: key.append(n.mesh)
		if n.mesh is CylinderMesh: key.append(n.mesh.top_radius)
		if not groups.has(key): groups[key]=[]
		groups[key].append(n)
	for array in groups.values():
		if array.size()<3: continue
		var batch=MultiMeshInstance3D.new()
		var multi=MultiMesh.new()
		multi.transform_format=MultiMesh.TRANSFORM_3D
		multi.mesh=array[0].mesh
		multi.instance_count=array.size()
		batch.multimesh=multi
		batch.material_override=array[0].material_override
		parent.add_child(batch)
		for i in array.size():
			var mesh=array[i]
			multi.set_instance_transform(i,parent.global_transform.affine_inverse()*mesh.global_transform)
			mesh.free()
