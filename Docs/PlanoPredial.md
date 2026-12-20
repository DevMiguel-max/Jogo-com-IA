> Plano original da versão 0.5. As decisões de motor e os caminhos foram atualizados. O projeto ativo usa somente Unity. Veja o [estado atual](../README.md).

# Elétrica predial na Oficina 07

**Plano de implementação para Godot e Android.** As funções descritas aqui são propostas. O primeiro resultado jogável será entrar na garagem à noite, acender a luz no interruptor, provocar uma falha simulada, identificá-la no quadro, reparar o ponto e recuperar a iluminação. A oficina permanece utilizável durante toda a experiência.

## Cenário brasileiro e limites

O bairro fictício usa uma rede de corrente alternada de 60 Hz com cargas nominais de 127 V ou 220 V. Essa escolha representa um cenário brasileiro possível. Outras localidades têm distribuições diferentes. A primeira versão trata cada saída como um circuito radial com tensão eficaz nominal e retorno implícito. A alimentação da rua fica fora da área editável.

Na bancada, `electronics/circuit.gd` continua resolvendo os componentes de 6 V em corrente contínua. A instalação predial terá catálogo, conexões e cálculos próprios. Encaixes incompatíveis serão recusados antes de consumir itens. Para aproveitar uma luminária criada na oficina, uma expansão poderá oferecer uma fonte isolada virtual de 6 V com limite de potência. Ela fará a interface entre dois simuladores independentes.

**Limite de segurança.** O jogo só oferece conjuntos virtuais fechados e ações abstratas. Nenhuma edição de circuito energizado. Os diagnósticos vêm da interface simulada. A atividade não ensina intervenção em rede real e não comprova conformidade com a ABNT NBR 5410 ou qualificação segundo a NR-10. Antes de publicar material educativo, solicitar revisão de profissional habilitado no Brasil.

## Primeiro percurso jogável

1. **Encontrar o quadro.** Propor um quadro na parede da oficina voltada para o depósito, perto de `(-2,9 m, 1,5 m, 1,6 m)` no sistema de coordenadas X, Y, Z de `world/house.gd`. Validar alcance e espaço livre no mapa. Evitar a porta central, a chave inglesa e as criações salvas. Se houver conflito, oferecer outra posição na mesma parede.
2. **Inspecionar.** Tocar no quadro abre uma lista de cômodos com estado, potência e último evento. Selecionar Garagem realça no mundo a saída, o comando e a luminária. A loja tem alimentação independente. Uma lanterna gratuita funciona mesmo em blecaute.
3. **Projetar.** Ao tocar em Editar, o jogo isola o setor e confirma o bloqueio. Escolher pontos livres em parede e teto, arrastar a rota sobre a superfície e ajustar a grade. Uma prévia mostra extensão, itens em falta e preço. O editor evita janelas, portas, obstáculos e áreas indisponíveis. Cruzamentos visuais não criam ligações.
4. **Confirmar.** Validar topologia, compatibilidade, estoque, limites e espaço. Efetivar a instalação como uma operação indivisível. Cancelar devolve o estado anterior. Um rascunho inválido não consome itens nem altera a iluminação existente.
5. **Experimentar.** Sair da edição e usar o painel de testes do jogo. Operar o interruptor físico de parede e observar luz, som e consumo. Um controle opcional cria falhas em uma cópia da instalação. Os testes de pedidos usam essa mesma cópia, sem danificar a casa.
6. **Reparar ou ampliar.** O histórico explica qual setor parou e a grandeza anormal. No modo isolado, substituir o módulo defeituoso, revisar e liberar o setor. Recuperar itens íntegros ao desmontar. O sistema nunca religa sozinho depois de um disparo.

## Distribuição e comportamento

| Setor proposto | Cargas no mapa | Verificação pelo jogador |
|---|---|---|
| Garagem | Luminária nova e comando de parede | O comando altera só a luz da garagem |
| Casa | Quarto, cozinha e depósito com comandos independentes | Acender o quarto de dia e manter a cozinha apagada |
| Oficina | Iluminação geral e tomadas de teste em circuitos separados | Falha em uma carga de teste mantém a bancada iluminada |
| Frente | Luminária existente sobre a entrada | Alternar entre manual e acendimento ao anoitecer |
| Bairro | Loja e fachadas dos quatro moradores | Uma falha doméstica não apaga a loja nem altera outra residência |

Começar com a instalação herdada funcional. O modo automático reproduz o comportamento atual. Em modo manual, a luz depende da alimentação, da condição do módulo e do comando local. A luz do sol continua independente. As ferramentas portáteis permanecem disponíveis mesmo com o setor desligado.

Para cargas resistivas, estimar a corrente por potência nominal dividida pela tensão eficaz. Somar correntes apenas dentro de uma saída com tensão comum. Para motores, adotar corrente nominal fictícia de catálogo. Mostrar no quadro a soma em watts. Integrar energia em kWh usando o relógio do jogo e atualizar o acumulado antes de mudar as cargas. Não cobrar conta obrigatória. Deixar fator de potência, partida de motores, transitórios e equilíbrio de fases para outra etapa.

| Evento simulado | Efeito esperado | Como comunicar |
|---|---|---|
| Contato aberto ou lâmpada avariada | Só a carga afetada apaga | Identificar ponto sem corrente e manter estado do quadro |
| Sobrecarga persistente | Disjuntor do setor dispara após atraso de jogo | Exibir carga acumulada e aviso antes do disparo |
| Curto virtual | Disjuntor interrompe a saída no mesmo ciclo | Registrar causa e hora, sem calcular corrente infinita |
| Fuga de corrente | Dispositivo diferencial residual (DR) abre o grupo protegido | Exibir desequilíbrio independentemente do consumo total |
| Proteção ausente ou tensão incompatível | Bloquear a ativação desse projeto | Destacar incompatibilidade e preservar os demais setores |

Separar disjuntor, DR e presença de proteção à terra. Cada falha pertence a um ponto identificado. Um DR pode afetar várias saídas do mesmo grupo. Seu botão de teste virtual deve demonstrar isso sem criar um curto. Um disparo registra a causa até o jogador pedir rearme após a correção. Não acumular dano à saúde durante a leitura de um painel.

## Arquitetura e integração

| Área | Dados e responsabilidades propostos |
|---|---|
| `building_power/network.gd` | Estado separado por imóvel. Quadro, grupos de proteção, circuitos e pontos com IDs persistentes. Cada ponto registra cômodo, superfície, posição local, tipo, tensão nominal, potência, comando e defeito. Rotas guardam as extremidades, os vértices e o material consumido. |
| `building_power/simulation.gd` | Recalcular apenas setores alterados. Distinguir posição manual, isolamento de edição, falha ativa e disparo retido. Atualizar temporizadores e energia a cada 250 ms de jogo ativo. Tratar desligamentos imediatos no evento. |
| `world/house.gd` e `world/neighborhood.gd` | Converter a lista global de luminárias em um registro por ponto. Hoje `light_level` altera todas juntas e o material emissivo é compartilhado. Separar material por grupo comandado e excluir comandos móveis do agrupamento em `world/batch.gd`. |
| `ui/hud.gd` e `main.gd` | Reaproveitar mira e painel contextual. Mostrar ícone, texto e valor além da cor. Liberar joystick ao abrir o painel. Voltar cancela a rota em curso antes de fechar. Alternar entre lista e planta, sem exigir pinça para selecionar um ponto. |
| `materials/catalog.gd` e `construction/workshop.gd` | Categoria Predial com kits exclusivos. Permitir compra, armazenamento e recuperação pelo estoque existente. Usar ação Instalar em vez do posicionamento solto de peças. Serializar custo no item instalado e evitar contar a mesma rota duas vezes. |
| `save/validation.gd` e `save/archive.gd` | Bloco opcional `predial` com versão própria, estados dos comandos, temporizadores, consumo, falhas, disparos, custos e pedidos. Validar valores finitos, limites, referências e ausência de ciclos. Salvar apenas estado confirmado. Migrar partidas sem o bloco após validar o formato anterior, inclusive ao importar pelo código de transferência. |

O validador atual exige todas as chaves do esquema montado em `main.gd`. Incluir o novo bloco entre as chaves obrigatórias antes da migração rejeitaria partidas antigas. Nas primeiras versões, manter a leitura opcional e inicializar o imóvel herdado uma única vez. Usar o mecanismo de cópia de segurança existente e validar antes de substituir a partida.

## Pedidos opcionais e orçamento

Os pedidos prediais recebem identificadores próprios para coexistir com as encomendas atuais dos mesmos moradores em `economy/market.gd`. As casas hoje são fachadas. Começar com um painel de serviço externo e uma luminária visível em cada residência. Aceitar, desistir ou concluir um serviço não bloqueia a construção livre.

| Morador | Objetivo verificável | Bônus proposto |
|---|---|---:|
| Lia | A arandela da entrada responde ao interruptor e volta ao estado inicial | 450 |
| Caio | A falha de uma tomada de teste preserva a luz da garagem | 850 |
| Nina | A luz externa acende no ensaio de noite e apaga no de dia | 1.200 |
| Rui | Identificar fuga virtual, recuperar o grupo e passar no teste de DR | 1.600 |

O orçamento em créditos discrimina materiais, base mínima de 2,5 vezes o custo arredondada para cima, bônus e lucro. Exemplo para Lia com 24 de luminária, 12 de comando, 14 de módulos e 10 de rota. O custo de 60 gera base de 150 e pagamento de 600 com o bônus. Lucro de 540. Registrar o pagamento e a transferência dos componentes ao imóvel do cliente na mesma gravação. Impedir venda ou desmontagem posterior desses itens pelo jogador. A instalação na própria casa não gera pagamento.

## Etapas e critérios de aceitação

1. **Garagem isolada.** Criar quadro, interruptor e luminária. Verificar manualmente as duas posições de câmera, o toque e a iluminação ao meio-dia e à noite. Salvar, fechar e reabrir mantendo o estado.
2. **Proteções.** Cobrir todas as falhas da tabela com testes determinísticos. Verificar atraso apenas em sobrecarga, grupo do DR, recusa de rearme sob falha e recuperação sem afetar circuitos independentes.
3. **Construção.** Testar rota obstruída, cancelamento, compra insuficiente, desmontagem, edição durante pausa e rejeição de componentes de 6 V. Após dez ciclos de montagem e desmontagem, o estoque deve permanecer idêntico ao inicial.
4. **Economia e persistência.** Testar os quatro contratos, orçamento desatualizado e entrega repetida. Carregar uma partida anterior, recuperar arquivo corrompido, transferir o código e verificar posições, custos e disparos.
5. **Android.** Integrar os testes de lógica ao roteiro `build/test.sh`. Medir com 8 circuitos e 64 pontos, até quatro luzes locais dinâmicas próximas e emissão simples nas demais. Almejar 30 quadros por segundo sustentados por 15 minutos em aparelho de entrada. Comparar com o mesmo trajeto sem o módulo e registrar tempo de quadro, memória e aquecimento. Só publicar números medidos.

**Decisão de continuidade.** Expandir para ambientes internos dos vizinhos e cargas com comportamento variável após validar o ciclo completo da garagem e o desempenho em Android. Conservar a opção de simplesmente usar a oficina herdada.
