Feature: UserLogin
    As a registered user
    I would like to log in
    So that I can use my account

    Link to a feature: [UserLogin](HomeInventory.Tests.Acceptance/Features/UserLogin.feature)

Background:
    Given That today's date is 05/25/2023
    And Registered users
        | Name    | Email                      | Password |
        | Anna    | Anna.User@someorg.email    | Pa$$w0rd |
        | Another | Another.User@someorg.email | Pa$$w1rd |

@WI1875
Scenario: Log in as a registered user
    When User "Anna" logs in
    Then User "Anna" should get an access token
