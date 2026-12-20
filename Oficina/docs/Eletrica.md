# Elétrica do zero na oficina

Por que uma bateria pode indicar 6 V enquanto a lâmpada continua apagada? Vamos montar um circuito e medir o que muda quando a chave fecha.

Faça os experimentos no jogo. A bancada simula uma bateria de 6 V em corrente contínua. Nunca ligue esses projetos à tomada. Um curto em uma bateria real pode aquecer fios e causar queimaduras.

## 1. Acenda uma lâmpada

1. Posicione uma bateria, um interruptor e uma lâmpada de 6 V e 0,6 W perto um do outro. Deixe o interruptor aberto.
2. Equipe o alicate. Em **Interagir**, escolha um terminal e depois o terminal de destino. Faça cada ligação uma vez.
3. Ligue o positivo vermelho da bateria a um terminal do interruptor. Ligue a outra ponta do interruptor à lâmpada. Ligue o terminal livre da lâmpada ao negativo preto da bateria.
4. Equipe o multímetro e use-o em cada peça. Feche o interruptor e repita as leituras.

| Onde medir | Chave aberta | Chave fechada |
|---|---|---|
| Bateria | 6 V e 0 mA | 6 V e cerca de 100 mA |
| Interruptor | 6 V e 0 mA | Quase 0 V e cerca de 100 mA |
| Lâmpada | 0 V e 0 mA | Quase 6 V e cerca de 100 mA |

A **tensão**, em volts (V), indica a diferença de energia por unidade de carga entre dois pontos. Mesmo separados, os contatos da chave aberta podem apresentar tensão. A **corrente**, em ampères (A), mede quanta carga atravessa um ponto por segundo. Para circular continuamente, ela precisa de um caminho fechado. Neste circuito há um caminho só. A corrente é igual em todos os componentes. Isso é uma ligação **em série**.

O multímetro do jogo mostra as duas grandezas ao mesmo tempo. Em um instrumento real, a tensão se mede em paralelo com a peça. A corrente se mede em série, abrindo o circuito desenergizado para inserir o instrumento. Nunca encoste as pontas de um amperímetro diretamente nos polos de uma bateria.

## 2. Preveja a leitura

A **potência** é a energia transferida por segundo. Um watt (W) equivale a um joule por segundo. Em corrente contínua estável, P = V × I. Divida os miliampères por 1.000 para obter ampères.

- A lâmpada consome 0,6 W em 6 V. Sua corrente nominal é 0,6 ÷ 6 = 0,1 A ou 100 mA.
- A **resistência** mede a oposição à corrente, em ohms (Ω). Para um resistor, a lei de Ohm dá V = R × I. O modelo da lâmpada usa 6 ÷ 0,1 = 60 Ω. Um filamento real muda de resistência ao esquentar.
- Em um minuto ligada, a lâmpada recebe 0,6 × 60 = 36 joules de energia. Parte vira luz e parte vira calor.

## 3. Acrescente uma campainha

Mantenha a lâmpada e ligue o positivo do buzzer ativo ao fio que sai da chave para a lâmpada. Use o mesmo terminal da lâmpada como ponto de junção. Ligue o negativo do buzzer ao negativo da bateria. Agora cada carga tem um caminho próprio entre os mesmos dois pontos. Essa é uma ligação **em paralelo**.

Ao fechar a chave, cada ramo recebe quase 6 V. O buzzer consome cerca de 30 mA e a lâmpada, 100 mA. A bateria fornece a soma, 130 mA. A potência total é 6 × 0,130 = 0,78 W. Para criar uma campainha momentânea, use um botão no lugar da chave. No jogo, cada toque fecha o contato por um segundo.

O buzzer ativo tem um oscilador interno. O jogo aproxima seu consumo por 200 Ω e adota 3 V como limiar de som. Esses valores dependem do modelo no mundo real.

## 4. Acenda um LED sem sobrecarga

Comece outra montagem ou abra **Menu → Modelos e exemplos → Luminária de bancada**. Na montagem manual, siga o percurso abaixo.

**Bateria (+) → interruptor → resistor de 220 Ω → LED (+) → LED (−) → bateria (−)**

O trecho entre os dois terminais do LED passa por dentro da peça. Não ligue um fio entre eles. O resistor funciona nos dois sentidos. O LED conduz no sentido direto, do ânodo (+) ao cátodo (−).

O jogo aproxima a queda de tensão no LED por 2 V. Sobram 4 V no resistor. A corrente esperada é 4 ÷ 220 ≈ 0,0182 A ou **18,2 mA**. Meça cada peça para conferir a soma das tensões. Para dois LEDs em paralelo, monte um resistor em série com cada LED. Assim cada ramo limita a própria corrente. Com dois ramos idênticos, espere cerca de 36,4 mA na bateria.

## 5. Descubra o que desligou

- **Há tensão na bateria, mas a corrente é zero.** Confira a posição da chave, a volta ao negativo e a polaridade do LED ou do buzzer.
- **Há aviso de curto.** Abra a chave e remova qualquer ligação que conecte os polos por um caminho de resistência muito baixa.
- **O fusível desarmou.** Na simulação, ponha um fusível antes da divisão em dois ramos, um com motor e outro com lâmpada. A demanda prevista é 200 + 100 = 300 mA. Ela supera os 250 mA do fusível. Retire um dos ramos para que a proteção rearmável volte a conduzir. Um fusível convencional real precisa ser substituído após atuar.

A bancada adota proteção de 30 mA por LED e 600 mA na fonte. O motor é aproximado por 30 Ω. O jogo simplifica a partida do motor, o aquecimento, o tempo de atuação das proteções e a descarga da bateria. Esses limites servem à simulação. Em um projeto físico, consulte os dados de cada componente.

## 6. Corrente contínua e alternada

Na corrente contínua (CC ou DC), a carga flui em um sentido. A bateria mantém seus polos. Na corrente alternada (CA ou AC), o sentido se inverte periodicamente. Uma rede de 60 Hz completa 60 ciclos por segundo. Os cálculos desta bancada consideram CC em regime estável. Instalações residenciais ficam fora da simulação.

## Referências consultadas

Texto original com exemplos calculados para o jogo. Os conceitos foram conferidos em *University Physics Volume 2*, OpenStax, edição aberta hospedada pela University of Central Florida.

- [9.1 Electrical Current](https://pressbooks.online.ucf.edu/osuniversityphysics2/chapter/electrical-current/) — carga, tempo e corrente.
- [9.4 Ohm’s Law](https://pressbooks.online.ucf.edu/osuniversityphysics2/chapter/ohms-law/) — relação entre resistência, tensão e corrente e seus limites.
- [9.5 Electrical Energy and Power](https://pressbooks.online.ucf.edu/osuniversityphysics2/chapter/electrical-energy-and-power/) — potência e energia.
- [10.2 Resistors in Series and Parallel](https://pressbooks.online.ucf.edu/osuniversityphysics2/chapter/resistors-in-series-and-parallel/) — correntes e tensões nos ramos.
- [10.4 Electrical Measuring Instruments](https://pressbooks.online.ucf.edu/osuniversityphysics2/chapter/electrical-measuring-instruments/) — uso de voltímetros e amperímetros.
- [10.6 Household Wiring and Electrical Safety](https://pressbooks.online.ucf.edu/osuniversityphysics2/chapter/household-wiring-and-electrical-safety/) — curto, aquecimento e proteção.
- [15.1 AC Sources](https://pressbooks.online.ucf.edu/osuniversityphysics2/chapter/ac-sources/) — distinção entre CC e CA.
