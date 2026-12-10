# Relatório teórico — EcoRunner

## 1. Princípios de jogos de plataforma 2D
Jogos de plataforma organizam a experiência em torno do deslocamento horizontal e vertical, saltos, aterrissagens e obstáculos. O desafio surge da combinação entre precisão, tempo de reação, leitura do cenário e domínio dos controles. Em EcoRunner, o jogador atravessa plataformas, evita inimigos, escala uma escada e coleta sementes.

## 2. Planejamento do projeto e mecânicas
O objetivo é alcançar a saída de cada fase reunindo itens e preservando vidas. O escopo técnico inclui andar, correr, pular, escalar, coletar, receber dano e avançar de fase. O protótipo utiliza scripts separados por responsabilidade: PlayerController2D, GameManager, Collectible, EnemyPatrol, ExitDoor e CameraFollow.

## 3. Design de níveis e progressão
A progressão deve apresentar primeiro os controles em área segura; depois introduzir saltos maiores e coletáveis opcionais; por fim combinar inimigos, escadas e plataformas estreitas. A dificuldade cresce pela combinação de obstáculos, e não apenas pela velocidade. O projeto-base demonstra um percurso inicial; recomenda-se duplicar a cena e variar distâncias, quantidade de inimigos e posicionamento dos itens para completar três fases.

## 4. Interatividade, HUD e feedback
O HUD apresenta fase, pontuação e vidas. A coleta atualiza a pontuação e remove o item; o dano reduz vidas; o contato com a saída avança a progressão. Feedback visual adicional pode ser incluído com partículas, flashes e animações, enquanto sons curtos confirmam ações importantes.

## 5. Assets, sprites e animações na Unity
Sprites são imagens 2D aplicadas a SpriteRenderer. O Animator Controller organiza estados e transições. Para o personagem, recomenda-se Idle, Run, Jump e Climb, controlados pelos parâmetros Speed, Grounded e Climbing já previstos no script. Os sprites incluídos são placeholders originais em pixel art e podem ser substituídos por spritesheets gratuitos, respeitando suas licenças e créditos.

## 6. C# e game loop
A Unity executa callbacks como Awake, Start, Update, FixedUpdate e LateUpdate. Awake inicializa referências; Update lê entradas e atualiza parâmetros; FixedUpdate aplica movimento físico; LateUpdate acompanha o jogador com a câmera. O GameManager centraliza pontuação, vidas e progressão. A separação em componentes facilita manutenção e expansão.

## 7. Áudio
AudioSource e AudioClip permitem reproduzir efeitos pontuais e trilhas em loop. O protótipo inclui WAVs simples de pulo, coleta, dano e música de fundo. Os clipes devem ser atribuídos no Inspector e a música configurada para loop, com volume inferior aos efeitos.

## 8. Relação entre teoria e prática
A implementação traduz os fundamentos em componentes concretos: física 2D para saltos e colisões, gatilhos para itens e saída, UI para feedback e scripts C# para regras do jogo. O protótipo serve como base funcional a ser testada e refinada, especialmente na criação das três fases, no Animator e no balanceamento.
