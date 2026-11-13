<div align="center">

# <img src="CapstonePacMan.app/Assets/AssetsMikeMansion/AssetsMike/mikeFront1.png" alt="Mike" width="34" style="vertical-align: middle;" /> Mike Mansion

Jogo desktop inspirado na mecanica classica do Pac-Man com tematica propria, desenvolvido em C# com .NET e Avalonia UI seguindo o padrao arquitetural MVVM.

<br />

<img src="CapstonePacMan.app/Assets/AssetsMikeMansion/CapaGameMikeMansion.jpeg" alt="Capa do Jogo Mike Mansion" width="650" />

</div>

---

## Sobre o Jogo

Mike Mansion e uma reinterpretacao do classico arcade Pac-Man. O jogador controla o personagem Mike, explorando os corredores de uma mansao assombrada. O objetivo e coletar todas as moedas e itens especiais espalhados pelo labirinto, desviando dos fantasmas que patrulham a mansao.

Ao coletar os itens especiais de poder (Power Pellets), os fantasmas entram no modo vulneravel e podem ser capturados por tempo limitado, garantindo pontos extras. O jogo conta tambem com itens de bonificacao aleatoria (como o controle de videogame e a cereja/strawberry), selecao de mapas e historico de pontuacoes.

---

## Telas do Jogo

<div align="center">
  <table>
    <tr>
      <td align="center">
        <b>Menu Inicial</b><br />
        <img src="CapstonePacMan.app/Assets/AssetsMikeMansion/Screenshot%20from%202026-11-13%2013-20-26.png" alt="Menu Inicial do Jogo" width="380" />
      </td>
      <td align="center">
        <b>Gameplay / Labirinto</b><br />
        <img src="CapstonePacMan.app/Assets/AssetsMikeMansion/Screenshot%20from%202026-11-13%2013-19-55.png" alt="Tela do Jogo e Labirinto" width="410" />
      </td>
    </tr>
  </table>
</div>

---

## Funcionalidades e Mecanicas

- Movimentacao fluida com deteccao precisa de colisoes em grid.
- Inteligencia dos fantasmas com estados ativo e vulneravel (Scared Mode).
- Variedade de colecionaveis: moedas normais, Power Pellets e itens bonus com pontuacoes especiais.
- Sistema de vidas e pontuacao dinamica.
- Selecao de mapas e dificuldades personalizadas.
- Tela de recordes (Scoreboard) com gravacao e persistencia de pontuacao.
- Sistema de audio integrado (efeitos sonoros e musica de fundo) com controle de mute.

---

## Arquitetura e Engenharia de Software

O projeto foi estruturado seguindo o padrao MVVM (Model-View-ViewModel) e os principios SOLID:

- **Views (Telas):** Arquivos `.axaml` construidos em Avalonia UI, responsaveis exclusivamente pela apresentacao visual e data binding.
- **ViewModels (Camada de Apresentacao):** Gerenciam comandos de tela, recebimento de inputs e timers de despacho de frame, sem reter logicas de colisao ou regras matematicas do jogo.
- **Models (Motor do Jogo):** Entidades puras (`Game`, `PacMan`, `Ghost`, `Tile`) que concentram o estado do jogo, sistema de coordenadas, deteccao de colisao e notificacoes por eventos C#.
- **Services (Servicos):** Modulos auxiliares para persistencia (`IScoreBoardService`) e reproducao de som (`ISoundService`), desacoplados e injetados via interfaces (Injecao de Dependencias).

---

## Controles

- **Setas Direcionais (Cima, Baixo, Esquerda, Direita):** Movimentam o personagem Mike pelo labirinto.
- O movimento respeita os limites e paredes dos corredores da mansao.

---

## Requisitos

- .NET SDK 10.0 ou superior
- Sistema operacional compativel com Avalonia UI Desktop (Linux, Windows, macOS)

---

## Como Executar o Projeto

1. Clone o repositorio ou acesse a pasta raiz do projeto.
2. Navegue ate o diretorio da aplicacao:

```bash
cd CapstonePacMan.app
```

3. Restaure as dependencias do projeto:

```bash
dotnet restore
```

4. Compile e execute o jogo:

```bash
dotnet run
```

---

## Estrutura de Diretorios

```text
CapstonePacMan/
├── CapstonePacMan.app/
│   ├── Assets/             # Imagens, sprites, sons e capas do jogo
│   ├── Converters/         # ValueConverters para binding visual da UI
│   ├── Maps/               # Arquivos e definicoes de labirintos
│   ├── Models/             # Dominio e regras de negocio do jogo
│   ├── Service/            # Interfaces e servicos de audio e persistencia
│   ├── ViewModels/         # ViewModels do padrao MVVM
│   └── Views/              # Janelas e controles de interface grafica (.axaml)
└── README.md
```
