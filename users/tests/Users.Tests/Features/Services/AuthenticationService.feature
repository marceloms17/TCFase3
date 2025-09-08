Feature: Authentication Service

  Scenario: Login com usuário válido
    Given que existe um usuário com credenciais válidas
    When o serviço de autenticação realiza login
    Then o serviço deve retornar um token válido

  Scenario: Login com e-mail inexistente
    Given que não existe um usuário com o e-mail informado
    When o serviço de autenticação tenta realizar login
    Then o serviço deve retornar erro de credenciais inválidas

  Scenario: Login com senha incorreta
    Given que existe um usuário mas a senha está incorreta
    When o serviço de autenticação tenta realizar login
    Then o serviço deve retornar erro de credenciais inválidas
