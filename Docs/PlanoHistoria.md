> Plano original da versão 0.5. As decisões de motor e os caminhos foram atualizados. O projeto ativo usa somente Unity. Veja o [estado atual](../README.md).

# Oficina 07 • A noite das coisas consertadas

**Plano de história jogável e opcional.** A versão 0.4.0 já tem a introdução, a casa da tia, quatro moradores, pedidos e vendas. O caderno, as falas, os objetos de cena, os novos contratos e os desfechos abaixo ainda precisam ser implementados. As propostas usam o simulador de bancada de 6 V, inclusive os dez componentes da ampliação de eletrônica.

## O caderno da tia

Manter as cinco tomadas de “Um novo começo” e o botão de pular. Ao terminar, o personagem já pode construir. Quem abrir a escrivaninha do quarto encontra um caderno com sete marcas circulares na capa, como as deixadas por uma caneca. Na primeira página há um desenho da garagem, uma mesa comprida e uma anotação.

> Traga uma coisa quebrada e uma cadeira. Quem chegar de mãos vazias põe o café.
> Sábado, depois que os postes acenderem.

Há anos a tia reunia os vizinhos para fazer consertos ao anoitecer. O dono da casa agora decide se quer retomar o encontro, adaptar a ideia ou simplesmente usar a oficina. A cada entrega, o morador devolve uma lembrança, e um detalhe do desenho ganha cor. O rádio no quarto toca um trecho da música do encontro. A melodia deve ser original ou vir da trilha já licenciada.

**Entrada alternativa.** Falar com qualquer morador já dá acesso aos pedidos dele. A primeira entrega disponibiliza o caderno pelo menu mesmo sem passagem pelo quarto. Todas as encomendas implementadas ficam disponíveis desde o começo, em qualquer ordem, sem prazo ou requisito de compra. Aceitar, adiar, cancelar ou ocultar pedidos não afeta a oficina, os preços, a vizinhança ou o acesso aos projetos.

## As quatro vozes do bairro

| Morador | Motivo para participar | Primeira fala | O que muda na rua |
|---|---|---|---|
| Lia | Guardou os potes de parafusos da tia e quer reabrir a mesa de trocas. | “Ela sabia achar uma arruela pelo barulho do pote. Eu ainda preciso de etiquetas.” | Uma prateleira com potes aparece na garagem. |
| Caio | Montava as placas do encontro e ainda tem a caixa das letras. | “O sete caiu três vezes. Na quarta, ela me ensinou a fazer o suporte.” | A placa 07 ganha suporte e uma luz de bancada. |
| Nina | Aprendeu a ler diagramas no caderno e quer mostrar as experiências às crianças. | “Tem uma página que só faz sentido se você cobrir metade do desenho com a mão.” | Uma mesa exibe os experimentos aprovados. |
| Rui | Consertava rádios no quintal. Quer ouvir de novo a vinheta da oficina. | “Guardei o rádio porque o chiado foi a última coisa que funcionou.” | O rádio e o ventilador voltam à mesa do café. |

Essas alterações são propostas visuais cumulativas. Usar pontos reservados na garagem, sem colisão ou valor de revenda. Se o jogador ocupar o local com um projeto, conservar a criação dele e mostrar a lembrança no caderno.

## Primeiras quatro encomendas

Os quatro serviços simples de `economy/market.gd` continuam para partidas antigas. Os critérios narrativos abaixo são mais específicos e valem somente para quem escolher **Caderno → Encomendas**. Os objetos sugerem uma forma de cumprir cada pedido. Aceitar outras formas e materiais compatíveis quando atenderem ao mesmo uso. Valores na última coluna são adicionais à venda normal, em créditos.

| ID e entrega | Exemplo mínimo de construção | Critério a verificar | Bônus |
|---|---|---|---:|
| L1 · Prateleira de Lia | 1 tábua, 2 ripas, 2 parafusos, 1 lixa | Uma superfície horizontal com pelo menos 800 × 250 mm, dois apoios distintos unidos à superfície e acabamento nela. | 420 |
| C1 · Suporte de Caio | 2 barras de aço, 1 eletrodo | Duas peças de aço em ângulo de 90° com tolerância de 5°, unidas por solda, com ao menos um furo e já frias. | 850 |
| N1 · Luminária de Nina | 1 bateria, 1 interruptor, 1 resistor de 220 Ω, 1 LED amarelo, 4 fios | O LED conduz de 15 a 22 mA com a chave fechada e deixa de conduzir ao abrir. A chave e o resistor devem atuar no ramo da carga. | 1.250 |
| R1 · Ventilador de Rui | 1 bateria, 1 interruptor, 1 motor com hélice do modelo, 3 fios | A hélice gira com corrente entre 180 e 220 mA e para ao abrir a chave. | 1.050 |

Após a primeira encomenda, uma página solta aparece no caderno, seja qual for o morador. Há quatro assinaturas e uma frase escrita com outra caneta.

> A quinta cadeira fica para quem abrir a porta.

## Novos pedidos e objetos

Cada linha corresponde a **um conjunto** ou **uma peça reparada**. Os fios do exemplo consideram conexões com alicate e retorno à fonte. Soldar é opcional e o estanho consumido entra no custo. As cores dos LEDs indicam o objeto encomendado. A interface também deve informar o nome e o estado por escrito.

| ID · morador e objeto | Materiais do exemplo | Prova de funcionamento | Bônus |
|---|---|---|---:|
| L2 · Banco da quinta cadeira | 1 banco com travessa solta, 1 parafuso | Reparo registrado em `repaired`, banco nivelado. A chave de mão é reutilizável. | 520 |
| C2 · Luz da placa 07 | 1 bateria, 1 fusível, 1 interruptor, 1 lâmpada de 6 V e 0,6 W, 4 fios | Lâmpada acesa a 95–105 mA. Abrir a chave ou retirar virtualmente o fusível interrompe a corrente. | 1.400 |
| R2 · Rádio da garagem | 1 rádio com contato partido, 1 estanho | Reparo com ferro de solda registrado e resposta de teste do rádio restaurada. | 780 |
| L3 · Campainha de balcão | 1 bateria, 1 botão, 1 buzzer de 6 V, 3 fios | Buzzer desativado em repouso, ativo durante o pulso de 1 segundo e silencioso ao fim. Exibir também o resultado se o áudio estiver desligado. | 1.200 |
| N2 · Detector de sombra | 1 bateria, 1 LDR, 1 resistor de 470 Ω, 1 LED verde, 4 fios | Em série, a corrente no LED ultrapassa 3 mA com o LDR iluminado e cai abaixo de 0,1 mA coberto. Testar as duas posições no controle da peça. | 1.650 |
| R3 · Luz de sintonia | 1 bateria, 1 reostato de 1 kΩ, 1 resistor de 220 Ω, 1 LED azul, 4 fios | O controle varia a corrente de cerca de 12,7 mA para 2,3 mA entre 0 e 1 kΩ. Exigir queda de pelo menos 8 mA, sem sobrecarga em nenhum extremo. | 1.850 |
| N3 · O segundo escondido | 1 bateria, 1 interruptor, 1 resistor de 1 kΩ, 1 capacitor de 1.000 µF e 16 V, 4 fios | Partindo de capacitor descarregado e polaridade correta, fechar a chave. Tensão de 3,5–4,0 V em 1 s e acima de 5,5 V em 3 s. Rejeitar carga direta sem o resistor. | 2.100 |
| C3 · Mesa do encontro | 1 painel, 4 ripas, 4 parafusos, 1 tinta | Tampo pintado e quatro pernas fixadas em quadrantes diferentes. Os pés devem ficar no mesmo plano com diferença de até 10 mm. Aceitar o exemplo de mesa com acabamento feito depois. | 1.600 |

### O que o jogador escuta

- **Nina, ao receber o detector.** “Olha só. A página dizia ‘faça sombra’. Eu achava que era para desenhar uma árvore.” Ela encaixa a folha na contracapa. O contorno da árvore coincide com a janela da garagem.
- **Rui, quando o rádio toca.** “Espera o terceiro acorde.” Ouve-se uma batida fora do ritmo. “Era a sua tia batendo a colher na caneca.”
- **Caio, depois de fixar a placa.** “A oficina era o número sete da rua. As outras seis marcas foram os sábados que a gente precisou para arrumar aquela porta.”
- **Lia, quando chega o banco.** “Ficou firme. Agora falta decidir de que lado da mesa você quer sentar.”

As falas devem funcionar isoladamente. Quem ainda não consertou o rádio ou não leu o caderno recebe o contexto na própria conversa. Uma foto de cada objeto entregue acompanha a lembrança, com ícone de catálogo como alternativa leve.

## Encontro e desfechos

Na garagem, **Preparar encontro** abre uma prévia com os objetos disponíveis. Qualquer quantidade de entregas serve. A mesa e as cadeiras de reserva são adereços da reunião. Se o jogador quiser, pode exibir um projeto pessoal sem vendê-lo. A opção **Começar ao anoitecer** mostra quanto tempo passará e permite voltar atrás. Durante a cena, suspender calor, fome, desgaste e simulações de bancada. Restaurar o estado anterior ao encerrar, exceto o horário confirmado e a lembrança escolhida.

| Escolha livre | Cena curta, com opção de pular | Efeito permanente e reversível |
|---|---|---|
| Abrir a oficina ao bairro | Cada um traz um objeto. A câmera mostra um espaço vazio na bancada para o próximo visitante. | Placa “Sábado de consertos” e pedido rotativo opcional. |
| Montar uma exposição | O projeto favorito recebe uma etiqueta com nome escolhido pelo jogador e o custo registrado. | Foto da exposição no caderno. A peça continua na oficina. |
| Manter a casa como refúgio | Pela manhã, o jogador lê o último bilhete da tia enquanto o café fica pronto. | Mural recolhido e sugestões de missão silenciadas até reativação. |

Se o rádio foi entregue, a vinheta toca no final. Se foi entregue a campainha, o primeiro visitante a usa. Nenhuma escolha bloqueia as outras. O encontro pode ser repetido sem gerar pagamentos. A última página diz “Já tem cadeira. Traga o que quiser aprender.”

## Integração proposta e dependências

1. **Contratos e diálogo.** Criar um catálogo narrativo isolado com IDs estáveis, proprietário, falas, exemplos, condições e bônus. `world/neighborhood.gd` já possui os quatro moradores. `ui/arrival.gd` conserva a abertura. Usar o computador do quarto e o menu para acessar o caderno. Preservar a ação atual de abrir modelos.
2. **Estado e salvamento.** Adicionar campo opcional `story` com versão, pedidos aceitos, entregues, objetivo acompanhado, lembranças lidas e desfecho. Migrar partidas sem esse campo para coleções vazias. Validar tipos, IDs e ausência de duplicatas em `save/validation.gd`. Preservar `jobs` dos serviços simples. Cancelar libera o pedido e mantém peças e materiais com o jogador.
3. **Verificação dos objetos.** Consultar o conjunto de `workshop.group(id)`, o grafo de uniões e as transformações locais. Os testes de apoios, ângulos e nivelamento ainda precisam de validadores geométricos. Executar os testes elétricos em cópia isolada de peças e fios com uma nova instância de `electronics/circuit.gd`. Usar o passo de 0,05 s para o ensaio do capacitor, 20 passos até 1 s e 60 até 3 s. Simular o acionamento e a soltura do botão. Jamais alterar a carga, o estoque ou a saúde reais para avaliar uma proposta.
4. **Pagamento.** Adaptar a avaliação de `economy/market.gd` para escolher um único pedido compatível por venda. Mostrar o valor normal, bônus, lucro e peça que será retirada. Um pedido narrativo e um serviço comum não se acumulam no mesmo objeto. Revalidar a cotação e a disponibilidade antes de confirmar. Gravar retirada, crédito e conclusão na mesma cópia de estado validada por `save/archive.gd`. Se a gravação falhar, conservar o estado anterior. A lembrança não vale dinheiro e não entra na mochila.
5. **Cenografia.** Reutilizar modelos da garagem, do mobiliário e da bancada. Criar ilustrações do caderno, etiqueta de exposição, pontos de exibição e vinheta original. Só oferecer entradas completas ao jogador. Manter instalações prediais e reformas de rede em um plano separado.

**Exemplo econômico.** N1 usa 20 + 7 + 3 + 4 + 4 = 38 créditos em materiais. A base garantida é 95. Com o bônus de Nina, o preço alcança no mínimo 1.345 e o lucro chega a pelo menos 1.307 antes dos adicionais de qualidade, trabalho e complexidade. A venda normal continua disponível para projetos que não satisfazem a missão.

## Ordem de entrega e provas de aceite

- **Primeiro recorte.** Caderno, ação de Lia, L2 e N1 com validação, cotação e carregamento. Testar aceitação em ordem inversa, interrupção antes da venda, saldo mínimo, cancelamento, toque duplo e migração de uma partida anterior.
- **Segunda entrega.** Demais encomendas e lembranças. Para cada linha, testar um projeto válido e uma falha próxima. Entre os casos obrigatórios estão chave desviada por fio, fusível decorativo, LED invertido, LDR sem influência, reostato em curto, capacitor já carregado e mesa com um pé acima do chão. Mostrar o requisito que falhou e permitir nova tentativa sem taxa.
- **Terceira entrega.** Garagem, encontro e desfechos. Testar com zero, uma e todas as entregas. Colocar uma criação do jogador no espaço previsto para a exposição. Confirmar que continua intacta após pular a cena, repetir o encontro, salvar e recarregar.
