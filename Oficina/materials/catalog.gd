extends RefCounted
# Preços unitários em créditos. Dimensões em metros.
const Components=preload("res://electronics/components.gd")
const CATEGORIES=["Madeira","Metal","Elétrica","Oficina","Ferragens","Ferramentas","Proteção","Consertos"]
# Densidades de referência em kg/m³. Madeira seca, plástico PEAD, borracha
# compacta, espuma de PU, vidro comum e isolante de lã mineral.
const DENSITY={
	"Tábua":520,"Ripa":520,"Viga":520,"Painel":520,"Retalho":520,
	"MDF":720,"Compensado":600,
	"Aço":7850,"Alumínio":2700,"Cobre":8960,"Latão":8500,
	"Ferro":7870,"Inox":8000,"Barra":7850,"Tubo":7850,
	"Sucata":7850,"Folha":7850,"Eixo":7850,
	"Plástico":950,"Borracha":1100,"Espuma":35,"Vidro":2500,"Isolante":60
}
const WALL_MM=3
var items={}

# A barra tem seção quadrada. O tubo segue o eixo X e o eixo maciço segue Y.
func stock_mass(id,dims):
	var volume=dims.x*dims.y*dims.z
	if id=="Tubo":
		var radius=dims.y*0.5
		var inner=radius-WALL_MM*0.001
		volume=PI*(radius*radius-inner*inner)*dims.x
	elif id=="Eixo":
		volume=PI*dims.x*dims.z*0.25*dims.y
	return volume*DENSITY[id]


func add(id,category,price,dims,color,weight=null,shape="box"):
	if weight==null: weight=stock_mass(id,dims)
	items[id]={"kind":category,"price":price,"dims":dims,"color":color,"kg":weight,"shape":shape}

func _init():
	for id in REPAIRS.TASKS:
		add(id,"Consertos",24,{"Banco":Vector3(0.43,0.08,0.29),"Caixa":Vector3(0.49,0.22,0.33),"Rádio":Vector3(0.39,0.25,0.22)}[id],REPAIRS.TASKS[id][4],2.2)
	var index=0
	for row in [["Tábua",12,1.2,0.08,0.36],["Ripa",6,1.0,0.07,0.11],["Viga",14,1.5,0.14,0.14],["Painel",24,1.3,0.06,0.82],["MDF",16,1.1,0.05,0.6],["Compensado",15,1.2,0.04,0.68],["Retalho",3,0.4,0.07,0.22]]:
		var dims=Vector3(row[2],row[3],row[4])
		add(row[0],"Madeira",row[1],dims,["da9450","f0c18b","af6338","dbad75","b58759","edb974","c5864b"][index])
		index+=1
	for row in [["Aço",22,"65767b"],["Alumínio",18,"a6bbc0"],["Cobre",27,"bd6538"],["Latão",24,"d1a24d"],["Ferro",15,"43525a"],["Inox",31,"b3c5cf"],["Barra",9,"78868e"],["Tubo",13,"a6bbc0"],["Sucata",4,"8a5340"],["Folha",11,"a5b5b9"]]:
		var dims=Vector3(0.88,0.025,0.38)
		if row[0] in ["Barra","Tubo"]: dims=Vector3(1.15,0.06,0.06)
		if row[0]=="Sucata": dims=Vector3(0.32,0.05,0.13)
		if row[0]=="Folha": dims=Vector3(1.2,0.012,0.6)
		add(row[0],"Metal",row[1],dims,row[2],null,"rod" if row[0]=="Tubo" else "box")
	for row in [["Bateria",20,"263749"],["LED",4,"c43b25"],["Interruptor",7,"37556b"],["Resistor",3,"c5a375"],["Motor",29,"65767b"],["Diodo",4,"24323b"],["Fusível",5,"ebe4c5"],["Conector",3,"e59631"],["Placa",10,"25766a"]]:
		add(row[0],"Elétrica",row[1],Vector3(0.32,0.14 if row[0] in ["Bateria","Motor"] else 0.06,0.22),row[2],0.2)
	for key in Components.EXTRAS:
		add(key,"Elétrica",Components.EXTRAS[key],Vector3(0.32,0.06,0.22),"185c54",0.2)
	for row in [["Plástico",7,"e77943"],["Borracha",5,"232627"],["Espuma",4,"f7ddac"],["Vidro",9,"94d9e0"],["Isolante",3,"556993"]]:
		add(row[0],"Oficina",row[1],Vector3(0.58,0.05,0.36),row[2])

	for id in ["Dobradiça","Mola","Rolamento","Eixo","Engrenagem","Polia","Cantoneira"]:
		add(id,"Ferragens",8,Vector3(0.18,0.09,0.18),"a6bbc0",null if id=="Eixo" else 0.35,"cyl" if id!="Cantoneira" else "box")
	for id in ["Prego","Parafuso","Porca","Arruela","Fio","Estanho","Tinta","Lixa","Cola","Eletrodo"]:
		add(id,"Ferragens",3 if id in ["Tinta","Eletrodo"] else 1,Vector3.ZERO,"ffffff",0.01)
	for id in ["Serrote","Furadeira","Martelo","Chave","Trena","Lixadeira","Pincel","Arco de serra","Esmeril","Soldador","Alicate","Ferro de solda","Multímetro","Martelo de chapa","Politriz","Prensa","Estilete","Serra elétrica","Chave de boca","Cortadora"]:
		add(id,"Ferramentas",180 if id in ["Esmeril","Soldador","Serra elétrica","Cortadora"] else 45,Vector3.ZERO,"ffffff",1)
	for id in ["Máscara","Luvas","Óculos","Avental"]:
		add(id,"Proteção",28,Vector3.ZERO,"ffffff",0.3)

func starter():
	var bag={}
	for id in items:
		var item=items[id]
		if item.kind=="Ferramentas": bag[id]=0 if item.price>100 else 1
		elif item.kind=="Proteção": bag[id]=1
		elif item.dims==Vector3.ZERO: bag[id]=20
		else: bag[id]=4
	bag["Soldador"]=1
	bag["Esmeril"]=1
	return bag

func describe(id):
	if id in REPAIRS.TASKS: return REPAIRS.TASKS[id][3]+"  •  "+REPAIRS.TASKS[id][1]
	var item=items[id]
	if id in Components.RATINGS: return Components.RATINGS[id]
	if id=="Tubo":
		return "Aço  •  Ø%.0f × %.0f mm  •  parede %d mm  /  %.2f kg" % [item.dims.y*1000,item.dims.x*1000,WALL_MM,item.kg]
	if id=="Eixo":
		return "Aço  •  Ø%.0f × %.0f mm  /  %.2f kg" % [item.dims.x*1000,item.dims.y*1000,item.kg]
	if item.dims!=Vector3.ZERO:
		return "%s  •  %.0f × %.0f × %.0f mm   /   %.2f kg" % [item.kind,item.dims.x*1000,item.dims.y*1000,item.dims.z*1000,item.kg]
	return {"Prego":"Madeira • martelo","Parafuso":"Madeira e metal • chave","Porca":"União metálica • chave de boca","Arruela":"União metálica • chave de boca","Fio":"Dois terminais • alicate","Estanho":"Conexão elétrica • ferro de solda","Eletrodo":"União metálica • soldador","Cola":"União • prensa","Lixa":"Acabamento • lixadeira","Tinta":"Acabamento • pincel"}.get(id,item.kind)

const REPAIRS=preload("res://tools/repairs.gd")
