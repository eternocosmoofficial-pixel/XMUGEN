# MUGEN X 1.0 Alpha — candidato de compilação

Não é um APK. Código não compilado neste ambiente: dotnet e Android SDK ausentes; acesso a dot.net indisponível.

## GitHub Actions
1. Extraia o ZIP. Crie um repositório privado no GitHub.
2. Envie o conteúdo interno de MugenX, incluindo a pasta oculta .github, para a raiz do repositório (Core, Android, Tests e .github devem estar lado a lado).
3. Abra Actions > MUGEN X Alpha APK > Run workflow. Se necessário, habilite Actions.
4. Se todos os passos passarem, baixe o artefato MugenX-alpha e extraia o APK assinado para testes. Se falhar, copie o log do primeiro passo com erro.
5. Instale em aparelho de teste e abra a tela de teste gráfico. Teste importação de ZIP e seleção de jogo.

## Limitações
A sessão continua experimental, com reprodução de um conjunto de recursos, não uma partida completa. Menus, combate, áudio e compatibilidade integral ainda não integrados. Nenhum jogo ou personagem incluído. A assinatura de debug não serve para publicação definitiva.
