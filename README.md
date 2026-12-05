# TOFU RUSH

> Jogo de plataforma 2D de alta velocidade feito na **Unity 6** com **C#**.
> Projeto da disciplina de Game Development (UniFECAF).

# Aluna - Samara Martins

## Sobre o jogo

O Chef vai servir o **grande banquete** hoje à noite… e o **Tofu** ficou esquecido no fundo da
geladeira. Se ele não chegar ao **prato** antes do jantar, vai acabar no lixo. Hora de correr!

O Tofu Rush é um plataforma de **momentum**: quanto mais você corre sem parar, mais rápido fica.
A velocidade sobe em três níveis (**Mach 1, 2 e 3**). Em alta velocidade o Tofu quebra blocos,
atropela inimigos e sobe paredes correndo. O objetivo de cada fase é chegar ao **prato** no final.

- **5 mundos, 15 fases** (1-1 até 5-3), cada mundo com uma mecânica própria e um **chefão** na fase X-3:

| Mundo | Mecânicas | Chefão |
|---|---|---|
| 1 · Geladeira | gelo que escorrega, gelo fino que racha, ventoinhas | **Madame Gelatina**: se divide quando apanha e congela comendo gelo (só quebra em Mach 2) |
| 2 · Bancada | torradeira-canhão, botão que abre gavetas por tempo | **Liquidificador Turbo**: pise no fio pra ele travar e arranque a tomada |
| 3 · Fogão | vapor que levanta, queijo derretido subindo no forno | **O Panelão**: quando apitar, suba no vapor e tampe a válvula |
| 4 · Pia | bolhas de sabão, sabão escorregadio, torneiras que empurram | **O Triturador**: chute pimenta-bomba na boca dele e derrube a rolha no ralo |
| 5 · Banquete | esteiras de sushi, fuga cronometrada | **A Revanche**: ele volta gigante, persegue você, *come o seu Mach* e no fim é você quem persegue ele até a lixeira |

- **3 ingredientes secretos** por fase, em rotas alternativas
- **Combo**: coletar e derrotar inimigos em sequência multiplica os pontos
- **Rank** no fim de cada fase (S, A, B, C, D)
- Pixel art original feita no Aseprite e trilha chiptune

## Controles

| Ação | Teclado | Controle |
|---|---|---|
| Mover | ← → ou A D | Analógico / D-pad |
| Pular (segure = mais alto) | Espaço, K ou Z | A |
| Correr / Mach | Shift, J ou X (segure) | X / RT / RB |
| Agachar / deslizar | ↓ ou S no chão | Analógico para baixo |
| Ground pound | ↓ ou S no ar | Analógico para baixo |
| Escalar escada | ↑ ou W | Analógico para cima |
| Descer de plataforma fina | ↓ + Pular | ↓ + A |
| Pausa | Esc ou P | Start |

## Mecânicas

| Mecânica | Como funciona |
|---|---|
| **Andar** | aceleração e desaceleração suaves |
| **Correr (Mach)** | segure o botão de correr: Mach 1 (10,5 u/s) → Mach 2 (14,5) → Mach 3 (19). Ao soltar, perde um nível por vez |
| **Pulo** | altura variável, *coyote time* e *jump buffer*; pular **não** perde velocidade |
| **Derrapagem** | virar durante o Mach faz o Tofu derrapar; pular durante a derrapagem é uma virada rápida |
| **Escalar** | escadas (lento) e **wall-run**: em Mach 2+ correr contra uma parede faz o Tofu subir por ela; pule para sair com impulso |
| **Pulo de parede** | em velocidade baixa, caindo contra uma parede segurando a direção dela, o Tofu escorrega devagar; pule para saltar para o outro lado |
| **Ground pound** | baixo no ar: cai com força, quebra caixas e derrota inimigos |
| **Deslizar** | baixo enquanto corre: passa por túneis baixos mantendo a velocidade |
| **Blocos** | gelo quebra em Mach 2, metal em Mach 3, caixas só com ground pound |
| **Inimigos** | Pimentinha (patrulha), Garfo (salta), Mosca (voa), Panela (blindada: só Mach 3 ou ground pound) |
| **Perigos** | facas que caem, fogo que pisca, ralador, óleo fervente (morte instantânea) |
| **HUD** | vidas, pontuação, combo, ingredientes, tempo e medidor de Mach |

## Como executar

### Versão pronta (Windows)
1. Baixe e extraia o `TofuRush_Windows.zip` (ver *Releases* ou a entrega da disciplina).
2. Execute `TofuRush.exe`.

### Pelo código-fonte
1. Instale a **Unity 6.6 (6000.6.9f1)** pelo Unity Hub.
2. Clone este repositório e abra a pasta no Unity Hub (*Add project from disk*).
3. Abra `Assets/Cenas/MenuPrincipal.unity` e aperte **Play**.

## Estrutura do projeto

```
Assets/
  Arte/           spritesheets exportadas do Aseprite (personagem, inimigos, blocos, fundos)
  Arte/Animacoes/ animações e Animator Controllers
  Prefabs/        jogador, inimigos, itens, blocos, perigos
  Prefabs/Interface/ HUD, menu de pausa, fase concluída e fim de jogo (editáveis no Prefab Mode)
  Prefabs/Sistemas/  GerenciadorDoJogo, GerenciadorDeAudio, TransicaoDeCena e SistemaDeEventos (presentes em todas as cenas)
  Prefabs/Efeitos/   partícula, texto flutuante de pontos e o objeto Efeitos/PausaDeImpacto
  Prefabs/Mecanicas/ gelo que racha, ventoinha, vapor, gaveta + botão, torradeira, bolha, torneira, esteira, queijo
  Prefabs/Chefes/    projéteis e peças dos chefões
  Resources/      áudio (Efeitos e Musicas), fonte e ícones do HUD (o nome "Resources" é exigido pela Unity)
  Cenas/          MenuPrincipal, Introducao, Fase1-1 … Fase5-3, Final
  Configuracoes/  pipeline de renderização, controles e material sem atrito
  Scripts/
    Nucleo/       GerenciadorDoJogo, GerenciadorDaFase, GerenciadorDeAudio, TransicaoDeCena, Efeitos, PausaDeImpacto
    Jogador/      ControleDoJogador (máquina de estados), LeitorDeEntrada, AnimadorDoJogador
    Inimigos/     InimigoBase, InimigoPatrulheiro, InimigoSaltador, InimigoVoador
    Fase/         Coletavel, Quebravel, Perigo, Mola, PontoDeControle, PratoFinal, PlataformaMovel, Placa…
    Fase/Mecanicas/ AreaDeVento, PlataformaQueRacha, Gaveta, BotaoDePancada, TorradeiraCanhao, Bolha, Esteira, PerigoQueSobe…
    Chefes/       ChefeBase + um script por chefão (ChefeGelatina, ChefeLiquidificador, ChefePanelao, ChefeTriturador, ChefeMegaTriturador)
    Camera/       CameraSegueJogador (olha à frente + tremor de tela), CamadaParallax
    Interface/    HUD, MenuPrincipal, MenuDePausa, TelaFaseConcluida, TelaFimDeJogo, CenaIntro, CenaFinal
ArteFonte/        arquivos .aseprite originais
Docs/             relatório, roteiro do vídeo e prints (Capturas/)
```

Em cada fase, os objetos ficam organizados dentro de `Objetos`: `Coletaveis` (com os grãos em
`Coletaveis/Feijoes` e os ingredientes soltos), `Inimigos`, `Blocos`, `Mecanicas`, `Perigos`,
`Placas` e `PontosDeControle`, cada grupo ordenado da esquerda para a direita.

## Arquitetura (resumo)

- **ControleDoJogador**: máquina de estados finita (`EstadoDoJogador`: Normal, Mach, Derrapagem, CorridaNaParede, DeslizeNaParede, Escalada, PancadaNoChao, Deslize, Batida, Dano, Morto, Vitoria)
  sobre um `Rigidbody2D` com gravidade própria. Toda a física de movimento roda no `FixedUpdate`.
- **AnimadorDoJogador**: espelha o estado no **Animator Controller** (parâmetros `Animacao`, `Mach`, `NoChao`, `VelX`, `VelY`)
  e cuida do *game feel*: squash & stretch, rastro em Mach 3, poeira, screenshake, hit-stop e sons.
- **Eventos C#** (`AoPular`, `AoMudarMach`, `AoQuebrar`…) desacoplam gameplay, áudio e efeitos.
- **GerenciadorDaFase**: pontuação, combo, vidas, checkpoint, tempo, fuga cronometrada e rank.
- **UI**: menus, HUD e telas ficam nas cenas e prefabs (uGUI). Os botões chamam métodos públicos
  (`MenuPrincipal.Tocar`, `MenuDePausa.Continuar`...) pelo OnClick().
- **GerenciadorDoJogo, GerenciadorDeAudio e TransicaoDeCena** são prefabs presentes em todas as cenas (singleton com `DontDestroyOnLoad`).
- **Fases** montadas com Tilemaps (chão e plataformas) e prefabs.

## Prints

| | |
|---|---|
| ![Fase do queijo](Docs/Capturas/Fase_do_queijo.png) | ![Fase 2](Docs/Capturas/Fase_2-1.png) |
| ![2-3 Liquidificador Turbo](Docs/Capturas/chefe_liquidificador.png) | ![Historia](Docs/Capturas/Historia.png) |
| ![O triturador](Docs/Capturas/O_triturador.png) | ![Fase concluída](Docs/Capturas/fase_concluida.png) |

## Créditos

- **Design, programação, níveis, pixel art e áudio**: desenvolvidos para este projeto.
- **Fonte**: [Press Start 2P](https://fonts.google.com/specimen/Press+Start+2P), de CodeMan38, licença SIL Open Font License 1.1 (`Assets/Resources/Fontes/OFL.txt`)
- **Engine**: Unity 6 · **Linguagem**: C#

### Ferramentas

| Ferramenta | Uso |
|---|---|
| [Unity 6](https://unity.com) (C#) | engine, física 2D, Tilemap, Animator e interface |
| [Aseprite](https://www.aseprite.org) | pixel art, animações e tiles (arquivos em `ArteFonte/`) |
| [Furnace](https://github.com/tildearrow/furnace) | trilha sonora chiptune |
| Visual Studio / Rider | edição do código |
| Git e GitHub | controle de versão |

### Jogos que serviram de inspiração

- **Pizza Tower** (Tour De Pizza, 2Mach, a fuga com tempo no fim e o ritmo das fases.
- **Sonic the Hedgehog**: o momentum, a aceleração e a derrapagem.
- **Celeste** (Maddy Makes Games, 2te time e jump buffer) e o pulo de parede.
- **Super Mario Bros.**: a ideia de ensinar uma mecânica sem perigo antes de cobrar ela.

### Referências de movimentação, game feel e câmera

- PITTMAN, Kyle. *Math for Game Programmers: Building a Better Jump*. Palestra na GDC, 2016. (gravidade diferente na subida e na queda)
- THORSON, Maddy. *Celeste & Forgivvel* em: https://maddythorson.medium.com/celeste-forgiveness-31e4a40399f1 (coyote time, jump buffer)
- BROWN, Mark. *Why Does Celeste Feel So Good to Play?* Game Maker's Toolkit, YouTube, 2019.
- BROWN, Mark. *How Cameras in Side-Scrollers Work*. Game Maker's Toolkit, YouTube, 2015.
- JONASSON, Martin; PURHO, Petri. *Juice it or lose it*. Palestra, 2012. (efeitos de impacto)

### Tutoriais e documentação

- UNITY TECHNOLOGIES. *Unity Manual*. Disponível em: https://docs.unity3d.com/Manual
- UNITY TECHNOLOGIES. *Unity Learn* e o curso *Ruby's Adventure: 2D Beginner*. Disponível em: https://
learn.unity.com
- BRACKEYS. *2D Movement in Unity (Tutorial)*. YouTube, 2018. Disponível em: https://www.youtube.com/@
Brackeys
