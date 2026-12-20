# Eletrônica desde o primeiro fio

Uma bateria mantém uma diferença de potencial entre os polos. A bancada usa 6 volts de tensão contínua. O objetivo da primeira montagem é acender um LED e prever o que o multímetro vai indicar antes de ligar a chave.

## 1. Feche um caminho

Abra a mochila na categoria Elétrica. Posicione uma bateria, um interruptor, um resistor de 470 Ω e um LED amarelo. Deixe o interruptor aberto durante a montagem. Equipe o alicate, interaja com a primeira peça, escolha um terminal e repita na segunda peça. Cada par consome um fio. O ferro de solda também consome estanho. A distância máxima entre as pontas de cada fio no jogo é de 3 m.

| Fio | De | Até |
|---|---|---|
| 1 | Positivo da bateria | Entrada do interruptor |
| 2 | Saída do interruptor | Uma extremidade do resistor |
| 3 | Outra extremidade do resistor | Ânodo do LED, vermelho |
| 4 | Cátodo do LED, preto | Negativo da bateria |

Feche o interruptor. A corrente convencional sai do positivo e volta ao negativo pelo LED. Ao abrir a chave, a corrente cessa. Ainda há 6 V entre os polos da bateria. **Uma leitura de 0 mA pode coexistir com uma tensão de 6 V.**

A tensão, em volts (V), é medida entre dois pontos. A corrente, em amperes (A), mede a carga que passa por segundo. Um miliampere (mA) vale 0,001 A. A resistência, em ohms (Ω), relaciona a tensão à corrente em um resistor. Um quilohm (kΩ) vale 1.000 Ω.

## 2. Preveja a leitura

Com a chave fechada, o LED amarelo da simulação usa cerca de 2 V. Sobram 4 V para o resistor. Pela lei de Ohm, I = V/R. A corrente vale 4/470 A, aproximadamente **8,5 mA**. Equipe o multímetro e inspecione cada peça. Em série, a corrente é igual em todos os pontos e as quedas de tensão somam a tensão da bateria.

Troque uma peça por vez. Estes são valores calculados para um LED em série com um resistor, usando I = (6 − V do LED)/R e desprezando as perdas dos contatos.

| LED da bancada | 220 Ω | 470 Ω | 1 kΩ |
|---|---:|---:|---:|
| Amarelo, 2,0 V | 18,2 mA | 8,5 mA | 4,0 mA |
| Azul, 3,2 V | 12,7 mA | 6,0 mA | 2,8 mA |
| Verde, 2,2 V | 17,3 mA | 8,1 mA | 3,8 mA |

O resistor converte energia em calor. Com 4 V e 470 Ω, a potência P = V²/R é de aproximadamente 0,034 W. Um resistor axial nominal de ¼ W tem folga para esse exemplo em condições normais. Para uma peça real, consulte a curva de potência válida à temperatura de trabalho.

## 3. Reconheça os componentes

**Resistores axiais.** Há um fio em cada ponta e a orientação elétrica é livre. Deixe a faixa dourada à direita. As duas primeiras cores formam o número, a terceira multiplica e a quarta indica tolerância.

| Valor | 1ª faixa | 2ª faixa | Multiplicador | Tolerância |
|---|---|---|---|---|
| 220 Ω | Vermelho, 2 | Vermelho, 2 | Marrom, ×10 | Dourado, ±5% |
| 470 Ω | Amarelo, 4 | Violeta, 7 | Marrom, ×10 | Dourado, ±5% |
| 1 kΩ | Marrom, 1 | Preto, 0 | Vermelho, ×100 | Dourado, ±5% |

Um resistor de 470 Ω com tolerância de 5% pode medir entre 446,5 e 493,5 Ω. O jogo usa o valor nominal.

**LED.** Em muitos modelos de 5 mm, a perna longa é o ânodo e a curta fica junto à face plana que identifica o cátodo. Confirme o desenho do fabricante, sobretudo se os fios já foram cortados. O LED precisa de limitação de corrente. A queda direta varia com corrente, temperatura e modelo. Por exemplo, as fichas Kingbright abaixo dão valores típicos de 1,95 V para o amarelo e 2,0 V para o verde a 10 mA, e 3,3 V para o azul a 20 mA. O jogo adota valores fixos para tornar as contas reproduzíveis.

**Diodo.** No retificador 1N4007, encapsulamento axial DO-41, a faixa indica o cátodo. Insira o diodo em série com o LED amarelo, orientando a faixa para o lado do retorno negativo. Com queda aproximada de 0,6 V no diodo e 470 Ω no resistor, espere (6 − 2 − 0,6)/470 A, cerca de 7,2 mA. Ao inverter apenas o diodo na simulação, a corrente para.

**Capacitor eletrolítico.** Um exemplo real é o Nichicon UVR1C102MPD, cilindro de alumínio de 10 mm de diâmetro por 16 mm de comprimento, dois fios na base. A faixa marcada com sinais de menos identifica o negativo. A inscrição 1000 µF indica a capacitância de 0,001 F. A indicação 16 V é a tensão nominal máxima nas condições especificadas. Na bancada de 6 V ele pode se carregar até aproximadamente 6 V.

## 4. Experimente controles e sensores

- **Reostato.** Coloque o controle de 0 a 1 kΩ em série com o LED amarelo e mantenha o resistor fixo de 470 Ω. Ao girar de uma ponta à outra, a corrente passa de cerca de 8,5 mA para 2,7 mA. O resistor fixo protege o LED mesmo no ajuste de 0 Ω. Um potenciômetro rotativo real tem três terminais. Como resistência variável, usa-se o cursor e um extremo da pista. A marcação 1K indica 1 kΩ, e a letra da curva depende do fabricante.
- **LDR.** Este sensor de luz costuma ter uma trilha em zigue-zague exposta num disco. Funciona nos dois sentidos. Troque o reostato pelo LDR. Ajuste a iluminação do sensor. No jogo ele varia entre 100 kΩ coberto e 500 Ω iluminado. Com o mesmo LED e resistor, a corrente varia de 0,040 mA a 4,1 mA. Uma leitura arredondada para 0,0 mA pode significar uma corrente muito pequena.
- **Botão e buzzer.** Ligue em série a bateria, o botão e o buzzer ativo de 6 V. Respeite a marca positiva do buzzer. Um toque mantém o circuito fechado por um segundo. Na bancada, o aviso sonoro começa a partir de 3 V. Um buzzer ativo contém o oscilador que produz o tom.
- **Capacitor e tempo.** Para estudar a carga, ligue o positivo da bateria a um resistor de 1 kΩ, a outra ponta ao positivo do capacitor inicialmente descarregado e o negativo do capacitor ao negativo da bateria. O tempo característico de um circuito RC ideal é R × C, aqui 1 segundo. A previsão teórica é de 3,79 V após 1 segundo e 5,96 V após 5 segundos. A corrente parte de 6 mA e diminui. Partes ligadas em paralelo, como um LED, alteram a curva.

## 5. Compare dois caminhos

Faça dois ramos ligados aos mesmos polos da bateria, cada um com seu próprio resistor de 470 Ω. Use um LED amarelo no primeiro e um azul no segundo. A tensão nos extremos de cada ramo é 6 V. A corrente fornecida pela bateria é a soma das correntes dos dois ramos, aproximadamente 14,5 mA. Abra apenas o primeiro caminho com um interruptor em série nesse ramo. O azul deve continuar conduzindo.

**Compare a lâmpada e o motor.** Na bancada, uma lâmpada de 6 V e 0,6 W consome 100 mA, pois I = P/V. O motor consome 200 mA no modelo nominal. Se os dois estiverem em paralelo, a corrente no fio comum chega a 300 mA. Isso ultrapassa o limite do fusível rearmável de 250 mA do jogo quando ele fica no trecho comum, antes da divisão. O simulador representa a lâmpada com resistência constante e o motor com carga fixa. Uma lâmpada incandescente real muda de resistência ao esquentar e o motor pode demandar muito mais corrente ao arrancar.

**Conector e placa.** Os dois bornes de cada um estão unidos por uma trilha condutora na bancada. Podem servir de ponto intermediário entre componentes afastados. Não conecte os polos da bateria através de uma trilha sem carga.

Se nada acender, confira a chave, o retorno ao negativo, a polaridade dos LEDs e as duas pontas de cada fio. Se aparecer sobrecarga, abra a chave e procure um caminho que desvie do resistor ou una diretamente os polos da bateria.

## 6. Limites e segurança

A bancada virtual permite observar as leituras de uma peça sem abrir a ligação. No equipamento físico, a tensão se mede em paralelo e a corrente em série, com as pontas nos bornes corretos para a função. Nunca encoste um multímetro em modo de corrente diretamente nos dois polos da fonte. Para medir resistência, desligue a alimentação e confirme a descarga dos capacitores. Um capacitor pode reter carga depois de desconectado.

Os exemplos descrevem a bancada virtual de baixa tensão. A escala gráfica facilita o toque. As proteções do simulador, o tempo do botão e os limites dos sensores são escolhas de jogo. As características reais dependem do componente e do circuito. Não use o jogo para dimensionar instalações elétricas.

## Referências para conferir os componentes e os cálculos

- [Vishay, código de cores dos resistores](https://www.vishay.com/docs/20143/colorcod.pdf) e [retificadores 1N4001 a 1N4007](https://www.vishay.com/docs/88503/1n4001.pdf).
- Kingbright, desenhos e características dos LEDs de 5 mm [amarelo WP7113YD](https://www.kingbrightusa.com/images/catalog/SPEC/WP7113YD.pdf), [verde WP7113GD](https://www.kingbrightusa.com/images/catalog/SPEC/WP7113GD.pdf) e [azul WP7113QBC/D](https://www.kingbrightusa.com/images/catalog/SPEC/WP7113QBC-D.pdf).
- [Bourns, potenciômetros rotativos PDB18](https://www.bourns.com/docs/product-datasheets/pdb18.pdf) e [Nichicon, capacitores eletrolíticos VR](https://www.nichicon.co.jp/english/series_items/catalog_pdf/e-uvr.pdf).
- Adafruit, [polaridade do LED](https://learn.adafruit.com/adafruit-arduino-lesson-2-leds/leds), [fotocélulas](https://learn.adafruit.com/photocells/using-a-photocell), [medição de tensão](https://learn.adafruit.com/multimeters/voltage) e [medição de corrente](https://learn.adafruit.com/multimeters/current).
- All About Circuits, [lei de Ohm](https://www.allaboutcircuits.com/textbook/direct-current/chpt-2/voltage-current-resistance-relate/) e [tensão e corrente em circuitos RC](https://www.allaboutcircuits.com/textbook/direct-current/chpt-16/voltage-current-calculations/).
