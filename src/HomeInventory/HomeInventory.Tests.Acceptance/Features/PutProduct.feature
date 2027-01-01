Feature: PutProduct
    As a registered user
    I would like to record what I put into a storage area
    So that everyone at home knows what is there

    Link to a feature: [PutProduct](HomeInventory.Tests.Acceptance/Features/PutProduct.feature)

Background:
    Given That today's date is 01/01/2027
    And Registered users
        | Email                      | Password |
        | Causal.User@someorg.email  | Pa$$w0rd |
        | Another.User@someorg.email | Pa$$w1rd |
    And Area "Fridge" is empty

@WI32
Scenario: Put a product into an area
    When User "Causal.User@someorg.email" logs in
    And User puts 1 gallon of "Milk" into "Fridge"
    Then "Fridge" should contain 1 gallon of "Milk"

@WI32
Scenario: See a product that another user put into an area
    Given User "Causal.User@someorg.email" logs in
    And User puts 1 gallon of "Milk" into "Fridge"
    When User "Another.User@someorg.email" logs in
    Then "Fridge" should contain 1 gallon of "Milk"
