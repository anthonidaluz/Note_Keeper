## MODIFIED Requirements

### Requirement: Rodapé do trabalho
Todas as páginas SHALL terminar com um rodapé discreto, em texto pequeno e centralizado, com o símbolo da marca em miniatura, "RechKeeper, por Anthoni da Luz", "Trabalho do curso da Academia do Programador", "Desenvolvimento Agêntico" e o ano atual. "Academia do Programador" MUST ser um link que abre a imagem da Academia numa janela por cima da página, que fecha com Esc, com o X ou clicando fora; sem a imagem, a janela MUST avisar que ela ainda não foi adicionada. O rodapé MUST ficar no fim da tela mesmo com pouco conteúdo e MUST NOT fazer o mural vazio rolar.

#### Scenario: Rodapé numa tela larga
- **WHEN** o usuário abre qualquer página numa tela larga
- **THEN** o rodapé aparece no fim, numa linha só, com os trechos separados por "·" e o nome "Anthoni da Luz"

#### Scenario: Rodapé no celular
- **WHEN** a página de notas vazia é aberta com 360 px de largura
- **THEN** o rodapé mostra cada trecho numa linha, e a página não rola

#### Scenario: Ver a imagem da Academia
- **WHEN** o usuário clica em "Academia do Programador" no rodapé
- **THEN** a imagem da Academia abre numa janela por cima da página, e Esc a fecha

## ADDED Requirements

### Requirement: Logo com o símbolo do favicon
O header SHALL mostrar como logo o mesmo símbolo do favicon (quadrado roxo de cantos arredondados com o "R" escuro) ao lado do nome, "Rech" em peso forte e "Keeper" em peso leve. No celular, MUST aparecer só o símbolo. O logo leva às notas.

#### Scenario: Logo numa tela larga
- **WHEN** o usuário abre qualquer página numa tela larga
- **THEN** o header mostra o símbolo roxo com o "R" e "RechKeeper" ao lado

#### Scenario: Logo no celular
- **WHEN** a página é aberta com 390 px de largura
- **THEN** o header mostra só o símbolo, com rótulo acessível "RechKeeper, ir para as notas"
