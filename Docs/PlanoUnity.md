> Plano original da versão 0.5. As decisões de motor e os caminhos foram atualizados. O projeto ativo usa somente Unity. Veja o [estado atual](../README.md).

# Port de Open Workshop Simulator para Unity

**Decisão proposta** — manter o jogo em Godot enquanto se mede um protótipo Android separado em Unity. O primeiro investimento deve responder a uma pergunta concreta. O mesmo celular consegue montar, testar, salvar e vender uma luminária em Unity com qualidade e desempenho pelo menos equivalentes aos do APK atual?

Este documento planeja a migração. A referência reproduzível é a versão Godot 0.4.0, commit `b06e054`. O Unity Editor e o Unity Hub não estavam no PATH no ambiente Debian 13 inspecionado. Nenhuma cena, conversão, medição ou compilação Unity foi executada.

No início do port, congelar também a versão 0.5.0 como referência. Acrescentar os 19 módulos de bancada, a carga persistente do capacitor, os cinco exemplos novos e a câmera de medição. Conferir os resultados de `tests/lab.gd` e `tests/components.gd` antes de substituir o APK Godot.

## 1. Viabilidade e compatibilidade

| Decisão | Aplicação ao projeto |
|---|---|
| Motor | Unity 6.3 LTS, série 6000.3, com suporte regular anunciado até dezembro de 2027. Ao iniciar, conferir novamente o ciclo de suporte, escolher a correção de segurança mais recente da série e fixar a versão exata em `ProjectSettings/ProjectVersion.txt`. |
| Licença | Unity Personal é gratuito para quem atende aos termos. O teto de finanças totais é US$ 200 mil nos 12 meses mais recentes. Para uma pessoa física desenvolvendo por conta própria, considerar o valor gerado em conexão com o uso da plataforma. Para prestação de serviços ou organização, conferir a definição específica nos termos. Revalidar a elegibilidade antes do port e de cada distribuição. Se exigir plano pago, manter Godot. |
| Desenvolvimento | Propor Ubuntu 24.04 x64 com GPU e driver compatíveis, Unity Hub e ativação do Editor. A preparação do editor e dos pacotes pode exigir internet. O jogo instalado deve funcionar sem conta, serviços online ou compras. |
| Android | A documentação da série 6000.3 estabelece Android 7.1 ou superior (API 25), ARM64 ou ARMv7 com NEON, OpenGL ES 3.0 ou superior e pelo menos 1 GB de RAM. O APK Godot 0.4.0 aceita API 24. Preservar uma versão Godot para jogadores com Android 7.0 e bloquear uma substituição geral enquanto alguém depender desse suporte. |

## 2. Primeira demonstração jogável

Criar o projeto em `UnityOficina/`, irmão de `Oficina/`, numa ramificação isolada. Versionar `Assets/` com arquivos `.meta`, `Packages/manifest.json`, `Packages/packages-lock.json` e `ProjectSettings/`. Excluir caches, builds temporários, dados de jogadores e chaves.

1. Importar uma bancada, uma furadeira e uma luminária montável. Posicionar a câmera junto à bancada e permitir andar, olhar e pegar a ferramenta com dois dedos simultâneos.
2. Comprar uma bateria, um interruptor, um resistor de 220 Ω, um LED amarelo e quatro fios. Montar livremente ou pelo exemplo. Conferir a previsão de encaixe e a baixa exata no estoque.
3. Ligar o interruptor e medir cerca de 18,2 mA. Desligar, confirmar corrente nula e medir 6 V nos contatos abertos. Religar e salvar.
4. Suspender e reabrir o aplicativo em modo avião. A lâmpada deve continuar ligada. Vender uma única vez e conferir o histórico do custo e do pagamento.
5. Repetir o percurso na versão Godot de referência, no mesmo aparelho, com a mesma resolução e sombras desligadas. Registrar vídeos, tempo até o primeiro controle, memória, tempo de quadro, tamanho e falhas dos dois APKs.

Somente passar à reprodução do bairro e do catálogo completo depois de aprovar a experiência acima e comprovar uma vantagem relevante, como menor custo de renderização ou melhor fluxo de autoria de cenas para a equipe.

## 3. Mapa de migração

Separar três conjuntos de código C# com arquivos de definição de assembly. O núcleo guarda o estado e aplica comandos sem depender da cena. A apresentação converte esse estado em imagens, áudio e controles. A camada de plataforma cuida de arquivos, toque, ciclo de vida e compilação. A entrega de uma venda, por exemplo, altera saldo e materiais em uma única operação válida, mesmo se o botão receber dois toques.

| Origem em Godot | Destino proposto e comportamento a preservar |
|---|---|
| `Main.tscn`, `main.gd` | Cena inicial com sessão única e carregamento de cenário. Separar passo de simulação e apresentação. Menus congelam o mundo sem bloquear a interface. |
| `player/controller.gd`, `ui/hud.gd`, `ui/arrival.gd` | CharacterController, câmera com pivô e Physics.Raycast. Input System e uGUI com área segura, escala de referência 1280 × 720, um identificador por toque e cancelamento ao perder foco. Reproduzir abertura pulável, primeira e terceira pessoa, zoom, atalhos e menus. |
| `materials/catalog.gd`, inventário de `construction/workshop.gd` | Catálogo editável por ScriptableObject. Gerar cópias dos dados mutáveis por partida. Manter unidades em metros, quilogramas e créditos, preços, densidades, desgaste e estoque de retalhos. |
| `construction/workshop.gd`, `patterns.gd`, `profiles.gd` | Grafo de peças e uniões por ID. Prévia em camada separada e consulta orientada de caixas com exclusão do próprio conjunto. Preservar grade, contato, rotação local, articulações, apoio, cópia e desmontagem. Reproduzir o afastamento de 2 mm e comparar a tolerância de colisão de 98,5% com PhysX. |
| `tools/` | Prefabs dos modelos empunhados, ações e consertos em classes C#. Aplicar corte, perda de massa, custo, calor e proteção antes de disparar efeitos. |
| `electronics/` | Portar a análise nodal em precisão dupla. Preservar terminais 0 e 1, proteção, polaridade, leituras e limites da rede. Gerar malhas de cabos e atualizar LED, rotor e demais atuadores somente com o resultado do circuito. |
| `economy/market.gd` | Reproduzir orçamento com custos fracionários, arredondamento da base para cima, bônus por função e serviço. Revalidar a cotação na confirmação e remover o projeto uma única vez. |
| `world/`, `audio/sound.gd` | Reconstruir casa e bairro a partir de uma lista de objetos, transformações, volumes e ações exportada pelo Godot. Preservar vida, comida, clima, moradores e horários. Usar AudioMixer, fontes reutilizáveis, OGG e sons sintetizados convertidos em WAV ou gerados em C#. |
| `save/archive.gd`, `save/validation.gd` | Adaptador para transferir partidas e armazenamento local versionado conforme a seção seguinte. |

Congelar uma segunda referência no início do port para incluir os componentes adicionados depois da 0.4.0. Registrar os IDs, parâmetros, estados persistentes e resultados dos respectivos testes. Abranger botões momentâneos, resistências variáveis, emissores de cores diferentes e carga de capacitor conforme a implementação validada. Novos projetos de elétrica predial e missões só entram no contrato quando existirem no jogo de referência.

## 4. Modelos, escalas e desempenho

- Reaproveitar os 68 arquivos GLB de equipamentos, mobiliário e bairro, mais os recursos de [LICENCAS.md](LICENCAS.md). Avaliar o pacote oficial glTFast no Editor e fixar uma versão compatível. Converter em prefabs locais. Excluir `.godot/` e arquivos `.import`. Conferir licenças dos pacotes Unity e conservar os créditos de autores e adaptações.
- Conservar um metro por unidade. Para transformações numéricas extraídas do mundo Godot, converter posição por `(x, y, -z)` e rotação por `S R S`, com `S = diag(1, 1, -1)`. Não refletir novamente os vértices que o importador já converteu. Conferir com uma chave assimétrica, um letreiro, o lado dos polos e uma porta. Para malhas geradas manualmente, revisar normais, ordem dos triângulos e tangentes.
- Verificar todos os modelos com malha, material e volume válidos. Comparar capturas equivalentes às de `tests/render.gd`. Conferir orientação, escala, texturas, cor das folhas, transparência, iluminação noturna e visibilidade das 20 ferramentas durante a troca de câmera.
- Começar com URP em modo Forward, OpenGL ES 3, sombras opcionais, poucas luzes sem sombras e texturas ETC2. Testar Vulkan em perfil separado. Agrupar objetos fixos por malha e material, separar interativos, limitar partículas, reutilizar cabos e prévias e refazer apenas conjuntos alterados. Medir antes de ampliar a qualidade.

## 5. Como levar as partidas

O arquivo local da 0.4.0 contém 32 bytes de SHA-256 seguidos do estado binário de Variant do Godot. O código da área de transferência usa Base64 do resumo mais os bytes comprimidos com DEFLATE. O Unity não interpreta automaticamente nenhum dos dois formatos.

1. **Exportação pelo Godot.** Manter o leitor atual e adicionar, numa versão de transição, exportação de dados validados em JSON UTF-8 com versão, versão do catálogo, sistema de coordenadas e resumo de integridade. Disponibilizar arquivo pelo seletor do Android para partidas maiores. Preservar o salvamento e o código antigos.
2. **Contrato.** Representar IDs inteiros como campos em listas de registros. Separar o nome exibido do identificador persistente. Mapear os nomes antigos, inclusive acentos. Registrar posição, orientação como três colunas da base, tamanho, massa original, custo, acabamento, furos, calor, estado elétrico, conexões com terminais e insumos, retalhos, modelos e próximo ID. Incluir mochila, estoque, ferramentas, proteção, serviços, dinheiro, relógio, vida, fome, câmera e ajustes.
3. **Importação no Unity.** Selecionar o arquivo explicitamente. Limitar tamanho, profundidade e quantidades. Verificar versão, resumo, valores finitos, IDs únicos, terminais, integridade das ligações e soma dos insumos dos modelos. Recusar tipos desconhecidos com diagnóstico. Exibir saldo e contagens antes de confirmar em um novo espaço. Recalcular circuitos e encontrar posição livre se houver obstáculo.
4. **Gravação.** Usar `Application.persistentDataPath`, arquivo temporário relido e validado e cópia anterior recuperável. Testar troca de arquivos interrompida. Gravar após operações relevantes, ao pausar e a cada 45 segundos ativos. Evitar depender do encerramento do processo pelo Android.
5. **Retorno seguro.** Manter o pacote Godot e sua partida intactos durante o piloto. Até validar uma importação inversa, o progresso criado no Unity fica somente nele. A migração deve ser repetível sem duplicar materiais.

## 6. APK e validação em aparelho

Pelo Unity Hub, instalar Android Build Support com os módulos de SDK, NDK e OpenJDK da correção escolhida. A documentação 6000.3 indica SDK 35, NDK r27c e OpenJDK 17 para desenvolvimento. Conferir a matriz da correção instalada e testar a API alvo 36 da referência Godot separadamente. Isolar as dependências das ferramentas de compilação do Godot.

Em Build Profiles, preparar Android, IL2CPP, ARM64 e ARMv7 com NEON. Usar paisagem e APK único com dados locais, sem AAB, pacotes de conteúdo remoto ou serviços de análise. O piloto usa `org.openworkshop.oficina.unitypilot` e chave própria fora do repositório. Jamais substituir o APK Godot por engano. Uma eventual atualização do pacote original exigiria o mesmo identificador, certificado compatível, código de versão maior que o instalado e migração comprovada antes da troca.

Produzir um APK de diagnóstico para o Profiler e outro sem Development Build para aceitação. Registrar versão do editor, dependências, commit, certificado e SHA-256. Conferir manifesto e permissões com aapt, assinatura com apksigner e alinhamento com zipalign. Instalar via ADB, verificar inicialização offline, suspensão, retomada, Voltar, troca de foco, armazenamento cheio e atualização sobre outra versão do piloto. Testar em aparelhos físicos de entrada e intermediário, incluindo ARMv7 se distribuído.

## 7. Etapas e critérios de decisão

| Etapa | Evidência exigida para avançar |
|---|---|
| A. Referência | Exportar casos de teste e capturas da versão Godot fixada. Registrar o desempenho nos celulares selecionados e confirmar licença, ferramentas e cobertura de aparelhos. |
| B. Piloto | APK separado completa o percurso da luminária sem rede. Comparação mostra uma vantagem justificável para bancar a reescrita. |
| C. Núcleo | Testes Edit Mode reproduzem inventário, corte, operações, redes, modelos e mil orçamentos. Nenhuma venda paga menos que `ceil(2,5 × custo)`. |
| D. Mundo | Testes Play Mode reproduzem as 14 suítes de referência e as extensões posteriores. Caminhada até a loja, ações do bairro, controles simultâneos e serviços passam. Revisão visual das 31 vistas de referência. |
| E. Transferência | Importar partidas vazia, avançada, com circuito ligado, com peças giradas e com retalhos. Recusar arquivo truncado e ligação inválida. Preservar saldo, estoque, rotações e IDs após três ciclos de gravação e recuperação. |
| F. Distribuição | Ensaios de 20 minutos com bancada ocupada, rua, chuva e noite. Medir tempo de quadro no percentil 95, uso máximo de memória, carga térmica e tempo de abertura. Verificar que o aplicativo não perde controles nem partidas. |

**Casos numéricos obrigatórios.** O tubo de 1,15 m pesa cerca de 4,85 kg. Após o corte com arco de serra, a massa das metades mais o sulco de 1 mm deve fechar a conta e os custos devem somar 13 créditos. Em `tests/electric.gd`, dois LEDs com resistor compartilhado recebem 9,1 mA cada e o motor em paralelo consome 200 mA. A chave fechada conduz 218,2 mA. O serviço de Nina deve recusar uma chave desviada por um fio.

**Metas propostas, ainda sem medição.** No aparelho de entrada, buscar percentil 95 de até 33,3 ms por quadro. Com o mesmo cenário, admitir no máximo 15% de aumento da memória de pico e do tempo de abertura sobre o Godot. Qualquer perda de dados, duplicação de dinheiro, restrição nova de acesso, exigência de serviço pago ou falha crítica de controle suspende a troca. Se o port não justificar a manutenção, conservar o APK Godot e reaproveitar os testes e o formato de transferência.

## Referências oficiais consultadas

- [Versões e período de suporte](https://unity.com/releases), [Unity Personal](https://unity.com/products/unity-personal) e [termos do Editor](https://unity.com/legal/editor-terms-of-service/software).
- [Sistemas e hardware compatíveis](https://docs.unity3d.com/6000.3/Documentation/Manual/system-requirements.html), [dependências Android](https://docs.unity3d.com/6000.3/Documentation/Manual/android-sdksetup.html) e [geração do APK](https://docs.unity3d.com/6000.3/Documentation/Manual/android-BuildProcess.html).
- [Armazenamento persistente](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Application-persistentDataPath.html) e [importação de glTF com glTFast](https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.14/manual/index.html).
