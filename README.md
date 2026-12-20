# Open Workshop Simulator

**[Baixar APK Android 0.4.0 (62,9 MB)](https://github.com/DevMiguel-max/Jogo-com-IA/raw/refs/heads/main/builds/Oficina-0.4.0.apk)**

Protótipo de oficina 3D em português, para um jogador, com funcionamento offline. Requer Android 7 ou superior, processador ARM de 32 ou 64 bits e OpenGL ES 3. APK assinado para testes pessoais. A instalação em celular ainda não foi verificada.

Se o download não iniciar, abra [o arquivo no GitHub](builds/Oficina-0.4.0.apk) e selecione **Download raw file**.

Para começar, abra **Menu → Modelos e exemplos → Luminária de bancada**, posicione o conjunto e ligue o interruptor.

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
