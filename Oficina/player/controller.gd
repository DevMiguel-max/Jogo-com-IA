extends CharacterBody3D
const G=preload("res://world/geometry.gd")
var pivot=Node3D.new()
var camera=Camera3D.new()
var avatar=Node3D.new()
var third=false
var move=Vector2.ZERO
var jump=false
var impact=0.0
var stride=0.0
var legs=[]

func _ready():
	collision_mask=3
	var c=CollisionShape3D.new()
	c.shape=CapsuleShape3D.new()
	c.shape.height=1.78
	c.shape.radius=0.32
	c.position.y=0.89
	add_child(c)
	add_child(pivot)
	pivot.position.y=1.62
	pivot.add_child(camera)
	camera.near=0.035
	camera.far=90
	camera.fov=70
	add_child(avatar)
	G.mesh(avatar,Vector3(0,1.07,0),Vector3(0.49,0.68,0.32),"c48232")
	G.mesh(avatar,Vector3(0,1.56,0),Vector3(0.35,0.39,0.35),"b57c58","ball")
	G.mesh(avatar,Vector3(0,1.71,0),Vector3(0.4,0.16,0.42),"203239","cyl")
	for s in [-1,1]:
		legs.append(G.mesh(avatar,Vector3(s*0.13,0.39,0),Vector3(0.21,0.77,0.25),"273b47"))
		G.mesh(avatar,Vector3(s*0.33,1.05,0),Vector3(0.15,0.65,0.21),"915e32")
	avatar.hide()

func look(delta,sens):
	rotation.y-=delta.x*sens
	pivot.rotation.x=clampf(pivot.rotation.x-delta.y*sens,-1.48,1.4)

func step(dt,speed):
	var keys=Vector2(int(Input.is_key_pressed(KEY_D))-int(Input.is_key_pressed(KEY_A)),int(Input.is_key_pressed(KEY_S))-int(Input.is_key_pressed(KEY_W)))
	var v=(move+keys).limit_length()
	var dir=basis*Vector3(v.x,0,v.y)*speed
	velocity.x=dir.x
	velocity.z=dir.z
	velocity.y=5.3 if jump and is_on_floor() else velocity.y-15*dt
	jump=false
	var fall=-velocity.y
	move_and_slide()
	impact=fall if is_on_floor() else 0
	stride+=dt*v.length()*10
	legs[0].rotation.x=sin(stride)*v.length()*0.52
	legs[1].rotation.x=-legs[0].rotation.x
	avatar.visible=third
	camera.position=Vector3.ZERO
	if third:
		var direction=pivot.global_basis*Vector3(0.68,0.45,2.25)
		var hit=ray(pivot.global_position,direction,3)
		var limit=1.0
		if hit: limit=maxf(0,(hit.position.distance_to(pivot.global_position)-0.2)/direction.length())
		camera.position=Vector3(0.68,0.45,2.25)*limit
		avatar.visible=limit>0.4

func ray(start,delta,mask=3,omit=[]):
	var q=PhysicsRayQueryParameters3D.create(start,start+delta,mask)
	q.exclude=[get_rid()]+omit
	return get_world_3d().direct_space_state.intersect_ray(q)

func aim(pixel,omit=[]):
	var start=camera.project_ray_origin(pixel)
	var result=ray(start,camera.project_ray_normal(pixel)*(5.4 if third else 3.15),3,omit)
	if result and result.position.distance_to(pivot.global_position)>3.15: return {}
	return result

# Móveis novos podem ocupar a posição gravada numa versão anterior.
func recover_position():
	var query=PhysicsShapeQueryParameters3D.new()
	var capsule=CapsuleShape3D.new()
	capsule.height=1.76
	capsule.radius=0.318
	query.shape=capsule
	query.exclude=[get_rid()]
	query.collision_mask=collision_mask
	var space=get_world_3d().direct_space_state
	for origin in [position,Vector3(1,0.1,2.1)]:
		for ring in 9:
			for i in (1 if ring==0 else 12):
				var angle=i*TAU/12
				var point=origin+Vector3(cos(angle),0,sin(angle))*ring*0.38
				if absf(point.x)>35.1 or absf(point.z)>31.1 or point.y< -0.1 or point.y>6: continue
				query.transform=Transform3D(Basis.IDENTITY,point+Vector3.UP*0.89)
				if space.intersect_shape(query,1).is_empty():
					position=point
					velocity=Vector3.ZERO
					return
