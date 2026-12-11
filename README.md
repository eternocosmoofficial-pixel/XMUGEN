# MUGEN X 0.2
Protótipo independente C#/.NET Android. Importa ZIP para armazenamento privado, procura data/select.def (inclusive em pasta interna), lista entradas de personagens e cenários extras. Extração em blocos, limite de 8 GiB e 50 mil entradas, rejeição de caminhos de fuga e limpeza em caso de erro. Não executa binários importados. Nenhum jogo incluído. Interface inicial escura; não é ainda o protótipo visual completo. Não suporta importação de pastas, SFF, CNS, combate, MonoGame ou execução de jogos. Contagens são entradas declaradas, não validação de compatibilidade. Apenas primeira estrutura encontrada por ZIP. Arquivos antigos podem precisar de suporte adicional de codificação. Não compilado nem testado neste ambiente sem .NET SDK.

## Compilar
Com .NET 8 SDK, JDK e Android SDK compatíveis:
```
dotnet workload install android
dotnet run --project Tests/Tests.csproj
dotnet build Android/Android.csproj -c Debug
```

## 0.3 — núcleo gráfico inicial
AIR: quadros, offsets, duração, flip e LoopStart; reprodução por ticks. SFF v1: índice de sprites, offsets e links. PCX: decodificação RLE de 8 bits com paleta própria. Ainda não há renderização Android, paletas compartilhadas, SFF v2, colisões AIR ou motor de combate. Testes sintéticos adicionados; não executados (SDK .NET ausente). Execute `dotnet run --project Tests/Tests.csproj` em ambiente .NET 8.

## 0.4 experimental
SFF2: diretório, paletas vinculadas e sprites brutos de 8 bits; compressões RLE/LZ/PNG ainda não implementadas. A tela Android Canvas (não MonoGame) demonstra conversão de pixels em Bitmap e multitouch por ID de ponteiro, com padrão sintético; ainda não carrega sprites de jogos nem executa AIR na tela. Sem personagens incluídos. Código não compilado neste ambiente (SDK ausente).

## 0.5 — núcleo experimental
CNS: Statedef, State, triggerall e grupos triggerN, ChangeState, ChangeAnim, VelSet, VelAdd, PosAdd, Gravity e Null. Expressões limitadas a constantes, comparações simples e command. CMD: sequências simples e simultâneas (+), sem modificadores / ~ $ >, buffer ou resolução de direção relativa. FighterRuntime é um protótipo de passos discretos, não conectado à tela Android. HitBox oferece apenas interseção AABB; não há combate, HitDef, física completa, estados negativos, integração AIR ou ciclo de jogo completo. Testes sintéticos adicionados, não executados por falta de SDK .NET. Nenhum personagem incluído.

## 0.6 — Combate experimental
Core/Combat.cs adiciona HitDef numérico parcial, caixas fornecidas pelo host, espelhamento horizontal, dano, guarda explícita, energia, pausa de impacto simplificada, resultado de round e relógio de 60 ticks/s. Não interpreta ainda Clsn do AIR, guardflag, hitflag, reações, HUD, nem integra a partida à Activity Android. Testes sintéticos adicionados, não executados neste ambiente sem SDK .NET. Nenhum jogo ou personagem incluído.

## 0.7 — mídia
Leitor SND inicial (entradas RIFF/WAVE, limites de tamanho e ciclos), adaptador experimental Android MediaPlayer para música e efeitos, leitura de metadados de stage DEF e screenpack. O adaptador ainda não é chamado pelo motor de combate; cenários e menus ainda não são renderizados. Testes sintéticos adicionados, não executados: SDK .NET indisponível. Nenhum recurso de jogo incluído.

## 0.8 — sessão experimental
Abre o primeiro jogo importado e tenta localizar um DEF com arquivos de sprite, animação, CNS e CMD. Conecta relógio fixo, comandos, estados e animação à tela Android. Mantém apenas o bitmap atual e libera recursos ao sair. Não implementa seleção de personagens, combate integrado, áudio por evento, cenários ou menus. Suporta apenas os subconjuntos SFF anteriores. O primeiro DEF encontrado pode ser incompatível; não carrega arquivos de estados adicionais nem resolve caminhos sem distinção de maiúsculas. Código não compilado: SDK .NET ausente.

## 0.9 — preparação de compilação
Adiciona decodificação experimental RLE8 SFF2 e dois casos sintéticos de teste. Inclui workflow GitHub Actions e script PowerShell para compilar APK debug após executar os testes. Para CI, extraia a pasta MugenX como raiz do repositório (incluindo .github) e execute Android debug APK. Para Windows com .NET 8, JDK 17 e Android SDK configurados, execute `powershell -ExecutionPolicy Bypass -File build-android.ps1`. O workflow e o código não foram executados neste ambiente sem dotnet. Não há APK validado. Combate, áudio, menus e cenários continuam sem integração à sessão Android; RLE5/LZ5/PNG ainda não suportados. Nenhum jogo incluído.
