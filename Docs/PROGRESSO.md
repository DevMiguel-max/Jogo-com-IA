# 0.6.0 · Registro do port

| Etapa | Resultado observado |
|---|---|
| Referência | O código e a distribuição anteriores permanecem na tag v0.5.0. |
| Componentes e projetos | Seis suítes executadas no .NET 8, com testes de bancada, rede predial, importador legado, validação, história e oficina. Incluem cortes, solda, montagem, recuperação, 12 entregas, 3 finais e 1.000 cotações. |
| Recursos | 68 modelos convertidos. O verificador confere índices, mapas quando presentes, GUIDs e os vínculos da cena e do script de entrada. |
| Integração | Scripts de jogo compilados em C# 9 para netstandard2.1 com referências UnityEngine.Modules 6000.3.31 do feed nuget.bepinex.dev. Essas referências foram usadas apenas na checagem e não fazem parte da distribuição. |
| Android | O script de build parou na verificação do executável. Faltam o Editor 6000.3.31f1 e Android Build Support. A instalação pede aproximadamente 12,7 GB para ambos, acima dos 1,9 GB livres no volume de 7,9 GB. Sem APK Unity, execução no Editor ou teste em aparelho nesta rodada. |

A construção usa volumes simplificados, grupos fixos e apoio por gravidade sob comando. Os furos são marcas na peça com contagem no estado. A bancada usa modelos elétricos didáticos, o LDR recebe uma iluminação ajustável e as rotas prediais usam posições predefinidas. Os vizinhos seguem rotinas curtas. A equivalência completa com a experiência anterior ainda precisa de validação em jogo.

## Próxima verificação no motor

1. Importar no Editor, executar o verificador e conferir o Console, materiais, áudio, câmera de introdução e leitura do save por JsonUtility.
2. No telefone, caminhar enquanto gira a câmera e usa uma ferramenta. Repetir com mão esquerda, texto ampliado, diferentes proporções e recorte de tela.
3. Comprar em lote, guardar, retirar, posicionar, cortar uma tábua, unir peças, duplicar e vender. Comparar saldo e estoque após reiniciar.
4. Ligar a luminária e um motor, alterar a fiação, visualizar a corrente, simular uma falha na rede da casa e entregar uma encomenda.
5. Testar importação 0.5.0, interrupção durante gravação e retorno do segundo plano. Medir quadros por segundo e memória com montagens grandes antes de publicar APK.
