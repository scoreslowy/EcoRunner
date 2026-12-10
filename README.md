# Claudio Guilherme Gomes Alves
# RA:75955

# EcoRunner — Jogo de Plataforma 2D

Projeto-fonte para Unity **2022.3.20f1** (C#), com tema ecológico.

## Como abrir
1. Extraia a pasta `EcoRunner_Unity` para um local simples (sem acentos no caminho, se possível).
2. No Unity Hub, selecione **Add > Add project from disk** e escolha `EcoRunner_Unity`.
**EXISTE O EXECUTAVEL NA PASTA BUILD**
3. Aguarde a importação de assets e a compilação dos scripts.
4. No menu superior do Editor, selecione **EcoRunner > Criar cena jogável**.
5. Abra `Assets/Scenes/Fase1_Floresta.unity` e pressione Play.

O gerador cria três cenas (`Fase1_Floresta`, `Fase2_Caverna`, `Fase3_Vulcao`) e as adiciona às Build Settings. As cenas 2 e 3 são variações visuais da cena-base, não layouts inteiramente novos.

## Controles
- A/D ou setas: andar.
- Shift: correr.
- Espaço ou seta para cima: pular.
- W/S ou setas verticais: subir/descer quando estiver na área da escada.
- Na tela: botões de movimento, pulo, corrida e escalada.

## Mecânicas e conteúdo
- Coleta de moedas e pontuação.
- Inimigo patrulhando e causando dano por colisão.
- Perda de vida ao cair na zona inferior.
- Respawn e breve invulnerabilidade após dano.
- HUD de fase, moedas e vidas; telas de derrota e conclusão.
- Sprites próprios para protagonista, inimigo, moedas, plataformas, escada e fundos.
- Áudio WAV para música, pulo, dano e coleta.
- Gerador de Animator com estados Idle, Run e Jump.

## Gerar executável
No Unity: **File > Build Settings** (ou **Build Profiles**, conforme a versão), escolha a plataforma, confirme as três cenas na lista e clique em **Build**. Salve a saída numa pasta `Build` e compacte a pasta gerada para entregar.

## Verificação obrigatória antes de enviar
Este pacote foi corrigido por inspeção dos arquivos-fonte, mas não foi possível abrir o Editor Unity neste ambiente. Portanto, não há garantia de compilação/execução sem erros até realizar os testes acima. Verifique a Console, teste os controles, coleta, dano, queda, transição entre fases e reinício. Gere o executável na máquina com Unity instalado.

## Materiais da entrega
O relatório teórico, roteiro do pitch e checklist ficam na pasta `Materiais_Entrega` ao lado deste projeto no pacote completo.
\n## Ajuste adicional de chão\nA detecção de chão usa a borda inferior do Collider2D do jogador, e o gerador cria um colisor contínuo na área inicial para evitar que o personagem comece sobre uma lacuna física.\n
## Correção adicional de física e trilha
A verificação de chão agora usa `Rigidbody2D.Cast` para baixo, que ignora o próprio collider do jogador e considera apenas colisores sólidos. A velocidade vertical descendente é zerada ao tocar o chão para reduzir tremores. A trilha `Assets/Audio/music_loop.wav` foi substituída por uma música instrumental original, suave e em loop; o gerador configura volume baixo para não produzir um zumbido alto. Gere novamente as cenas pelo menu EcoRunner para aplicar as mudanças.

## Ajuste de alinhamento visual e áudio
A cena gerada posiciona o jogador perto da altura da superfície inicial e usa um CapsuleCollider2D menor, alinhado aos pés do sprite. Os efeitos sonoros de coleta, pulo e dano ficam desativados para evitar o zumbido relatado; somente a trilha instrumental em loop permanece ativa, com volume 0,12. Os botões virtuais foram reduzidos e deslocados para dentro da tela. Execute novamente **EcoRunner > Criar cena jogável** para aplicar.

## Último ajuste visual e trilha
- O CapsuleCollider2D agora tem altura equivalente ao sprite, para que os pés visíveis coincidam com o topo da plataforma.
- A posição inicial foi elevada para o personagem cair naturalmente sobre o piso.
- A câmera enquadra o piso mais abaixo, dando espaço ao cenário.
- A trilha é tocada por um AudioSource dedicado em modo 2D, loop e volume moderado.
- Os efeitos sonoros de ação continuam desativados para evitar o zumbido relatado.
**Importante:** após abrir o projeto, execute EcoRunner > Criar cena jogável e salve a cena. O teste de áudio depende de o botão Audio do Game View/Editor não estar silenciado e do volume do sistema estar ligado.

## Correção de movimento e música em Play
O controle lê diretamente A/D, setas, W/S e Espaço. O Animator não altera mais o Transform raiz, evitando conflito com Rigidbody2D. A trilha usa BackgroundMusicPlayer e começa em Start durante Play Mode. Na Unity, clique dentro da aba Game após apertar Play para dar foco ao teclado. Controles: A/D ou setas para mover; Espaço para pular; Shift para correr; W/S para escalar ao encostar na escada.

### Controles adicionais
- J ou F: disparar a arma.
- Botão ATIRAR: disparo em controles virtuais.
- Espaço: pular; permite um salto extra no ar e tolerância curta ao sair da borda.
- O reinício do painel de derrota retorna à cena Fase1_Floresta com 3 vidas e pontuação zerada.

## Teste final desta atualização
1. Feche a Unity e abra esta pasta do projeto.
2. Aguarde a importação dos novos PNG e scripts.
3. Execute **EcoRunner > Criar cena jogável**.
4. Teste A/D ou setas, Espaço, Shift e J/F.
5. Para eliminar inimigos, aponte para o lado deles e atire.
6. Para reiniciar após Game Over, clique em JOGAR NOVAMENTE: a cena Fase1_Floresta recarrega e restaura 3 vidas.
7. O contador de vidas usa um coração pixel art e o número ao lado.
