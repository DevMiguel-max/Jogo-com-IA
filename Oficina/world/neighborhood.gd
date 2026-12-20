extends Node3D
const G=preload("res://world/geometry.gd")
const P=preload("res://world/props.gd")
var residents={}
var rain=CPUParticles3D.new()
var weather="Sol"

func _ready():

	G.block(self,Vector3(0,0,11.8),Vector3(166,0.06,5.4),"515d64")
	for z in [8.1,15.5]:
		G.block(self,Vector3(0,0.02,z),Vector3(166,0.08,2.1),"c9c5b8")
	for x in range(-79,80,4): G.mesh(self,Vector3(x,0.035,11.8),Vector3(2,0.01,0.085),"f9e9be")
	for x in [-19,-7,4,24]:
		house(x,21.5,["a","c","h","j"][residents.size()])
		person(x,["Lia","Caio","Nina","Rui"][residents.size()])
	for x in [9,15]:
		for z in [17,22]:
			G.block(self,Vector3(x,1.7,z),Vector3(0.22,3.4,0.22),"28575a","Loja")
		G.block(self,Vector3(x,1.2,20),Vector3(0.2,2.4,4.2),"e4bf7c","Loja")
	G.block(self,Vector3(12,1.6,22),Vector3(6,3.2,0.3),"28575a","Loja")
	G.block(self,Vector3(12,3.3,19),Vector3(7,0.35,7),"e89535","Loja")
	for i in 10: G.mesh(self,Vector3(9.3+i*0.6,2.95,15.52),Vector3(0.6,0.4,0.1),"fff4d8" if i%2 else "cc532c")
	G.block(self,Vector3(12,1.95,17.2),Vector3(5.1,0.65,0.13),"203b41","Loja")
	for x in [9,15]: G.block(self,Vector3(x,1.55,-1),Vector3(0.2,3.1,8),"9caaad")
	G.block(self,Vector3(12,1.55,-5),Vector3(6,3.1,0.2),"637779")
	G.block(self,Vector3(12,3.2,-1),Vector3(6.4,0.25,8.5),"334749")
	G.block(self,Vector3(12,0,-1),Vector3(6,0.05,8),"9a958d")
	for x in [10,14]:
		for z in [-3.4,-2.55]:
			G.block(self,Vector3(x,0.46,z),Vector3(1.32,0.92,0.76),"275860","Depósito")
			G.mesh(self,Vector3(x,0.94,z),Vector3(1.38,0.07,0.84),"cf8953")
	for x in [-4,2]:
		P.model(self,"bairro/path-stones-long",Vector3(x,-0.017,6.54),PI/2,4.6)
		P.model(self,"bairro/path-stones-long",Vector3(x,-0.017,-6.98),0,5)
	for x in [8.58,15.5]:
		P.item(self,"bairro/planter",Vector3(x,0.065,16.1),Vector3(1.12,0.49,0.84),"",0,2.8)
		P.model(self,"bairro/plant_bushLarge",Vector3(x,0.49,16.1),0,2.9)
	for x in [10,14]:
		P.item(self,"bairro/construction-cone",Vector3(x,-0.017,4.2),Vector3(0.38,0.54,0.38),"",0,5.9)
	P.item(self,"bairro/road-sign-stop",Vector3(-7.8,0.065,8.8),Vector3(0.15,2.45,0.15),"",0,5.0)
	for x in [-10,-6,1,6]:
		G.block(self,Vector3(x,0.24,-9),Vector3(2.7,0.48,1.4),"925433")
		G.mesh(self,Vector3(x,0.5,-9),Vector3(2.45,0.04,1.17),"583c2e")
		for j in 4:
			P.model(self,"bairro/plant_bushLarge",Vector3(x+j*0.58-0.85,0.50,-9.16),j,1.9)
			P.model(self,"bairro/flower_redB" if j%2 else "bairro/flower_yellowA",Vector3(x+j*0.58-0.85,0.50,-8.71),j,1.75)
	G.sign3(self,Vector3(12,2.35,-4.8),"GARAGEM")
	for x in [-12,0,18,-26]:
		P.model(self,"bairro/light-curved",Vector3(x,0.063,9),PI,6.4)
		G.body(self,Vector3(x,2.04,8.94),Vector3(0.19,4.07,0.2))
	for x in [-16,17]:
		G.body(self,Vector3(x,0.8,-6.5),Vector3(0.27,1.64,24))
		for z in range(-17,7,3):
			P.model(self,"bairro/fence",Vector3(x,-0.02,z),PI/2,6.32)
	# Continuação visual da rua e vegetação no horizonte.
	for i in 12:
		var a=i*TAU/12.0
		G.mesh(self,Vector3(cos(a)*60,-5,sin(a)*60),Vector3(45,20+sin(a*3)*6,45),"61826b","ball")
	for x in range(-34,35,5):
		tree(x,-22+sin(x)*3)
		tree(x,28)
	for x in [-29,-22,21,28]:
		for z in [-10,-2,5]: tree(x,z)
	for x in [-14,-2,17,30]: tree(x,17)
	for x in [-36,36]: G.body(self,Vector3(x,3,0),Vector3(1,6,66))
	for z in [-32,32]: G.body(self,Vector3(0,3,z),Vector3(74,6,1))
	rain.amount=360
	rain.lifetime=1.3
	rain.emission_shape=CPUParticles3D.EMISSION_SHAPE_BOX
	rain.emission_box_extents=Vector3(10,0.2,10)
	rain.direction=Vector3.DOWN
	rain.spread=6
	rain.initial_velocity_min=6
	rain.initial_velocity_max=9
	rain.gravity=Vector3(0,-3,0)
	rain.mesh=BoxMesh.new()
	rain.mesh.size=Vector3(0.012,0.23,0.012)
	rain.mesh.material=G.paint("afccde")
	rain.emitting=false
	add_child(rain)

func tree(x,z):
	var variant=posmod(int(x*7+z*3),3)
	var model_name=["tree_oak","tree_pineRoundC","tree_default"][variant]
	G.body(self,Vector3(x,0.96,z),Vector3(0.43,1.97,0.43))
	P.model(self,"bairro/"+model_name,Vector3(x,-0.02,z),x,[4.3,4.6,3.1][variant])
	P.shade(self,Vector3(x,-0.02,z),Vector2(4.3,3.7))

func house(x,z,style):
	P.model(self,"bairro/building-type-"+style,Vector3(x,-0.017,z),0,6.05)
	G.body(self,Vector3(x,2,z),Vector3(7.32,4,5.28))
	P.shade(self,Vector3(x,-0.02,z),Vector2(12.4,8.8))
	for side in [-1,1]:
		P.model(self,"bairro/plant_bushLarge",Vector3(x+side*3.2,-0.017,z-3.32),side,2.6)

func person(x,title):
	var n=G.body(self,Vector3(x,0.93,15),Vector3(0.63,1.78,0.56),title)
	residents[title]=[n,x]
	var c=["b5492b","3a758c","c99029","496643"][residents.size()-1]
	G.mesh(n,Vector3(0,0.17,0),Vector3(0.5,0.68,0.33),c)
	G.mesh(n,Vector3(0,0.68,0),Vector3(0.39,0.43,0.37),"c58458","ball")
	G.mesh(n,Vector3(0,0.83,0),Vector3(0.44,0.19,0.42),"453226","ball")
	for side in [-1,1]:
		G.mesh(n,Vector3(0.14*side,-0.47,0),Vector3(0.21,0.75,0.24),"233c4a")
		G.mesh(n,Vector3(0.335*side,0.12,0),Vector3(0.16,0.61,0.2),c)
		G.mesh(n,Vector3(0.077*side,0.69,-0.17),Vector3(0.04,0.047,0.04),"35231c")
	G.sign3(n,Vector3(0,1.2,0),title,PI)

func tick(time,player,world):
	var day=fposmod(time,1440.0)
	var light=clampf(sin((day-360.0)*TAU/1440.0)*1.35,0,1)
	weather=["Sol","Nuvens","Chuva","Sol"][int(time/240)%4] if time>=720 else "Sol"
	var overcast=weather!="Sol"
	world.light_level(light)
	world.sun.rotation_degrees=Vector3(-12-54*light,(day-720)*0.21,0)
	world.sun.light_color=Color("ffc281").lerp(Color("fffaf2"),light)
	world.sun.light_energy=light*(0.34 if overcast else 0.85)
	world.sky.ambient_light_energy=0.42+0.26*light
	var sky=world.atmosphere
	sky.sky_top_color=Color("0a1629").lerp(Color("839da9") if overcast else Color("3a8cca"),light)
	sky.sky_horizon_color=Color("293d50").lerp(Color("cad4d5") if overcast else Color("d9f4f8"),light)
	sky.ground_horizon_color=sky.sky_horizon_color
	rain.position=player+Vector3.UP*9
	var sheltered=abs(player.z)<=6.3 and player.x>=-13.3 and player.x<=7.3
	sheltered=sheltered or (abs(player.x-12)<3.2 and abs(player.z+1)<4.23)
	sheltered=sheltered or (abs(player.x-12)<3.5 and abs(player.z-19)<3.5)
	rain.emitting=weather=="Chuva" and not sheltered
	for pair in residents.values():
		pair[0].position.x=pair[1]+(sin(time*0.014+pair[1])*2 if light>0.25 else 0.0)
		pair[0].position.z=15.3+1.8*(1.0-light)
