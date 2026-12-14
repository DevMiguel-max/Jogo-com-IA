extends RefCounted
var game
var s
var timer=0.0

func tick(dt):
	s.clock+=dt*1.65
	s.food=maxf(0.0,s.food-dt*0.055)
	var player=game.player
	if player.impact>7.1: hurt((player.impact-6)*3,"Queda")
	if player.position.y< -4: rescue()
	timer-=dt
	if timer>0: return
	timer=0.35
	game.world.street.tick(s.clock,player.position,game.world)
	var text="%02d:%02d   %s" % [int(s.clock/60)%24,int(s.clock)%60,game.world.street.weather]
	game.ui.time_label.text=text
	game.ui.health.value=s.hp
	game.ui.hunger.value=s.food
	if "Avental" not in s.gear:
		for p in s.parts.values():
			if p.heat>70 and player.position.distance_to(p.pos)<1.25:
				hurt(0.5,"Calor • equipe o avental")
				break

func hurt(amount,why):
	s.hp=maxf(0.0,s.hp-amount)
	game.ui.toast(why)
	if s.hp<=0: rescue()

func rescue():
	game.work.cancel()
	game.player.position=Vector3(-8,0.1,-3.8)
	game.player.velocity=Vector3.ZERO
	s.hp=60.0
	game.ui.toast("De volta ao quarto • descanse para recuperar a vida")

func rest():
	s.hp=100.0
	s.clock+=1440.0-fposmod(s.clock,1440.0)+420.0
	s.food=maxf(0,s.food-6)
	game.ui.toast("Bom dia • saúde recuperada")

func kitchen():
	var ui=game.ui
	ui.panel("Cozinha    /    saciedade %d%%" % s.food)
	ui.label(ui.rows,"Escolha o preparo. O custo inclui os ingredientes.")
	for row in [["Pão na chapa",2,24],["Ovos mexidos",4,46],["Prato da casa",8,85]]:
		ui.button(ui.rows,"%s    +%d    /    $ %d" % [row[0],row[2],row[1]],cook.bind(row),true)
	ui.button(ui.rows,"Beber água e comer fruta do quintal   +10",cook.bind(["Fruta",0,10]))

func cook(row):
	game.ui.close()
	if s.cash<row[1] or s.food>=100:
		game.ui.toast("Confira seu saldo e sua saciedade")
		return
	s.cash-=row[1]
	s.food=minf(100,s.food+row[2])
	s.hp=minf(100,s.hp+row[2]*0.15)
	s.clock+=row[1]
	game.sound.play("cozinha")
	game.ui.toast(row[0]+" • refeição pronta")
