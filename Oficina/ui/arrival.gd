extends CanvasLayer
var game
var camera=Camera3D.new()
var title
var story
var clock=0.0
var shot=-1
var scenes=[
	[Vector3(5,2.8,14),Vector3(-1,1.55,5),"UM NOVO COMEÇO","A casa da minha tia mudou de mãos. A oficina, agora, é minha."],
	[Vector3(5.7,2.4,3.3),Vector3(1.25,1.18,-1.4),"OFICINA   /   07","Ela consertava de tudo aqui. Ainda sinto o cheiro de madeira."],
	[Vector3(-0.65,1.68,-2.48),Vector3(0.1,1.4,-5.0),"AS PRIMEIRAS FERRAMENTAS","Deixou as ferramentas no painel e algumas tábuas na mochila."],
	[Vector3(-5.5,1.65,1.25),Vector3(-8.4,1,-1.4),"O DEPÓSITO","Nas prateleiras, mais material para os meus primeiros projetos."],
	[Vector3(5.4,2.54,9.5),Vector3(10,1.6,17),"O BAIRRO","Posso aceitar pedidos ou passar o dia criando o que quiser."]
]
func _ready():
	game=get_parent()
	layer=5
	game.ui.root.hide()
	game.add_child(camera)
	camera.current=true
	camera.fov=64
	var box=Panel.new()
	add_child(box)
	box.add_theme_stylebox_override("panel",game.ui.skin("0d2833ee",0))
	box.set_anchors_and_offsets_preset(Control.PRESET_BOTTOM_WIDE)
	box.offset_top=-153
	title=game.ui.label(box,"",32)
	title.modulate=Color("ffbe5a")
	title.position=Vector2(53,27)
	story=game.ui.label(box,"",23)
	story.position=Vector2(53,82)
	var b=game.ui.button(box,"  Ir à oficina  ",finish,true)
	b.set_anchors_preset(Control.PRESET_CENTER_RIGHT)
	b.offset_left=-248
	b.offset_right=-38
	b.offset_top=-34
	b.offset_bottom=34
	update_shot()
func update_shot():
	var index=int(clock/3.8)
	if index>=scenes.size():
		finish()
		return
	var take=scenes[index]
	if shot!=index:
		shot=index
		title.text=take[2]
		story.text=take[3]
	camera.position=take[0].lerp(take[1],fmod(clock,3.8)*0.022)
	camera.look_at(take[1])
func _process(dt):
	clock+=dt
	update_shot()
func finish():
	if not game.arrival: return
	game.state.intro=true
	game.arrival=null
	game.ui.root.show()
	game.player.camera.current=true
	camera.queue_free()
	game.ui.toast("Mochila  →  Tábua  →  Posicionar     •     Menu para ajuda")
	queue_free()
