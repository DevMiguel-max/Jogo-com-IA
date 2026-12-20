# Open Workshop Simulator

**[Baixar APK Android 0.5.0 (62,9 MB)](https://github.com/DevMiguel-max/Jogo-com-IA/raw/refs/heads/main/builds/Oficina-0.5.0.apk)**

Protótipo de oficina 3D em português, para um jogador, com funcionamento offline. Requer Android 7 ou superior, processador ARM de 32 ou 64 bits e OpenGL ES 3. APK assinado para testes pessoais. A instalação em celular ainda não foi verificada.

Se o download não iniciar, abra [o arquivo no GitHub](builds/Oficina-0.5.0.apk) e selecione **Download raw file**.

Para começar, escolha **Menu → Bancada elétrica / 6 V → Campainha de bancada**. Coloque a montagem na mesa e toque em **Pressionar**. Use **Ampliar bancada** para medir cada peça.

![Circuito de 6 V com capacitor](imagens/capacitor.jpg)

## Oficina 07 • elétrica e eletrônica

A versão 0.5.0 mantém os salvamentos da 0.4.0 e acrescenta cinco montagens, dez componentes e uma câmera de medição. Os 19 módulos têm modelos próprios com marcações e terminais. O buzzer, o capacitor, o sensor de luz e o reostato respondem ao circuito.

**[Baixar o caderno para leitura offline em EPUB](https://github.com/DevMiguel-max/Jogo-com-IA/raw/refs/heads/main/Oficina-07.epub)**

- [Elétrica do zero](Oficina/docs/Eletrica.md) e [eletrônica desde o primeiro fio](Oficina/docs/Eletronica.md)
- [Modelos dos componentes](Oficina/docs/ModelosEletronicos.md) e [galeria](imagens/componentes.png)

### Planos para as próximas versões

| Plano | Primeira entrega proposta |
|---|---|
| [Elétrica predial](Oficina/docs/PlanoPredial.md) | Iluminação e diagnóstico de falha na garagem |
| [Interface móvel](Oficina/docs/PlanoInterface.md) | Controles e seleção de terminais por toque |
| [História e missões](Oficina/docs/PlanoHistoria.md) | Caderno da tia e encomendas opcionais |
| [Port para Unity](Oficina/docs/PlanoUnity.md) | Protótipo separado com uma luminária, salvamento e venda |

### Projeto e validação

- [Manual, controles e instruções de compilação](Oficina/README.md)
- [Projeto editável para Godot 4.8](Oficina/)
- [Licenças dos recursos](Oficina/docs/LICENCAS.md)
- [SHA-256 do APK](SHA256SUMS.txt)

## Novidades da 0.4.0

![Circuito em funcionamento e tubo sobre a bancada](imagens/eletronica.jpg)

- A oficina, a casa e o bairro receberam 68 modelos CC0 e seis texturas novas.
- A trena mede o conjunto. Massa, espessura da lâmina e desgaste afetam o trabalho. A avaliação mantém o mínimo de 2,5 vezes o custo dos materiais.
- A rede de 6 V calcula a corrente em circuitos paralelos. A luminária e o ventilador precisam funcionar com a chave para receber o bônus do serviço.
- Inclui correções de controles, colisões, movimentação de conjuntos, saldo e validação de partidas. A assinatura do APK permite atualizar a 0.3.1 sem desinstalar. Guarde uma cópia da partida em **Menu → Transferir partida**.
- [Ver capturas da versão para Linux](imagens/) e [consultar os testes](Oficina/docs/TESTES.log). A validação no celular continua pendente.
