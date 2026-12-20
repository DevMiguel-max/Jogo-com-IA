> Plano original da versão 0.5. As decisões de motor e os caminhos foram atualizados. O projeto ativo usa somente Unity. Veja o [estado atual](../README.md).

# Interface móvel da Oficina 07

**Plano para o Godot, em paisagem.** O objetivo é permitir que alguém monte e teste uma luminária sem perder de vista os fios, mesmo com a outra mão no joystick. Estas mudanças de interface são propostas para uma próxima versão.

A versão 0.5.0 já introduz a câmera ampliada da bancada, seleção de componentes por toque e monitor de medições. Esses controles são o ponto de partida para o redesenho geral. A galeria contém capturas da versão atual.

## O que mudar primeiro

A [captura com a furadeira](https://github.com/DevMiguel-max/Jogo-com-IA/blob/v0.4.0/imagens/furadeira.jpg) mostra a ferramenta sobre a área de ações, uma faixa de identificação de 560 unidades no meio da bancada e cinco grupos no topo. A [vista da bancada](https://github.com/DevMiguel-max/Jogo-com-IA/blob/v0.4.0/imagens/eletronica.jpg) mostra como os bornes são pequenos. Em `ui/hud.gd` da versão 0.4.0, o posicionamento abre 15 comandos, os painéis medem 940 × 630 e os quatro atalhos são fixos. Escolher dois terminais exige abrir duas fichas de peças. O primeiro corte deve resolver esses problemas antes de mudar a arte.

### Proposta de tela de exploração

```text
┌─────────────────────────────────────────────────────────────────────┐
│ Vida 100   Saciedade 91      $ 2.800   08h30 ☀      Mochila    Menu │
│                                                                     │
│                   área livre para olhar e ampliar                   │
│                                  +                                  │
│                           Bateria 6 V · #1                          │
│                                                         Câmera      │
│    ◉                                 ferramenta          Pular      │
│            Trena   Serrote   Alicate   Mais        Usar   Inspecionar│
└─────────────────────────────────────────────────────────────────────┘
```

- **Explorar.** Exibir vida e saciedade com número e barra, saldo e hora. Encolher o rótulo da mira à largura do texto. Escondê-lo na ausência de alvo. No mesmo botão, trocar “Inspecionar” por “Conversar”, “Comprar”, “Dormir” ou “Abrir armário”, conforme a ação resolvida por `main.gd`. Exibir desgaste na ferramenta ativa. A opção “Mais” permite trocar os atalhos mantendo quatro posições no modo largo.
- **Construir.** Substituir os atalhos por “Mover”, “Girar” e “Encaixar”. Manter “Cancelar” e “Colocar” fixos. Dentro de Mover ou Girar, mostrar apenas X/Y/Z, −, + e o passo atual. Oferecer 50, 10 e 5 mm ou 90°, 15° e 5°. Em Encaixar, oferecer grade, centro e alinhamento à referência. Identificar a referência pelo número. Desabilitar Alinhar sem referência. Não deslocar a peça ao mudar de aba. Combinar a cor da prévia com “Livre” ou “Ocupado”. Ao colidir, indicar qual obstáculo impede a colocação.
- **Trabalhar.** Ao mirar, oferecer apenas a ação da ferramenta e a ficha da peça. O cartão lateral mostra dimensões, massa, calor, estado, número de peças e abas “Montar”, “Testar”, “Vender”. Fazer “Desmontar tudo” pedir confirmação e listar o que volta ao estoque. Ao voltar, preservar o alvo se continuar acessível. Afastar o modelo na mão ou escondê-lo durante ajustes finos.
- **Pedidos.** Acompanhar só um objetivo escolhido, por exemplo “Nina · falta testar a chave”. A mensagem ocupa uma linha recolhível sob o topo e desaparece ao construir. Aceitar, recusar e acompanhar são ações distintas. Depende do [plano de história](PlanoHistoria.md).

## Medidas e adaptação

Usar o espaço lógico de `project.godot` (1280 × 720, `canvas_items`, `expand`). Converter a área segura retornada por `DisplayServer.get_display_safe_area()` para as coordenadas do HUD usando a transformação inversa da janela e do viewport. Recalcular ao mudar tamanho, escala, barras de navegação ou teclado. Intersectar com a área visível e usar o viewport se a plataforma não informar recortes.

| Elemento | Referência em unidades lógicas | Regra para telas menores |
|---|---|---|
| Margens e espaçamento | 24 externas e 12 entre ações | Preservar recortes, reduzir margens a 12 |
| Alvos comuns e ação principal | 96 × 96 e 176 × 104 | Garantir pelo menos 48 dp efetivos no Android, inclusive em botões de ícone |
| Texto de leitura e título | 26 e 34 | Permitir 100%, 125% e 150%, quebra de linha e rolagem vertical |
| Joystick | Raio de 76, ajustável de 54 a 105 | Preservar a faixa salva e permitir espelhar os controles |
| Ficha de peça | Largura 400 a 480, altura útil menos margens | Se ocupar mais de 40% da área útil, abrir por baixo com duas alturas |
| Menu, estoque e loja | Até 1080 de largura, 90% da altura útil | Coluna única, rodapé e cabeçalho fixos, lista rolável |

Medir a área de toque em pixels físicos com a densidade do Android e a transformação da tela. Por exemplo, em 1280 × 720 com densidade 2, 96 pixels correspondem a 48 dp. Em aparelhos com outra razão, aumentar a área e recolher ações secundárias se necessário. Trocar o relógio e o clima por uma linha no menu quando a soma das larguras mínimas não couber. Manter livre de botões a região central de 46% da largura por 45% da altura em exploração. Testar o alcance com polegares em um aparelho real.

## Bancada de 6 V

1. **Selecionar.** Com Alicate ou Ferro de solda, tocar “Ligar fios”. Preservar uma vista aproximada da montagem. Projetar os bornes com a câmera, ocultar os encobertos e ampliar só o alvo de toque. Se dois alvos se sobrepuserem, abrir uma lista com número da peça e nome do terminal. Como alternativa, oferecer a mesma lista sem depender da mira.
2. **Identificar.** Mostrar + e − na fonte e no capacitor, A e K nos LEDs e diodos, entradas 1 e 2 nas peças sem polaridade. No reostato, indicar o cursor e o extremo usado. A cor identifica o borne físico, sem impor polaridade a um resistor. A ordem lógica permanece a dos pinos 0 e 1 de `construction/workshop.gd`.
3. **Conectar.** Após o primeiro toque, mostrar “Bateria #1 · + → escolher destino” com cabo provisório, distância e “Cancelar fio”. No destino, prever 1 fio e, para solda, 1 estanho. Recusar a mesma peça, duplicata, mais de 3 m, ferramenta gasta ou estoque insuficiente sem cobrar. Preservar o primeiro borne em erro corrigível. A confirmação bem-sucedida reduz o estoque uma vez. Remover só o fio escolhido deve devolver os materiais registrados naquele vínculo, sem desmontar o resto.
4. **Medir.** Com Multímetro, fixar um cartão curto com a leitura de `electronics/circuit.gd`, incluindo unidade e estado. Exemplo para bateria de 6 V, resistor de 220 Ω e LED amarelo em série, “LED #4 · 2,00 V · 18,2 mA”. Ao abrir a chave, indicar corrente zero. Distinguir circuito aberto, polaridade invertida, fusível desarmado e sobrecarga. Exibir a última leitura válida identificada como tal se a simulação estiver pausada.
5. **Experimentar.** No LDR, oferecer “Cobrir” e “Iluminar”. No reostato, ajustar de 0 a 1 kΩ e mostrar o valor. No botão, exibir o segundo de fechamento com uma barra. Duplicar o som do buzzer com um ícone e texto. No capacitor, mostrar tensão e tendência de carga ou descarga. Atualizar números até 10 vezes por segundo, sem reconstruir a cena a cada leitura.
6. **Sair.** Voltar cancela primeiro o fio provisório e depois fecha a bancada. Se a peça sumir, limpar a seleção. Ao sair de alcance, restaurar a câmera e os comandos anteriores. A bancada interativa precisa de estado próprio. Uma janela comum ativa `ui.modal`, que interrompe a simulação em `main.gd`. Manter o tempo dos ensaios ativo apenas durante o teste e parar tudo ao pausar ou perder foco.

## Comprar, guardar e vender

Preservar a busca, a categoria e a rolagem ao selecionar um item. Mostrar “Mochila 3 · Armário 5” e quanto sobrará após a transferência. Na loja, quantidade 1, 5, 10 ou definida pelo jogador. Para 5 tábuas de 12 créditos, mostrar “Comprar 5 por $ 60 · saldo após compra $ 2.740” se houver $ 2.800. Pedir confirmação do lote, validar de novo o saldo e impedir cobrança por toque duplo.

Na venda, destacar preço e lucro líquido em linhas distintas. Mostrar material consumido, base garantida de 2,5 vezes o custo, adicionais e nome do serviço. Oferecer “Manter projeto” e “Confirmar venda”. Impedir venda com cotação alterada. Ao vender uma encomenda narrativa, mostrar o destino do objeto e oferecer salvar o modelo antes da entrega.

## Acessibilidade e entrada

- Conservar a paleta. Em fundo opaco, branco sobre `#162E39` tem contraste calculado de 14,15 para 1 e `#172C35` sobre `#FFBC55` de 8,68 para 1. Verificar no render final pelo menos 4,5 para 1 em texto comum e 3 para 1 em contornos. Usar nomes, formas e tracejados junto das cores. Oferecer redução de movimento, dicas persistentes e vibração desligável.
- Atribuir cada toque pelo identificador a um único controle até soltar ou cancelar. Isolar a pinça do joystick. Evitar o clique de mouse emulado após toque. Ao entrar em um menu, perder foco ou suspender, chamar `reset_gestures()`. Voltar do Android e Esc devem seguir a mesma pilha de telas.
- Trocar `FOCUS_NONE` por foco navegável nos painéis. Definir nome, ordem e descrição de ações. Incluir leitura das unidades, campo de texto focalizado acima do teclado e alternativa por botões a arrastar, pinçar ou manter pressionado. Validar a navegação assistiva na exportação antes de afirmar suporte a leitores de tela.

## Entregas e critérios de aceite

| Ordem | Mudança proposta | Como provar que funciona |
|---|---|---|
| 1 | Extrair tema, área segura, HUD e comandos de `ui/hud.gd`. Salvar preferências opcionais com valores padrão. | Reabrir partida antiga e alternar mãos. Verificar recortes, fonte grande e controles sem interseções em 1280 × 720, 1440 × 648, 2340 × 1080 e 1024 × 768. |
| 2 | Separar construção, inspeção e estoque. Manter regras em `workshop.gd` e `market.gd`. | Andar, olhar e usar ferramenta juntos. Posicionar por passos de 5 mm. Cancelar sem consumir. Simular teclado, saldo insuficiente, compra dupla e venda recusada. |
| 3 | Acrescentar seleção de pinos, teste em tempo real e remoção de um fio. | Montar, abrir e fechar a luminária. Tentar fio repetido e cabo longo. Confirmar contagens antes e depois. Pausar durante o pulso e verificar a retomada. |
| 4 | Integrar pedidos, refinar desempenho e executar teste físico Android. | Testar serviço, salvamento, interrupção de aplicativo e retorno ao jogo. Comparar o tempo por quadro com e sem painel na mesma bancada. Alvo de 30 fps no aparelho de referência a definir. |

Expandir `tests/touch.gd`, `tests/mobile.gd` e `tests/regression.gd` com controles nomeados e asserções de geometria. Substituir coordenadas fixas por centros de botões obtidos após o layout, mantendo um teste independente de toque perto das bordas. Capturar as mesmas telas em `tests/render.gd`. Registrar modelo do aparelho, versão do Android, densidade e falhas reproduzíveis. As metas acima ainda exigem implementação e validação.
