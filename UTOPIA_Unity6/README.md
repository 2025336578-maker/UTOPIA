# UTOPIA — Capítulo 1: A Zona Cinzenta

Protótipo jogável 2D para **Unity 6 (6000.0.35f1 ou superior)**, feito em C#.

## Abrir
1. Extraia `UTOPIA_Unity6.zip`.
2. No Unity Hub, selecione **Add > Add project from disk** e escolha a pasta `UTOPIA_Unity6`.
3. Abra o projeto e aguarde a importação. O editor executará `Assets/Editor/UTOPIAProjectSetup.cs`, que configura os sprites e gera a cena inicial.
4. Abra `Assets/Scenes/01_GreyZone.unity` e pressione Play.

Se a cena não for criada automaticamente, use o menu **UTOPIA > Generate Demo Scene**.

## Controles
- A / D ou setas: mover
- Shift esquerdo: correr
- Espaço: pular
- Z: disparar onda de energia (custa 12 energia)
- X: recuperar 18 energia

## O que já existe
- Cenário pixel art original com cidade em ruínas e plataformas.
- Personagem jogável, corrida, pulo e orientação.
- Criatura patrulhando e perseguindo o jogador em proximidade.
- Onda de energia fictícia para atingir criaturas.
- Vida, energia e contador de memórias na HUD.
- Fragmento colecionável com trecho narrativo.
- Sinal de saída que conclui a demonstração.

## Estrutura
- `Assets/Art`: sprites PNG em pixel art.
- `Assets/Scripts`: lógica C#.
- `Assets/Editor`: gerador de cena e configuração inicial.
- `Assets/Prefabs`: prefab de projétil (gerado pelo setup).
- `Assets/Scenes`: cena de jogo (gerada pelo setup).
- `Packages`: dependências.
- `ProjectSettings`: versão alvo da Unity.

## Observações técnicas
Este pacote é um **protótipo-fonte**. O ambiente de criação desta resposta não possui a Unity instalada, portanto não foi possível abrir o Editor, compilar os scripts ou executar uma build. Ao abrir no Unity 6, o script de Editor cria a cena e os objetos iniciais. Verifique o Console e salve a cena após a primeira geração.

O protótipo usa o Input Manager clássico (`Input.GetAxisRaw` / `Input.GetKey`). Se o projeto estiver configurado apenas para o novo Input System, defina **Active Input Handling = Both** em Project Settings > Player.

Próximas evoluções recomendadas: animações em spritesheet, menu de personalização, checkpoints, inventário, mais fragmentos e fases, áudio e build WebGL.
