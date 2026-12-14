# Open Workshop Simulator 0.3.1

Protótipo 3D offline em português. Projeto Godot 4.8 estável, GDScript e renderizador Compatibility. O jogo começa com 2.800 créditos, materiais, equipamentos e a oficina aberta. Não há ordem obrigatória para as atividades.

## Instalação

- **Android** — use Oficina-0.3.1.apk em um celular ARM com Android 7 ou mais recente e suporte ao OpenGL ES 3. Abra o APK no aparelho. Se o Android solicitar, permita a instalação para o aplicativo que abriu o arquivo. Esta é uma versão de depuração assinada para testes pessoais. O identificador é org.openworkshop.oficina. A versão 0.3 usa o mesmo certificado das versões 0.1 e 0.2 entregues aqui. Prefira atualizar sem remover os dados.
- **Linux x86_64** — extraia o arquivo ZIP, entre na pasta, execute `chmod +x Oficina-0.3.1.x86_64` se necessário e abra `./Oficina-0.3.1.x86_64`. O pacote de dados está incorporado.
- **Fonte** — extraia a pasta Oficina inteira. Importe project.godot no editor padrão Godot 4.8 e aguarde a importação dos recursos. Pressione F5. Main.tscn gera a casa e o bairro quando a partida começa. O editor 3D mostra o nó raiz antes da execução.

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

- O corte divide custo e massa entre metades. Acabamentos entram no custo. Cada união ou fio adiciona insumos uma vez.
- Desmontar devolve todos os insumos das ligações. Acabamentos ficam incorporados às peças. Ao recriar um recorte por modelo, o jogo consome uma unidade bruta inteira e inclui a sobra descartada no custo.
- O bônus de trabalho contabiliza operações e dificuldade, sem pagar tempo ocioso. O serviço de um morador soma um bônus à venda. Não há prazo.

## Salvamento

O jogo usa user://oficina.sav, user://oficina.bak e um arquivo temporário validado com SHA-256. Há salvamento manual, a cada 45 segundos ativos, ao suspender o aplicativo e ao sair pelo menu. Se o principal falhar, o carregamento tenta recuperar a cópia anterior. O Android pode encerrar processos abruptamente. Salve após uma criação importante.

Em **Menu → Transferir partida**, copie o código e guarde-o como texto. No destino copie o texto completo, use **Ler código da área de transferência**, confira o saldo e confirme. Use códigos próprios. A transferência depende do limite da área de transferência do sistema. A conversão foi testada em memória. A passagem entre dispositivos ainda precisa de teste.

## Reprodução do build Android

1. Instale o Godot padrão 4.8 estável e seus modelos oficiais pela opção de gerenciar modelos de exportação. Confira android_debug.apk, android_release.apk e version.txt na pasta 4.8.stable.
2. Instale OpenJDK 21, o Android SDK e as ferramentas de linha de comando do Google. No SDK Manager selecione Platform Tools, Command-line Tools (latest), Android SDK Platform 36 e Build Tools 36.1.0. Também é possível usar `sdkmanager "platform-tools" "platforms;android-36" "build-tools;36.1.0" "cmdline-tools;latest"`. Confira as licenças do SDK. O preset emprega o modelo pré-compilado, com Gradle desabilitado.
3. Configure Java SDK Path, Android SDK Path e a chave de depuração nas configurações do editor, em Export → Android. O editor pode criar uma chave local. Outra opção é executar `keytool -genkeypair -keystore debug.keystore -storepass android -alias androiddebugkey -keypass android -keyalg RSA -validity 10000 -dname "CN=Android Debug,O=Android,C=US"` fora do projeto. Nunca use essa chave para publicação.
4. No editor use Projeto → Exportar → Android → Exportar projeto com depuração. No Linux, com godot, unzip, apksigner e aapt no PATH, execute `build/android.sh Oficina-0.3.1`. A variável GODOT pode apontar ao executável 4.8. O resultado vai para ../builds. O projeto não contém chaves privadas. Uma chave diferente impede instalar por cima do APK entregue. Transfira o save antes de remover uma instalação anterior.
5. Confira com `apksigner verify --verbose Oficina-0.3.1.apk` e `zipalign -c -P 16 4 Oficina-0.3.1.apk`. Com depuração USB autorizada e aparelho conectado, use `adb install -r Oficina-0.3.1.apk`.
6. Para Linux instale o modelo Linux e rode `godot --headless --export-release Linux ../builds/Oficina-0.3.1.x86_64`.

## Organização e testes

- main.gd integra o estado, a mira, o tempo e os eventos. player controla movimento, câmera e raycasting. ui contém o HUD, menus e abertura.
- world cria a casa, bairro, NPCs, ciclo de vida e agrupamento gráfico. materials define catálogo e preços. construction contém inventário, transformações, montagem e modelos.
- tools reúne operações, reparos e modelos. electronics calcula as malhas. economy avalia projetos e pedidos. save valida e grava. audio cria e toca efeitos.
- Após importar, rode `build/test.sh` no Linux. Os testes usam nomes de save exclusivos. Para capturas, `godot --audio-driver Dummy -s tests/render.gd` em uma sessão gráfica Linux grava PNGs em /tmp.
- Veja docs/PROGRESSO.md, docs/LICENCAS.md e os avisos de licença incluídos. A especificação disponível foi a íntegra da mensagem do solicitante, sem arquivo Markdown separado.

## Limites desta versão

- A instalação e o desempenho no aparelho Android continuam sem teste. Os testes de entrada são eventos sintéticos no Godot Linux. As cenas e o áudio são leves, com sombras desligadas inicialmente. Projetos muito grandes ainda podem causar quedas de desempenho ao reconstruir as peças.
- A montagem mantém as peças fixas por padrão. Há colisão por caixas, apoio vertical opcional e articulação de um ramo em passos de 90 graus. Não há tombamento por torque, transmissão completa de engrenagens nem simulação contínua de massa e atrito. O peso é calculado e exibido. O corte é central, a conformação altera dimensões e os furos são marcas persistentes. A bancada não executa usinagem volumétrica.
- Os circuitos usam fontes de 6 V e caminhos simples com limites. Correntes em ramificações compartilhadas são aproximações. Capacitores, transistores, relés e dinâmica de fusíveis não foram implementados. O catálogo e os modelos de ferramentas cobrem um subconjunto da especificação. Algumas ferramentas compartilham modelos, gestos ou sons. O painel representa o acesso às ferramentas do inventário.
- Há quatro serviços, três tipos de conserto, preparo direto de refeições e horários simplificados. A casa não tem banheiro. O bairro tem limites, fachadas externas e garagem simples. Não há expansão estrutural automática da casa. Construções livres podem ocupar o espaço disponível.
- A interface está em português e usa paisagem. Nem todas as combinações de ferramentas, tamanhos de tela, versões de Android e rotas de menu foram testadas.
