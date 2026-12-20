extends Node
var effects={}
var alarm=AudioStreamPlayer.new()
var ambient=AudioStreamPlayer.new()
var music=AudioStreamPlayer.new()
var voices=[]
var next=0
var zone=""
var rng=RandomNumberGenerator.new()

func _ready():
	rng.seed=42
	for i in 5:
		var voice=AudioStreamPlayer.new()
		voices.append(voice)
		add_child(voice)
	for key in ["oficina","rua","casa","chuva","música","metal","serra","solda","motor","batida","cozinha","giro","teste","estanho"]:
		effects[key]=synth(key)
	effects["ui"]=preload("res://assets/click_001.ogg")
	effects["colocar"]=preload("res://assets/bong_001.ogg")
	add_child(alarm)
	alarm.stream=synth("alarme")
	add_child(ambient)
	add_child(music)
	music.stream=effects["música"]
	music.volume_db=-17
	ambient.volume_db=-14

func synth(key):
	var clip=AudioStreamWAV.new()
	clip.format=AudioStreamWAV.FORMAT_16_BITS
	clip.mix_rate=12000
	var looped=key in ["alarme","oficina","rua","casa","chuva","música"]
	var count=96000 if key=="música" else (24000 if looped else 6600)
	var bytes=PackedByteArray()
	bytes.resize(count*2)
	var smooth=0.0
	var notes=[220,329.63,440,523.25,196,293.66,392,493.88,174.61,261.63,349.23,440,196,293.66,392,329.63]
	for i in count:
		var t=float(i)/clip.mix_rate
		var a=TAU*t
		var noise=rng.randf_range(-1,1)
		smooth=0.89*smooth+0.11*noise
		var x=0.0
		match key:
			"música":
				var freq=notes[int(t*2)]
				x=(sin(a*freq)+0.33*sin(a*freq*2))*exp(-7*fmod(t,0.5))*0.36
			"rua": x=smooth*0.24+sin(a*(970+sin(a*4)*18))*maxf(0,sin(a*2))**12*0.06
			"chuva": x=smooth*0.45+noise*0.08
			"oficina": x=sin(a*60)*0.034+smooth*0.18
			"casa": x=sin(a*120)*0.014+smooth*0.09
			"serra": x=(noise*0.33+sin(a*125)*0.15)*abs(sin(a*3))
			"metal": x=sin(a*1240)*0.18+noise*0.19
			"solda": x=noise*(0.15 if noise<0.8 else 0.54)
			"batida": x=(sin(a*126)*0.7+noise*0.38)*exp(-22*t)
			"motor": x=sin(a*(220+t*490))*0.23+smooth*0.32
			"giro": x=sin(a*155)*0.17+smooth*0.4
			"cozinha": x=noise*0.2+smooth*0.2
			"estanho": x=noise*0.13+sin(a*780)*0.07
			"alarme": x=0.24*sin(a*1850)+0.06*sin(a*3700)
			"teste": x=sin(a*660)*0.17*exp(-9*t)
		var fade=minf(1,minf(i,count-i)/180.0)
		bytes.encode_s16(i*2,clampi(int(x*fade*28000),-32767,32767))
	clip.data=bytes
	if looped:
		clip.loop_mode=AudioStreamWAV.LOOP_FORWARD
		clip.loop_end=count
	return clip

func buzzer(game):
	var nearest=8.0
	if not game.ui.modal and not game.work.pending:
		for id in game.work.buzzers:
			nearest=minf(nearest,game.player.pivot.global_position.distance_to(game.state.parts[id].pos))
	if nearest>=8:
		if alarm.playing: alarm.stop()
		return
	alarm.volume_db=-8-3.0*nearest
	if not alarm.playing: alarm.play()

func tick(game):
	var p=game.player.position
	var location=("casa" if p.x< -3 else "oficina") if abs(p.z)<6 and p.x> -13 and p.x<7 else ("chuva" if game.world.street.weather=="Chuva" else "rua")
	if location!=zone:
		zone=location
		ambient.stream=effects[zone]
		ambient.play()
	if game.state.music and not music.playing: music.play()
	if not game.state.music and music.playing: music.stop()

func play(key):
	if not effects.has(key): return
	var v=voices[next]
	next=(next+1)%voices.size()
	v.stream=effects[key]
	v.volume_db=-10 if key in ["ui","colocar"] else -5
	v.play()

func tool(id):
	play({"Serrote":"serra","Furadeira":"motor","Esmeril":"metal","Cortadora":"metal","Arco de serra":"metal","Soldador":"solda","Ferro de solda":"estanho","Multímetro":"teste","Trena":"teste","Lixadeira":"giro","Politriz":"giro","Serra elétrica":"motor","Chave":"giro"}.get(id,"batida"))
