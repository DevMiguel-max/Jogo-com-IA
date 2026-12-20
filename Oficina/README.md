# Open Workshop Simulator 0.5.0

Protótipo 3D offline em português. Projeto Godot 4.8 estável, GDScript e renderizador Compatibility. O jogo começa com 2.800 créditos, materiais, equipamentos e a oficina aberta. Não há ordem obrigatória para as atividades.

## Instalação

- **Android** — use Oficina-0.5.0.apk em um celular ARM com Android 7 ou mais recente e suporte ao OpenGL ES 3. Abra o APK no aparelho. Se o Android solicitar, permita a instalação para o aplicativo que abriu o arquivo. Esta é uma versão de depuração assinada para testes pessoais. O identificador é org.openworkshop.oficina. A versão 0.5.0 usa o mesmo certificado da versão 0.4.0. Prefira atualizar sem remover os dados.
- **Linux x86_64** — extraia o arquivo ZIP, entre na pasta, execute `chmod +x Oficina-0.5.0.x86_64` se necessário e abra `./Oficina-0.5.0.x86_64`. O pacote de dados está incorporado.
- **Fonte** — extraia a pasta Oficina inteira. Importe project.godot no editor padrão Godot 4.8 e aguarde a importação dos recursos. Pressione F5. Main.tscn gera a casa e o bairro quando a partida começa. O editor 3D mostra o nó raiz antes da execução.

## Bancada elétrica da versão 0.5.0

Em **Menu → Bancada elétrica / 6 V**, escolha **Campainha de bancada**. Mire no tampo livre, toque em **Colocar** e em **Pressionar**. O botão fecha por um segundo. O buzzer emite um tom enquanto recebe pelo menos 3 V na polaridade correta. Aproxime-se para ouvi-lo.

**Ampliar bancada** abre a câmera de cima. Toque em um suporte para medir tensão e corrente. A borda verde acompanha a seleção. **Medir** percorre as peças. O botão ao lado atua na chave, no reostato ou no sensor. Para voltar à câmera normal, use **Voltar à oficina**. O × fecha o monitor. Para reabrir, escolha a peça e **Monitorar circuito**.

| Experimento | O que observar |
|---|---|
| Luz regulável | O resistor de 470 Ω limita a corrente do LED azul. Avance o reostato de 0 a 1 kΩ e compare o brilho. |
| Sensor de luz | Varie a iluminação simulada do LDR. O sensor iluminado conduz mais e o LED verde acende. |
| Reserva de carga | Ligue por dois segundos e desligue. O capacitor de 1.000 µF mantém o LED aceso por um instante. Toque no capacitor para acompanhar a tensão. |
| Teste do fusível | A lâmpada consome 100 mA. Ao ligar o motor, a demanda ultrapassa 250 mA. Desligue o ramo do motor para rearmar. |
| Luminária de bancada e Motor com chave | As duas montagens anteriores continuam disponíveis e servem aos pedidos dos vizinhos. |

Para experimentar livremente, escolha **Componentes**. Os dez novos itens entram com quatro unidades de cada em uma nova partida e em partidas da 0.4.0 que ainda não os tinham. As conexões e montagens continuam a consumir estoque. O capacitor conserva sua carga entre salvamentos. As cópias de um modelo começam descarregadas.

- [Elétrica do zero](docs/Eletrica.md) e [Eletrônica do zero](docs/Eletronica.md) trazem experiências, referências e previsões.
- [Modelos dos componentes](docs/ModelosEletronicos.md) descreve o formato, as marcações e a escala didática.
- Os quatro documentos de planejamento tratam de [elétrica predial](docs/PlanoPredial.md), [interface móvel](docs/PlanoInterface.md), [história e missões opcionais](docs/PlanoHistoria.md) e [port para Unity](docs/PlanoUnity.md). São propostas futuras.

## Realismo da versão 0.4.0

- Cada unidade de cena representa um metro. A trena informa as dimensões em milímetros nos eixos da peça selecionada. Se houver uma montagem, mostra o volume que o conjunto ocupa e a soma das massas das peças, sem fixadores. A mira alcança 3,15 m para facilitar o toque.
- Novas peças usam volume e densidade de referência, incluindo tubo de aço de 60 mm com parede de 3 mm. A massa dos itens já construídos é preservada. Eletrônicos, ferramentas e ferragens complexas têm massas estimadas. As peças ficam presas até serem movidas ou apoiadas por gravidade.
- As serras removem entre 1 e 3 mm por corte. O custo continua integral no par de peças. Junte as faces a até 5 mm para solda e cola ou até 12 mm para outras uniões. Use os ajustes finos do posicionamento.
- A análise nodal calcula tensões e correntes em circuitos de 6 V. Experimente dois LEDs em paralelo com um resistor comum. Meça com o multímetro a corrente total e depois cada ramo. O resistor de 220 Ω tem faixas vermelha, vermelha, marrom e dourada. A simulação usa o valor nominal.
- A fonte limita a corrente a 600 mA, o LED a 30 mA e o fusível rearmável a 250 mA. Corrija a ligação para rearmar. A avaliação de uma luminária ou ventilador testa virtualmente se abrir os interruptores desliga a carga.
- Mesa e cadeiras na cozinha, computador de projetos no quarto, banho e pia no banheiro, carrinho e caixa de ferramentas na oficina. Os armários compartilham o mesmo estoque. Partidas antigas com o personagem dentro de uma nova colisão buscam um espaço livre próximo.

## Primeiros minutos

1. Assista às cinco tomadas ou toque em **Ir à oficina**. Para andar, arraste o círculo. Arraste na área livre para olhar. Dois dedos ajustam o campo de visão. A mira central determina a interação.
2. Na bancada da frente, abra **Mochila → Madeira → Tábua → Posicionar**. A prévia verde indica espaço livre. Arraste, ajuste os eixos e use **Colocar**. O botão em graus alterna 90, 15 e 5. Grade alterna 5 cm, 1 cm e livre. No modo livre os ajustes finos são de 5 mm.
3. Mire na tábua, toque em **Interagir → Marcar como referência**. Posicione uma ripa sobre ela. Escolha **Chave** na barra e acione a ferramenta na ripa. Uma união custa um parafuso. **Mover conjunto** leva as duas partes. **Apoiar por gravidade** desce até o primeiro apoio. O alinhamento copia a orientação da referência.
4. **Interagir → Avaliar e vender** mostra a conta antes da confirmação. Voltar mantém o objeto. **Salvar modelo** permite fazer cópias com o estoque. Salve também a partida no menu.
5. Para testar a eletrônica rapidamente, selecione **Menu → Modelos e exemplos → Luminária de bancada**, coloque no centro da mesa e interaja com a segunda peça para ligar. Sem materiais suficientes, a mensagem indica o que falta. Os modelos são opcionais.
6. Na montagem manual, coloque a bateria, o interruptor, o resistor e o LED. Equipe o alicate em Ferramentas. Em Interagir escolha o primeiro terminal e depois o outro, em outra peça. Ligue bateria vermelha ao vermelho do interruptor, preto do interruptor ao vermelho do resistor, preto do resistor ao vermelho do LED e preto do LED ao preto da bateria. Ligue o interruptor. O multímetro mostra tensão e corrente. Para usar o motor substitua o conjunto resistor e LED pelo motor. O ferro de solda também usa estanho.
7. Para soldar metais, equipe máscara, luvas, avental e óculos em **Proteção**. Marque a primeira peça, encoste a segunda e acione o soldador. O calor diminui com o tempo. Use esmeril, politriz, furadeira ou martelo de chapa para alterar o acabamento ou a geometria. Solte as uniões antes de cortar.
8. **Consertos** contém rádio, banco e caixa. A inspeção indica o defeito e a ferramenta. O conserto consome um insumo. Para girar uma peça, una-a por último a uma dobradiça ou rolamento e use **Girar articulação**.
9. O armário e as prateleiras da casa compartilham o estoque. Peças modificadas guardadas ficam em **Menu → Peças trabalhadas**. Para comprar ou transferir em quantidade, escolha ×1, ×5 ou ×10. O botão de compra mostra o total e efetua a compra ao toque.
10. A rua fica atrás da posição inicial. Atravesse até a loja sob o toldo laranja. Fale com Lia, Caio, Nina e Rui para aceitar serviços opcionais. Entregue pela avaliação de um projeto compatível. A cozinha, o depósito e a cama ficam no lado da casa indicado pela placa **CASA**.

No computador, use WASD, arraste com o botão direito para olhar e clique com o esquerdo para interagir ou posicionar. E interage pela mira, I abre a mochila, F usa a ferramenta, 1 a 4 equipam atalhos, R gira em Y, V troca a câmera, espaço pula e Esc abre ou fecha o menu. No celular também se pode usar Voltar. **Menu → Ajustes** controla sensibilidade, joystick, pintura, manutenção, música e sombras.

## Economia e conservação

O preço mínimo é o custo consumido multiplicado por 2,5 e arredondado para cima. Acima da base entram tamanho, conexões, furação, acabamento, trabalho, funcionalidade e um pedido compatível. A venda retira um conjunto inteiro exatamente uma vez. Uma peça crua sem trabalho não pode ser revendida. Ferramentas são reutilizáveis.

- O corte divide o custo entre as duas metades e desconta da massa o sulco da lâmina. Acabamentos entram no custo. Cada união ou fio adiciona insumos uma vez.
- Desmontar devolve todos os insumos das ligações. Acabamentos ficam incorporados às peças. Ao recriar um recorte por modelo, o jogo consome uma unidade bruta inteira e inclui a sobra descartada no custo.
- O bônus de trabalho contabiliza operações e dificuldade, sem pagar tempo ocioso. O serviço de um morador soma um bônus à venda. Não há prazo.

## Salvamento

O jogo usa user://oficina.sav, user://oficina.bak e um arquivo temporário validado com SHA-256. Há salvamento manual, a cada 45 segundos ativos, ao suspender o aplicativo e ao sair pelo menu. Se o principal falhar, o carregamento tenta recuperar a cópia anterior. O Android pode encerrar processos abruptamente. Salve após uma criação importante.

Em **Menu → Transferir partida**, copie o código e guarde-o como texto. No destino copie o texto completo, use **Ler código da área de transferência**, confira o saldo e confirme. Use códigos próprios. A transferência depende do limite da área de transferência do sistema. A conversão foi testada em memória. A passagem entre dispositivos ainda precisa de teste.

## Reprodução do build Android

1. Instale o Godot padrão 4.8 estável e seus modelos oficiais pela opção de gerenciar modelos de exportação. Confira android_debug.apk, android_release.apk e version.txt na pasta 4.8.stable.
2. Instale OpenJDK 21, o Android SDK e as ferramentas de linha de comando do Google. No SDK Manager selecione Platform Tools, Command-line Tools (latest), Android SDK Platform 36 e Build Tools 36.1.0. Também é possível usar `sdkmanager "platform-tools" "platforms;android-36" "build-tools;36.1.0" "cmdline-tools;latest"`. Confira as licenças do SDK. O preset emprega o modelo pré-compilado, com Gradle desabilitado.
3. Configure Java SDK Path, Android SDK Path e a chave de depuração nas configurações do editor, em Export → Android. O editor pode criar uma chave local. Outra opção é executar `keytool -genkeypair -keystore debug.keystore -storepass android -alias androiddebugkey -keypass android -keyalg RSA -validity 10000 -dname "CN=Android Debug,O=Android,C=US"` fora do projeto. Nunca use essa chave para publicação.
4. No editor use Projeto → Exportar → Android → Exportar projeto com depuração. No Linux, com godot, unzip, apksigner e aapt no PATH, execute `build/android.sh Oficina-0.5.0`. A variável GODOT pode apontar ao executável 4.8. O resultado vai para ../builds. O projeto não contém chaves privadas. Uma chave diferente impede instalar por cima do APK entregue. Transfira o save antes de remover uma instalação anterior.
5. Confira com `apksigner verify --verbose Oficina-0.5.0.apk` e `zipalign -c -P 16 4 Oficina-0.5.0.apk`. Com depuração USB autorizada e aparelho conectado, use `adb install -r Oficina-0.5.0.apk`.
6. Para Linux instale o modelo Linux e rode `godot --headless --export-release Linux ../builds/Oficina-0.5.0.x86_64`.

## Organização e testes

- main.gd integra o estado, a mira, o tempo e os eventos. player controla movimento, câmera e raycasting. ui contém o HUD, menus e abertura.
- world cria a casa, bairro, NPCs, ciclo de vida e agrupamento gráfico. materials define catálogo e preços. construction contém inventário, transformações, montagem e modelos.
- tools reúne operações, reparos e modelos. electronics resolve a rede elétrica. economy avalia projetos e pedidos. save valida e grava. audio cria e toca efeitos.
- Após importar, rode `build/test.sh` no Linux. Os testes usam nomes de save exclusivos. Para capturas, `godot --audio-driver Dummy -s tests/render.gd` em uma sessão gráfica Linux grava PNGs em /tmp.
- Veja docs/PROGRESSO.md, docs/LICENCAS.md e os avisos de licença incluídos. A especificação disponível foi a íntegra da mensagem do solicitante, sem arquivo Markdown separado.

## Limites desta versão

- A instalação e o desempenho no aparelho Android continuam sem teste. Os testes de entrada são eventos sintéticos no Godot Linux. As cenas e o áudio são leves, com sombras desligadas inicialmente. Projetos muito grandes ainda podem causar quedas de desempenho ao reconstruir as peças.
- A montagem mantém as peças fixas por padrão. Há colisão por caixas, apoio vertical opcional e articulação de um ramo em passos de 90 graus. Não há tombamento por torque, transmissão completa de engrenagens nem simulação contínua de massa e atrito. O peso é calculado e exibido. O corte é central, a conformação altera dimensões e os furos são marcas persistentes. A bancada não executa usinagem volumétrica.
- Os circuitos são de corrente contínua, com até 68 nós e 20 iterações, baterias em paralelo, quedas fixas de diodo e LED e motor resistivo de 30 Ω. O capacitor usa integração numérica em passos de 50 ms, com resultados aproximados para variações rápidas. A lâmpada e o buzzer têm carga resistiva simplificada. A luz do LDR é ajustada manualmente. Ainda não há transistores nem relés. Os módulos elétricos foram ampliados para o toque. Os limites de segurança são regras da simulação, sem finalidade de orientar montagens reais. O catálogo e os modelos de ferramentas cobrem um subconjunto da especificação. Algumas ferramentas compartilham modelos, gestos ou sons. O painel representa o acesso às ferramentas do inventário.
- Há quatro serviços, três tipos de conserto, preparo direto de refeições e horários simplificados. O bairro tem limites, fachadas externas e garagem simples. Não há expansão estrutural automática da casa. Construções livres podem ocupar o espaço disponível.
- A interface está em português e usa paisagem. Nem todas as combinações de ferramentas, tamanhos de tela, versões de Android e rotas de menu foram testadas.
