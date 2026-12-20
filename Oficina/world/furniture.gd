extends RefCounted
const Props=preload("res://world/props.gd")
const G=preload("res://world/geometry.gd")
var home
func put(id,x,y,z,box,action="",yaw=0.0,factor=1.0):
	return Props.item(home,"moveis/"+id,Vector3(x,y,z),box,action,yaw,factor)
func decor(id,x,y,z,yaw=0.0,factor=1.0):
	return Props.model(home,"moveis/"+id,Vector3(x,y,z),yaw,factor)
func furnish(host):
	home=host
	bedroom()
	kitchen()
	storage()
	bathroom()
	for x in [-11,-7]:
		for z in [-4.0,0.0,4.0]:
			decor("lampSquareCeiling",x,2.76,z,0,1.22)

func bedroom():
	put("bedDouble",-11.57,0,-4.0,Vector3(1.91,0.75,2.25),"Dormir",PI/2)
	for z in [-5.43,-2.57]:
		put("cabinetBedDrawer",-12.5,0,z,Vector3(0.53,0.53,0.43),"Depósito",PI/2)
		decor("lampRoundTable",-12.5,0.53,z,PI/2,0.8)
	decor("rugRectangle",-8.65,0.004,-4.1)
	put("desk",-8.35,0,-5.4,Vector3(1.47,0.77,0.79),"Modelos")
	put("computerScreen",-8.35,0.77,-5.57,Vector3(0.78,0.59,0.20),"Modelos")
	decor("computerKeyboard",-8.39,0.77,-5.23)
	decor("computerMouse",-7.96,0.77,-5.24)
	put("chair",-8.3,0,-4.68,Vector3(0.42,0.9,0.4),"Modelos",PI+0.17)
	put("sideTableDrawers",-8.36,0,-2.38,Vector3(1.06,0.77,0.45),"Depósito",PI)
	decor("radio",-8.53,0.77,-2.4,PI)
	decor("books",-7.99,0.77,-2.4,PI)
	put("loungeSofa",-6.05,0,-5.43,Vector3(1.96,0.88,0.82),"Dormir")
	put("pottedPlant",-4.81,0,-5.48,Vector3(0.38,0.85,0.4))

func kitchen():
	put("kitchenFridge",-12.23,0,5.42,Vector3(0.86,1.84,0.6),"Cozinha",PI)
	for i in 4:
		var x=-11.34+i*0.86
		var key=["kitchenCabinet","kitchenStove","kitchenSink","kitchenCabinet"][i]
		put(key,x,0,5.38,Vector3(0.858,0.91,0.9),"Cozinha",PI)
		if i!=1: put("kitchenCabinetUpper",x,1.61,5.64,Vector3(0.86,0.78,0.44),"Cozinha",PI)
	put("kitchenMicrowave",-11.35,0.902,5.48,Vector3(0.58,0.36,0.46),"Cozinha",PI)
	put("kitchenCoffeeMachine",-8.72,0.902,5.44,Vector3(0.38,0.36,0.48),"Cozinha",PI)
	put("trashcan",-8.01,0,5.45,Vector3(0.42,0.86,0.46))
	put("table",-6.48,0,4.14,Vector3(1.68,0.75,0.9),"Cozinha",0,Vector3(1,1.148,1))
	for z in [3.36,4.91]:
		for x in [-6.95,-6.04]:
			put("chair",x,0,z,Vector3(0.4,0.88,0.4),"Cozinha",PI if z>4 else 0)
	decor("laptop",-6.85,0.75,4.1,-0.22)
	put("pottedPlant",-5.1,0,5.48,Vector3(0.34,0.82,0.37))

func storage():
	for i in 5:
		var x=-9.2+0.84*i
		var closed=i in [0,4]
		put("bookcaseClosedDoors" if closed else "bookcaseOpen",x,0,-1.58,Vector3(0.8,1.7,0.5),"Depósito")
		if closed: continue
		for level in 3:
			var y=0.26+0.48*level
			for side in [-1,1]:
				if (i+level+side)%4==0: decor("books",x+side*0.17,y,-1.58)
				else: decor("cardboardBoxClosed",x+side*0.17,y,-1.58,0,0.63)
	for i in 3:
		put("bookcaseClosedDoors",-8.8+i*0.85,0,1.57,Vector3(0.8,1.7,0.5),"Depósito",PI)
		decor("cardboardBoxClosed",-8.8+i*0.85,1.71,1.57,0,0.78)

func bathroom():
	for z in [-1.31,1.31]:
		G.block(home,Vector3(-9.92,1.75,z),Vector3(0.13,3.5,1.36),"ded9c9")
	G.block(home,Vector3(-9.92,3,0),Vector3(0.13,1,1.32),"ded9c9")
	G.sign3(home,Vector3(-9.83,2.8,0),"BANHO",PI/2,0.0035)
	put("shower",-12.24,0,-1.22,Vector3(1.12,2.19,1.16),"Banho",PI/2)
	put("bathroomSink",-12.55,0,0.09,Vector3(0.68,1.1,0.58),"Lavar",PI/2)
	put("toilet",-12.32,0,1.27,Vector3(0.62,0.88,0.95),"",PI/2)
	decor("rugRectangle",-11.29,0.003,0,PI/2,0.57)
