extends Node3D
const G=preload("res://world/geometry.gd")
var residents={}
var rain=CPUParticles3D.new()
var weather="Sol"

func _ready():

	G.block(self,Vector3(0,0,11.8),Vector3(73,0.06,5.4),"515d64")
	for z in [8.1,15.5]:
		G.block(self,Vector3(0,0.02,z),Vector3(73,0.08,2.1),"c9c5b8")
	for x in range(-35,36,4): G.mesh(self,Vector3(x,0.035,11.8),Vector3(2,0.01,0.085),"f9e9be")
	for x in [-19,-7,4,24]:
		house(x,21,["b96950","ecce95","819fa3","d7a34d"][residents.size()])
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
		G.mesh(self,Vector3(x,0.03,6.5),Vector3(1.89,0.065,0.96),"c7bcab")
	for x in [-10,-6,1,6]:
		G.block(self,Vector3(x,0.24,-9),Vector3(2.7,0.48,1.4),"925433")
		G.mesh(self,Vector3(x,0.5,-9),Vector3(2.45,0.04,1.17),"583c2e")
		for j in 4: G.mesh(self,Vector3(x+j*0.58-0.85,0.65,-9),Vector3(0.47,0.5,0.48),"5e9444","ball")
	G.sign3(self,Vector3(12,2.35,-4.8),"GARAGEM")
	for x in [-12,0,18,-26]:
		G.block(self,Vector3(x,1.8,9),Vector3(0.1,3.6,0.1),"34424b")
		G.mesh(self,Vector3(x,3.63,9),Vector3(0.46,0.46,0.46),"fff1b9","ball")
	for x in [-16,17]:
		for z in range(-19,6,3):
			G.block(self,Vector3(x,0.8,z),Vector3(0.15,1.6,0.15),"925433")
			for h in [0.56,1.2]: G.mesh(self,Vector3(x,h,z+1.5),Vector3(0.12,0.23,3),"cf8953")
	for x in range(-34,35,5):
		tree(x,-22+sin(x)*3)
		tree(x,28)
	for x in [-29,-22,21,28]:
		for z in [-10,-2,5]: tree(x,z)
	for x in [-14,-2,8,17,30]: tree(x,17)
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
	G.block(self,Vector3(x,1,z),Vector3(0.48,2,0.48),"654131")
	for j in 2:
		G.mesh(self,Vector3(x,2.8+j*1.5,z),Vector3(4-j,4,4-j),"326852" if j==0 else "538655","cone")

func house(x,z,color):
	G.block(self,Vector3(x,1.75,z),Vector3(8,3.5,6),color)
	for side in [-1,1]:
		G.mesh(self,Vector3(x+side*2,4.3,z),Vector3(4.9,0.28,6.8),"364956").rotation.z=-side*0.4
		G.mesh(self,Vector3(x+side*2.35,1.75,z-3.04),Vector3(1.8,1.56,0.08),"f3e3be")
		G.mesh(self,Vector3(x+side*2.35,1.75,z-3.1),Vector3(1.54,1.34,0.09),"447685")
	G.mesh(self,Vector3(x,1.2,z-3.06),Vector3(1.2,2.4,0.15),"69402f")
	G.mesh(self,Vector3(x,3.58,z),Vector3(5,1.5,5.98),color)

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
	world.sun.light_energy=light*(0.34 if overcast else 1.02)
	world.sky.ambient_light_energy=0.44+0.29*light
	world.sky.background_color=Color("112538").lerp(Color("abc1ca") if overcast else Color("91cbe7"),light)
	rain.position=player+Vector3.UP*9
	rain.emitting=weather=="Chuva" and (abs(player.z)>6 or player.x>7 or player.x< -13)
	for pair in residents.values():
		pair[0].position.x=pair[1]+(sin(time*0.014+pair[1])*2 if light>0.25 else 0.0)
		pair[0].position.z=15.3+1.8*(1.0-light)
