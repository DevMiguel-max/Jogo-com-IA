extends RefCounted
# Os valores nominais também aparecem no catálogo e na inspeção.
const EXTRAS={"Resistor 470 Ω":3,"Resistor 1 kΩ":3,"LED azul":5,"LED verde":4,"Lâmpada":12,
	"Buzzer":14,"Botão":6,"LDR":9,"Reostato":12,"Capacitor":8}
const LEDS=["LED","LED azul","LED verde"]
const RESISTORS=["Resistor","Resistor 470 Ω","Resistor 1 kΩ"]
const POLAR=["Bateria","LED","LED azul","LED verde","Diodo","Buzzer","Capacitor"]
const RATINGS={
	"Bateria":"6 V CC  •  proteção a 600 mA",
	"Interruptor":"Chave liga/desliga  •  contato mantido",
	"Botão":"Normalmente aberto  •  pulso de 1 segundo",
	"Motor":"6 V  •  200 mA nominais",
	"Fusível":"Rearmável  •  abre acima de 250 mA",
	"Diodo":"Retificador  •  queda direta de 0,6 V",
	"LED":"Amarelo  •  2 V  •  use resistor em série",
	"LED verde":"Verde  •  2,2 V  •  use resistor em série",
	"LED azul":"Azul  •  3,2 V  •  use resistor em série",
	"Resistor":"220 Ω  •  ±5%  •  faixa final dourada",
	"Resistor 470 Ω":"470 Ω  •  ±5%  •  faixa final dourada",
	"Resistor 1 kΩ":"1.000 Ω  •  ±5%  •  faixa final dourada",
	"Conector":"Ponte de dois terminais",
	"Placa":"Placa com trilha condutora entre os bornes",
	"Lâmpada":"Incandescente  •  6 V  •  0,6 W",
	"Buzzer":"Campainha ativa  •  6 V  •  som a partir de 3 V",
	"LDR":"Sensor de luz  •  500 Ω a 100 kΩ",
	"Reostato":"Resistência ajustável de 0 a 1 kΩ",
	"Capacitor":"Eletrolítico  •  1.000 µF  •  16 V  •  polarizado"
}
static func ohms(item,setting):
	if item=="Reostato": return 1000.0*setting
	return 100000.0*pow(0.005,setting)
