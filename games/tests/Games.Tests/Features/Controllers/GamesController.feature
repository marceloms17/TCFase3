Feature: Games Controller

  Scenario: Listar todos os jogos
    Given que existem jogos cadastrados no sistema
    When o cliente solicita todos os jogos
    Then o sistema deve retornar a lista com todos os jogos

  Scenario: Buscar jogo por ID existente
    Given que existe um jogo com ID válido no sistema
    When o cliente solicita o jogo por ID
    Then o sistema deve retornar o jogo correspondente

  Scenario: Adicionar um novo jogo
    Given que um novo jogo válido foi criado
    When o cliente adiciona o jogo
    Then o sistema deve retornar o jogo criado com status 201

  Scenario: Atualizar um jogo existente
    Given que um jogo existente foi modificado
    When o cliente atualiza o jogo
    Then o sistema deve retornar status 204

  Scenario: Remover um jogo existente
    Given que existe um jogo para ser removido
    When o cliente remove o jogo
    Then o sistema deve retornar status 204
