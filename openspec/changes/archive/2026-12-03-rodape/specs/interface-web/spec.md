## ADDED Requirements

### Requirement: Rodapé do trabalho
Todas as páginas SHALL terminar com um rodapé discreto, em texto pequeno e centralizado, com "RechKeeper", "Trabalho do curso da Academia do Programador", "Desenvolvimento Agêntico" e o ano atual. O rodapé MUST ficar no fim da tela mesmo com pouco conteúdo e MUST NOT fazer o mural vazio rolar.

#### Scenario: Rodapé numa tela larga
- **WHEN** o usuário abre qualquer página numa tela larga
- **THEN** o rodapé aparece no fim, numa linha só, com os trechos separados por "·"

#### Scenario: Rodapé no celular
- **WHEN** a página de notas vazia é aberta com 360 px de largura
- **THEN** o rodapé mostra cada trecho numa linha, e a página não rola
