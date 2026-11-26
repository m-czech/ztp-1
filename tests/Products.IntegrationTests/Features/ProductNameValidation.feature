Feature: Product name rules
  The product name must be unique, 3 to 20 characters long
  and may contain only letters and digits.

  Scenario Outline: Valid names are accepted (<description>)
    When I create a product:
      | Name   | Category | Price | Quantity |
      | <name> | Books    | 20    | 1        |
    Then the response status code is 201

    Examples:
      | description        | name                 |
      | 3 characters       | Abc                  |
      | 20 characters      | Abcdefghijklmnopqrst |
      | letters and digits | Book2024             |
      | only digits        | 12345                |
      | Polish letters     | ŻółćGęśląJaźń        |

  Scenario Outline: Invalid names are rejected (<description>)
    When I create a product:
      | Name   | Category | Price | Quantity |
      | <name> | Books    | 20    | 1        |
    Then the response status code is 400
    And the response contains a validation error for field "name"

    Examples:
      | description       | name                  |
      | missing           | <null>                |
      | 2 characters      | Ab                    |
      | 21 characters     | Abcdefghijklmnopqrstu |
      | contains a space  | My Book               |
      | contains a hyphen | E-book                |
      | special character | Book!                 |
      | underscore        | Book_1                |

  Scenario: Invalid name is also rejected on update
    Given the following products exist:
      | Name  | Category | Price | Quantity |
      | Novel | Books    | 20    | 1        |
    When I update product "Novel" with:
      | Name | Category | Price | Quantity |
      | No   | Books    | 20    | 1        |
    Then the response status code is 400
    And the response contains a validation error for field "name"

  Scenario Outline: Two products cannot have the same name (<description>)
    Given the following products exist:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 1000  | 1        |
    When I create a product:
      | Name   | Category    | Price | Quantity |
      | <name> | Electronics | 1500  | 2        |
    Then the response status code is 400
    And the validation error for field "name" contains "already exists"

    Examples:
      | description    | name    |
      | identical name | Laptop1 |
      | different case | LAPTOP1 |

  Scenario: A product cannot be renamed to the name of another product
    Given the following products exist:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 1000  | 1        |
      | Laptop2 | Electronics | 2000  | 1        |
    When I update product "Laptop2" with:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 2000  | 1        |
    Then the response status code is 400
    And the validation error for field "name" contains "already exists"

  Scenario: A product can be updated without changing its own name
    Given the following products exist:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 1000  | 1        |
    When I update product "Laptop1" with:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 1200  | 3        |
    Then the response status code is 200
