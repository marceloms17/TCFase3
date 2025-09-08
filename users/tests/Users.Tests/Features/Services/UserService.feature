Feature: User Service

  Scenario: Buscar usuário por e-mail válido
    Given que existe um usuário com e-mail cadastrado
    When o serviço busca o usuário por e-mail
    Then o serviço deve retornar o usuário correspondente

  Scenario: Buscar usuário por nickname válido
    Given que existe um usuário com nickname cadastrado
    When o serviço busca o usuário por nickname
    Then o serviço deve retornar o usuário correspondente

  Scenario: Criar um novo usuário
    Given que um novo usuário foi criado
    When o serviço adiciona o usuário
    Then o repositório deve ser chamado para adicionar o usuário

  Scenario: Bloquear um usuário existente
    Given que existe um usuário para bloquear
    When o serviço bloqueia o usuário
    Then o repositório deve ser chamado para atualizar o usuário

  Scenario: Excluir um usuário existente
    Given que existe um usuário para excluir
    When o serviço exclui o usuário
    Then o repositório deve ser chamado para excluir o usuário
