# Open Workshop Simulator · Oficina 07

**0.6.0 em validação** · Unity 6.3 LTS · C# · Android em paisagem · um jogador, offline

Abra a pasta [UnityOficina](UnityOficina) no Unity Hub com o Editor **6000.3.31f1**. Abra `Assets/Scenes/Oficina.unity` e pressione Play. O objeto Oficina cria a casa, o bairro, o personagem e a interface ao iniciar. Os arquivos em `Assets/Resources` já estão convertidos. O jogo usa o renderizador integrado, entrada clássica e módulos da Unity.

A versão atual contém apenas o projeto Unity. O [APK anterior](https://github.com/DevMiguel-max/Jogo-com-IA/releases/tag/v0.5.0) e os [fontes antigos](https://github.com/DevMiguel-max/Jogo-com-IA/tree/v0.5.0) ficaram na versão 0.5.0.

## Primeiros projetos

- Arraste a área livre para olhar, use o joystick para andar e mire no centro para interagir. A mochila permite equipar ferramentas e arrastar materiais para uma superfície. Ajuste o encaixe, a grade, a rotação e a posição antes de colocar.
- Comece com uma tábua e dois apoios. Marque uma referência, encoste a outra peça e use a ferramenta de união. Na ficha da peça, guarde o modelo, desmonte ou consulte a avaliação antes de vender. A base é o custo dos insumos multiplicado por 2,5 e arredondado para cima. Há adicionais por acabamento, trabalho, complexidade, funcionamento e encomendas.
- Em **Menu → Bancada de 6 V**, experimente a luminária, altere o interruptor e observe o monitor. Use alicate ou ferro de solda para interligar bornes. A **Rede da casa** simula sete setores, proteção, consumo, falhas e serviços. As tensões e os procedimentos são uma simulação para o jogo. Não use como guia de instalação real.
- Consulte o **Caderno** para conhecer os vizinhos. As encomendas e os três finais são opcionais. A loja fica do outro lado da rua. Ajuste sensibilidade, tamanho do controle, contraste, atalhos e som em **Preferências**.
- No computador use WASD, botão direito para olhar, roda para aproximar, espaço para pular, E para interagir ou confirmar posição, F para usar ferramenta, I para mochila, 1–4 para atalhos, R para girar a prévia, V para câmera e Esc para voltar.

## Partidas

O aplicativo usa `Application.persistentDataPath/oficina.v1`, gravação temporária validada, cópia .bak e salvamento automático a cada 45 segundos de jogo, ao perder foco e ao sair. Em **Menu → Transferir partida**, guarde o código fora do celular antes de desinstalar.

O pacote Android `org.openworkshop.oficina.unity` é separado para preservar a instalação anterior. Para migrar, exporte o código na 0.5.0, importe no menu de transferência e confira o resumo antes de confirmar. Há teste de leitura com uma partida de exemplo, pendente a verificação entre aplicativos num aparelho.

## Gerar APK

1. Instale o módulo Android Build Support da mesma versão, com SDK, NDK e OpenJDK do Hub. Ative a licença Unity adequada, inclusive Personal para quem for elegível.
2. Em **File → Build Profiles** ative Android. Execute **Oficina → Verificar projeto** e **Oficina → Gerar APK**. A saída prevista é `BuildsUnity/Oficina-Unity.apk` na raiz do repositório. O perfil usa IL2CPP para ARM64 e ARMv7, GLES 3, API mínima 25 e assinatura local de teste. Guarde a mesma chave para atualizar o aplicativo sem desinstalar.
3. Alternativa em Linux com o Editor fechado, bash, unzip e ferramentas do SDK disponíveis.

```sh
export UNITY_EDITOR="$HOME/Unity/Hub/Editor/6000.3.31f1/Editor/Unity"
./Checks/android.sh
adb install -r BuildsUnity/Oficina-Unity.apk
```

O script exige uma nova saída, testa o ZIP, verifica as bibliotecas nativas das duas arquiteturas e executa apksigner. O log fica em `BuildsUnity/Android.log`. Só instale depois de o script concluir com êxito.

## Verificação e organização

```sh
dotnet run --project Checks/Checks.csproj
python3 Checks/assets.py
dotnet build Checks/Compile.csproj -p:UnityManaged="$(dirname "$UNITY_EDITOR")/Data/Managed/UnityEngine"
```

- [Core](UnityOficina/Assets/Scripts/Core) contém o estado e as regras em C# puro. [Play](UnityOficina/Assets/Scripts/Play) integra essas regras à cena, câmera, controles, som, ambiente e persistência. [Editor](UnityOficina/Assets/Editor) contém a exportação.
- [Modelos](Modelos) guarda os 68 originais GLB usados pelo conversor offline `python3 Checks/models.py`. Os componentes da bancada são gerados por `Modules.cs`. Veja as [licenças](Docs/LICENCAS.md) e o [registro de validação](Docs/PROGRESSO.md).
- Os testes usam .NET 8 e Python 3. A checagem de compilação inclui o código de jogo e exclui scripts exclusivos do Editor. A importação no Unity, renderização, desempenho, multitoque e APK permanecem pendentes.
