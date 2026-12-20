extends Node3D
const G=preload("res://world/geometry.gd")
const Props=preload("res://world/props.gd")
var sun=DirectionalLight3D.new()
var sky=Environment.new()
var atmosphere=ProceduralSkyMaterial.new()
var benches=[]
var slots={}
var fixtures=[]
var bulb=StandardMaterial3D.new()

func install_light(at_point,radius,color):
	var lamp=OmniLight3D.new()
	lamp.position=at_point
	lamp.omni_range=radius
	lamp.omni_attenuation=0.84
	lamp.light_color=Color(color)
	lamp.shadow_enabled=false
	lamp.hide()
	fixtures.append(lamp)
	add_child(lamp)

func light_level(daylight):
	var level=1.0-smoothstep(0.18,0.74,daylight)
	bulb.emission_energy_multiplier=level*1.4
	for lamp in fixtures:
		lamp.visible=level>0.01
		lamp.light_energy=1.55*level

func _ready():

	var w=WorldEnvironment.new()
	w.environment=sky
	sky.background_mode=Environment.BG_SKY
	sky.sky=Sky.new()
	sky.sky.radiance_size=Sky.RADIANCE_SIZE_32
	sky.sky.sky_material=atmosphere
	atmosphere.sky_curve=0.25
	atmosphere.sky_top_color=Color("3a8cca")
	atmosphere.sky_horizon_color=Color("d9f4f8")
	atmosphere.ground_horizon_color=atmosphere.sky_horizon_color
	atmosphere.ground_bottom_color=Color("394f55")
	sky.reflected_light_source=Environment.REFLECTION_SOURCE_DISABLED
	sky.ambient_light_source=Environment.AMBIENT_SOURCE_COLOR
	sky.ambient_light_color=Color("fff9ec")
	sky.ambient_light_energy=0.74
	add_child(w)
	sun.rotation_degrees=Vector3(-48,-30,0)
	sun.light_energy=0.82
	add_child(sun)
	G.block(self,Vector3(0,-0.17,0),Vector3(190,0.3,190),"72975c")
	G.mesh(self,Vector3(-9,0.002,-4),Vector3(7.95,0.004,3.9),"aa8762")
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
	preload("res://world/furniture.gd").new().furnish(self)
	for z in [-3.5,-2.6]:
		Props.item(self,"moveis/bookcaseClosedDoors",Vector3(-2.56,0,z),Vector3(0.8,1.7,0.5),"Armário",PI/2)
	Props.item(self,"ferramentas/tool_cart",Vector3(6.3,0,-0.3),Vector3(1.27,0.96,0.75),"Armário",-PI/2)
	Props.item(self,"ferramentas/metal_tool_chest",Vector3(6.35,0,1.32),Vector3(0.69,0.65,0.41),"Armário",-PI/2)
	Props.item(self,"ferramentas/metal_toolbox",Vector3(6.3,0.967,-0.43),Vector3(0.4,0.31,0.27),"Ferramentas",-1.43)
	Props.item(self,"ferramentas/drill_press_01",Vector3(6.15,0.97,-4.67),Vector3(0.35,0.9,0.59),"Furadeira",-0.32)
	Props.item(self,"ferramentas/bench_vice_01",Vector3(1.28,0.97,-4.44),Vector3(0.2,0.29,0.39),"Prensa",0.51)
	Props.item(self,"moveis/kitchenStoveElectric",Vector3(10.1,0.03,-1.55),Vector3(0.86,0.9,0.9),"Cozinha",PI/2)
	G.block(self,Vector3(12,0.6,17),Vector3(5,1.2,1),"27746c","Loja")
	G.sign3(self,Vector3(12,2,17),"CASA DO VALE   /   MATERIAIS",PI)
	furnish()
	for x in range(-3,8,2): G.mesh(self,Vector3(x,0.001,0),Vector3(0.012,0.002,12),"837f79")
	for z in range(-6,7,2): G.mesh(self,Vector3(2,0.001,z),Vector3(10,0.002,0.012),"837f79")
	for z in [-5.5,5.5]:
		for x in [-2.68,6.55]:
			G.block(self,Vector3(x,0.85,z),Vector3(0.4,1.7,0.38),"24555a","Depósito")
			for j in 3: G.mesh(self,Vector3(x,1.75+j*0.07,z),Vector3(0.53,0.055,0.4),"cf8953")
	var actors=slots.values()
	for row in street.residents.values(): actors.append(row[0])
	preload("res://world/batch.gd").bake(self,actors)

func wall(p,d,window=false,door=false):
	G.block(self,p+Vector3.UP*3.09,d+Vector3.UP*0.9,"e6dfc9")
	if door: return
	G.block(self,p+Vector3.UP*0.61,d+Vector3.UP*1.22,"336364")
	if window:
		var pane=Vector3(0.025,1.42,d.z) if d.x<1 else Vector3(d.x,1.42,0.025)
		G.block(self,p+Vector3.UP*1.93,pane,"94d9e0")
		for i in [-0.48,0,0.48]:
			G.block(self,p+Vector3(d.x*i,1.93,d.z*i),Vector3(0.17,1.42,0.17),"29464b")
		G.mesh(self,p+Vector3.UP*1.94,d+Vector3.UP*0.055,"29464b")
	else:
		G.block(self,p+Vector3.UP*1.93,d+Vector3.UP*1.42,"e6dfc9")

func bench(x,z,title):
	Props.shade(self,Vector3(x,0,z),Vector2(5.1,2.35))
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
	bulb.albedo_color=Color("fff7d9")
	bulb.emission_enabled=true
	bulb.emission=Color("fff2ce")
	install_light(Vector3(1.5,2.95,0),6.6,"fff1d6")
	install_light(Vector3(-8.6,2.8,-4),3.9,"ffdbad")
	install_light(Vector3(-8.6,2.8,4),3.9,"ffebcd")
	install_light(Vector3(2,2.89,6.8),3.9,"ffc27c")
	install_light(Vector3(12,2.81,16.37),4.4,"ffda9e")
	G.mesh(self,Vector3(2,3.19,6.8),Vector3(0.62,0.06,0.18),"fff7d9").material_override=bulb
	for i in benches.size():
		var p=benches[i].position
		if i==4: continue
		var side=sign(p.z)
		for j in 4:
			var title=[["Martelo","Serrote","Furadeira","Chave"],["Alicate","Multímetro","Ferro de solda","Trena"],["Esmeril","Martelo de chapa","Arco de serra","Politriz"],["Soldador","Cortadora","Lixadeira","Chave de boca"]][i][j]
			var point=p+Vector3(-1.08+j*0.72,0.89,side*0.54)
			var slot=G.body(self,point,Vector3(0.56,0.55,0.32),title)
			slots[title]=rack.mount(slot,title,side)
			G.mesh(self,point+Vector3(0,-0.36,0),Vector3(0.64,0.038,0.31),"cf8953")
			G.mesh(self,point+Vector3(0,0.06,0.077*side),Vector3(0.034,0.028,0.18),"a6bbc0")
			G.sign3(self,point+Vector3(0,-0.27,-side*0.09),title,PI if side>0 else 0,0.00132)
		for x in [-1.1,0,1.1]:
			G.mesh(self,p+Vector3(x,-0.21,-side*0.63),Vector3(0.25,0.044,0.042),"a6bbc0")
		for x in [-1.42,1.42]: G.mesh(self,p+Vector3(x,1.15,side*0.705),Vector3(0.04,1.06,0.03),"678592")
	var spare=G.body(self,Vector3(-2.65,1.68,2.4),Vector3(0.24,0.55,0.42),"Chave de boca")
	Props.model(spare,"ferramentas/adjustable_wrench",Vector3.ZERO,0,1.85)
	for i in range(-2,7,3):
		for z in [-2.2,2.2]:
			G.mesh(self,Vector3(i,3.25,z),Vector3(1.78,0.1,0.38),"213f49")
			G.mesh(self,Vector3(i,3.19,z),Vector3(1.61,0.05,0.27),"fff7d9").material_override=bulb
	for z in [-1.37,1.37]:
		for x in range(-1,4):
			G.mesh(self,Vector3(x,0.005,z),Vector3(0.77,0.008,0.042),"edb347")
	G.sign3(self,Vector3(-2.2,2.14,-3),"ESTOQUE",PI/2,0.004)
	for row in [[-4.65,"QUARTO"],[0,"DEPÓSITO"],[4.7,"COZINHA"]]:
		G.sign3(self,Vector3(-6,2.25,row[0]),row[1],PI/2,0.0037)
	G.sign3(self,Vector3(2,2.95,5.89),"RUA    /    LOJA  ‹",PI,0.004)
	G.mesh(self,Vector3(-3,3.53,6.25),Vector3(20.55,0.2,0.16),"ca602d")
	for x in [-4,2]:
		G.mesh(self,Vector3(x,3.29,6.58),Vector3(2.68,0.12,1.24),"22434b")
		G.mesh(self,Vector3(x,3.22,7.18),Vector3(2.68,0.16,0.07),"f5b243")
		G.mesh(self,Vector3(x,2.94,6.1),Vector3(2.31,0.52,0.12),"203b41")
		G.sign3(self,Vector3(x,2.95,6.174),"OFICINA   07" if x==2 else "CASA")
		for side in [-1,1]:
			G.block(self,Vector3(x+side*1.07,1.36,6.16),Vector3(0.14,2.72,0.19),"cf8953")
	for x in [-10.9,-7.1,-1.2,5.3]:
		Props.item(self,"bairro/planter",Vector3(x,-0.017,6.51),Vector3(1.02,0.45,0.77),"",0,2.55)
		Props.model(self,"bairro/plant_bushLarge",Vector3(x,0.42,6.51),0,2.56)
		for side in [-1,1]:
			Props.model(self,"bairro/flower_redB",Vector3(x+side*0.28,0.44,6.74),side,1.8)
	G.sign3(self,Vector3(-2.9,2.94,0),"CASA",PI/2)
