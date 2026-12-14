extends Node3D
const G=preload("res://world/geometry.gd")
var sun=DirectionalLight3D.new()
var sky=Environment.new()
var benches=[]

func _ready():

	var w=WorldEnvironment.new()
	w.environment=sky
	sky.background_mode=Environment.BG_COLOR
	sky.background_color=Color("9cd7ee")
	sky.ambient_light_source=Environment.AMBIENT_SOURCE_COLOR
	sky.ambient_light_color=Color("fff9ec")
	sky.ambient_light_energy=0.74
	add_child(w)
	sun.rotation_degrees=Vector3(-48,-30,0)
	sun.light_energy=0.82
	add_child(sun)
	G.block(self,Vector3(0,-0.17,0),Vector3(74,0.3,66),"72975c")
	G.block(self,Vector3(-3,-0.1,0),Vector3(20,0.2,12),"a09f94")
	for z in [-6,6]:
		for section in [[-9,8],[-1,4],[5,4]]:
			var x=section[0]
			var width=section[1]
			wall(Vector3(x,0,z),Vector3(width,0,0.16),true)
		for x in [-4,2]:
			wall(Vector3(x,0,z),Vector3(2,0,0.16),false,true)
	for x in [-13,-3,7]:
		for z in [-3.5,3.5]:
			wall(Vector3(x,0,z),Vector3(0.16,0,5),x==7)
		wall(Vector3(x,0,0),Vector3(0.16,0,2),false,x==-3)
	for z in [-2,2]:
		wall(Vector3(-9,0,z),Vector3(8,0,0.15))
	G.block(self,Vector3(-3,3.65,0),Vector3(20.6,0.24,12.6),"334749")
	for x in range(-12,7,3):
		G.mesh(self,Vector3(x,3.4,0),Vector3(0.19,0.23,12),"8b5132")
	for x in [0,4.8]:
		for z in [-4.9,4.9]:
			bench(x,z,("Madeira" if x==0 else "Metal") if z<0 else ("Eletrônica" if x==0 else "Soldagem"))
	bench(1,0,"Montagem")
	G.block(self,Vector3(-11,1,-0.8),Vector3(1.4,2,1.1),"215057","Depósito")
	G.block(self,Vector3(-10,0.5,4.9),Vector3(3,1,1),"ebdbb8","Cozinha")
	G.block(self,Vector3(-10,0.27,-4.3),Vector3(2.2,0.54,1.65),"4c8890","Dormir")
	G.block(self,Vector3(-2.45,1,-3),Vector3(0.82,2,2),"28595d","Armário")
	G.block(self,Vector3(12,0.6,17),Vector3(5,1.2,1),"27746c","Loja")
	G.sign3(self,Vector3(12,2,17),"CASA DO VALE   /   MATERIAIS",PI)
	furnish()
	for x in range(-3,8,2): G.mesh(self,Vector3(x,0.001,0),Vector3(0.012,0.002,12),"837f79")
	for z in range(-6,7,2): G.mesh(self,Vector3(2,0.001,z),Vector3(10,0.002,0.012),"837f79")
	for z in [-5.5,5.5]:
		for x in [-2.68,6.55]:
			G.block(self,Vector3(x,0.85,z),Vector3(0.4,1.7,0.38),"24555a","Depósito")
			for j in 3: G.mesh(self,Vector3(x,1.75+j*0.07,z),Vector3(0.53,0.055,0.4),"cf8953")
	var actors=[]
	for row in street.residents.values(): actors.append(row[0])
	preload("res://world/batch.gd").bake(self,actors)

func wall(p,d,window=false,door=false):
	G.block(self,p+Vector3.UP*3.09,d+Vector3.UP*0.9,"e6dfc9")
	if door: return
	G.block(self,p+Vector3.UP*0.61,d+Vector3.UP*1.22,"336364")
	if window:
		for i in [-0.48,0,0.48]:
			G.block(self,p+Vector3(d.x*i,1.93,d.z*i),Vector3(0.17,1.42,0.17),"29464b")
		G.mesh(self,p+Vector3.UP*1.94,d+Vector3.UP*0.055,"29464b")
	else:
		G.block(self,p+Vector3.UP*1.93,d+Vector3.UP*1.42,"e6dfc9")

func bench(x,z,title):
	var n=G.block(self,Vector3(x,0.9,z),Vector3(3.2,0.14,1.35),"cf8953",title)
	benches.append(n)
	for i in [-1.42,1.42]:
		for j in [-0.52,0.52]:
			G.block(self,Vector3(x+i,0.41,z+j),Vector3(0.13,0.82,0.13),"233941",title)
	G.mesh(n,Vector3(0,-0.2,0),Vector3(3.05,0.28,1.23),"265258")
	if z:
		var s=sign(z)
		G.block(self,Vector3(x,2,z+s*0.78),Vector3(3.2,1.23,0.1),"293e46",title)
		G.sign3(self,Vector3(x,2.34,z+s*0.71),title.to_upper(),PI if z>0 else 0)

var street=preload("res://world/neighborhood.gd").new()
var rack=preload("res://tools/models.gd")
func furnish():
	add_child(street)
	for i in benches.size():
		var p=benches[i].position
		if i==4: continue
		var side=sign(p.z)
		for j in 4:
			var title=[["Martelo","Serrote","Furadeira","Chave"],["Esmeril","Martelo de chapa","Arco de serra","Politriz"],["Alicate","Multímetro","Ferro de solda","Trena"],["Soldador","Prensa","Lixadeira","Chave de boca"]][i][j]
			var point=p+Vector3(-1.08+j*0.72,0.89,side*0.54)
			var slot=G.body(self,point,Vector3(0.56,0.55,0.32),title)
			var tool=rack.make(slot,title)
			tool.scale*=1.36
			tool.rotation.y=PI/2
			G.mesh(self,point+Vector3(0,-0.36,0),Vector3(0.64,0.038,0.31),"cf8953")
		for x in [-1.1,0,1.1]:
			G.mesh(self,p+Vector3(x,-0.21,-side*0.63),Vector3(0.25,0.044,0.042),"a6bbc0")
		for x in [-1.42,1.42]: G.mesh(self,p+Vector3(x,1.15,side*0.705),Vector3(0.04,1.06,0.03),"678592")
	for i in range(-2,7,3):
		for z in [-2.2,2.2]:
			G.mesh(self,Vector3(i,3.25,z),Vector3(1.78,0.1,0.38),"213f49")
			G.mesh(self,Vector3(i,3.19,z),Vector3(1.61,0.05,0.27),"fff7d9")
	for z in [-1.37,1.37]:
		for x in range(-1,4):
			G.mesh(self,Vector3(x,0.005,z),Vector3(0.77,0.008,0.042),"edb347")
	for i in 5:
		G.mesh(self,Vector3(-2.0,0.25+i*0.37,-3),Vector3(0.11,0.32,1.87),"406a70")
		G.mesh(self,Vector3(-1.93,0.29+i*0.37,-3),Vector3(0.05,0.05,0.46),"a6bbc0")
	G.sign3(self,Vector3(-1.9,2.28,-3),"ESTOQUE",PI/2,0.004)
	for i in 3:
		G.block(self,Vector3(-7.8,0.35+i*0.62,-1.45),Vector3(3.7,0.08,0.69),"8b5132","Depósito")
		for j in 4:
			G.block(self,Vector3(-9+j*0.82,0.58+i*0.62,-1.45),Vector3(0.72,0.37,0.54),"c88c55" if i!=1 else "477476","Depósito")
	for i in 2:
		G.mesh(self,Vector3(-10.72,0.63,-4.7+i*0.8),Vector3(0.54,0.16,0.63),"f0e6d2")
	G.mesh(self,Vector3(-9.61,0.56,-4.3),Vector3(1.42,0.13,1.67),"376978")
	G.block(self,Vector3(-12,1.07,5.2),Vector3(1.04,2.14,1.18),"d8e6da","Cozinha")
	G.mesh(self,Vector3(-11.8,1.29,4.58),Vector3(0.09,0.64,0.06),"46535a")
	for i in 2: G.mesh(self,Vector3(-10.9+i*0.55,1.016,4.9),Vector3(0.43,0.04,0.43),"24373c","cyl")
	G.block(self,Vector3(-7,0.55,4),Vector3(1.6,0.1,1.36),"cf8953","Cozinha")
	G.block(self,Vector3(-7,0.25,4),Vector3(0.26,0.5,0.26),"8b5132")
	for row in [[-4.65,"QUARTO"],[0,"DEPÓSITO"],[4.7,"COZINHA"]]:
		G.sign3(self,Vector3(-6,2.25,row[0]),row[1],PI/2,0.0037)
	G.sign3(self,Vector3(2,2.95,5.89),"RUA    /    LOJA  ‹",PI,0.004)
	G.sign3(self,Vector3(2,2.95,6.1),"OFICINA   07")
	G.sign3(self,Vector3(-2.9,2.94,0),"CASA",PI/2)
