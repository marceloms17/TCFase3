Feature: Admin Controller

  Scenario: Bloquear usuário com sucesso
    Given que existe um usuário válido para ser bloqueado
    When o administrador bloqueia o usuário
    Then o sistema deve retornar NoContent

  Scenario: Excluir usuário com sucesso
    Given que existe um usuário válido para ser excluído
    When o administrador exclui o usuário
    Then o sistema deve retornar NoContent
