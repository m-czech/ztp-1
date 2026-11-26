Feature: Product quantity rules
  The available quantity must be a whole number and cannot be negative.

  Scenario Outline: Non-negative quantities are accepted (<quantity>)
    When I create a product:
      | Name   | Category | Price | Quantity   |
      | Shirt1 | Clothing | 50    | <quantity> |
    Then the response status code is 201

    Examples:
      | quantity |
      | 0        |
      | 1        |
      | 100000   |

  Scenario: Negative quantity is rejected
    When I create a product:
      | Name   | Category | Price | Quantity |
      | Shirt1 | Clothing | 50    | -1       |
    Then the response status code is 400
    And the response contains a validation error for field "quantity"

  Scenario: Negative quantity is rejected on update
    Given the following products exist:
      | Name   | Category | Price | Quantity |
      | Shirt1 | Clothing | 50    | 5        |
    When I update product "Shirt1" with:
      | Name   | Category | Price | Quantity |
      | Shirt1 | Clothing | 50    | -3       |
    Then the response status code is 400
    And the response contains a validation error for field "quantity"

  Scenario Outline: Quantity that is not a whole number is rejected (<quantity>)
    When I create a product with the JSON body:
      """
      { "name": "Shirt1", "category": "Clothing", "price": 50, "quantity": <quantity> }
      """
    Then the response status code is 400
    And the response contains a validation error for field "quantity"

    Examples:
      | quantity |
      | 1.5      |
      | "ten"    |
