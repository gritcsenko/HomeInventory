Feature: UserLogin
    As a registered user
    I would like to log in
    So that I can use my account

    Link to a feature: [UserLogin](HomeInventory.Tests.Acceptance/Features/UserLogin.feature)

Background:
    Given That today's date is 05/25/2023
    And Registered users
        | Email                      | Password |
        | Causal.User@someorg.email  | Pa$$w0rd |
        | Another.User@someorg.email | Pa$$w1rd |

@WI1875
Scenario: Log in as a registered user
    When User "Causal.User@someorg.email" logs in as "Alice"
    Then User "Alice" should get an access token
