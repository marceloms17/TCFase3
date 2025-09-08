Feature: Users Controller

  Scenario: Buscar usuário por e-mail
    Given que existe um usuário cadastrado com e-mail válido
    When o serviço requisita o usuário por e-mail
    Then o sistema deve retornar o usuário correspondente

  Scenario: Buscar usuário por nickname
    Given que existe um usuário cadastrado com nickname válido
    When o serviço requisita o usuário por nickname
    Then o sistema deve retornar o usuário correspondente

  Scenario: Buscar usuário por ID
    Given que existe um usuário cadastrado com ID válido
    When o serviço requisita o usuário por ID
    Then o sistema deve retornar o usuário correspondente
