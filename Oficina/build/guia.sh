#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
# Requer Pandoc 3 com suporte a EPUB. A galeria está na raiz do repositório.
python3 - <<'PY' | pandoc -f markdown -t epub3 --toc --toc-depth=1 --metadata lang=pt-BR --metadata title='Oficina 07' --metadata subtitle='Experimentos elétricos e planos do simulador' --metadata author='Open Workshop Simulator • 0.5.0' -o Oficina-07.epub
from pathlib import Path
import re
print("""# Como usar este caderno

![Bancada com reostato e LED azul](imagens/reostato.jpg)

**Para jogar agora**, abra o menu do simulador, entre na bancada de 6 V e monte a campainha. Coloque o projeto sobre a mesa e pressione o botão. Depois abra a vista ampliada e toque em cada componente para acompanhar as leituras.

Os três primeiros capítulos apresentam fundamentos de elétrica, eletrônica e os 19 módulos do jogo. As indicações de fabricantes e as dimensões dos componentes reais servem como referência. As atividades propostas usam a bancada virtual.

No experimento de carga, a bateria de 6 V, o resistor de 1 kΩ e o capacitor de 1.000 µF levam a uma previsão ideal de 3,79 V após um segundo. Na simulação com passos de 50 ms, medimos 3,74 V. O exemplo Reserva de carga inclui um LED e outro resistor, o que muda a resposta.

![Leitura do capacitor na montagem Reserva de carga](imagens/capacitor.jpg)

**Para conhecer os próximos passos**, leia os quatro planos no final. A instalação elétrica da casa, o redesenho da interface, o caderno da tia e o port para Unity são propostas de desenvolvimento.
""")
for chapter in ['Eletrica','Eletronica','ModelosEletronicos','PlanoPredial','PlanoInterface','PlanoHistoria','PlanoUnity']:
    text = Path('Oficina/docs/'+chapter+'.md').read_text()
    title,body=text.split('\n',1)
    print('\n'+title+'\n')
    if chapter=='ModelosEletronicos': print('![Módulos ampliados. A lâmpada aparece acesa e apagada.](imagens/componentes.png)\n')
    if chapter=='PlanoInterface': print('![Seleção de circuitos em 0.5.0](imagens/experimentos.jpg)\n')
    if chapter=='PlanoHistoria': print('![A oficina à noite](imagens/noite.jpg)\n')
    print(re.sub(r'\[([^\]]+)\]\((?!https?://)[^)]+\)',r'\1',body))
PY
unzip -tq Oficina-07.epub
