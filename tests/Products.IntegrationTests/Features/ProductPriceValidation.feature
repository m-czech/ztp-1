Feature: Product price rules
  The price must fall within the range allowed for the product's category:
    Electronics: 50 - 50 000 PLN
    Books:        5 -    500 PLN
    Clothing:    10 -  5 000 PLN

  Scenario Outline: Prices on the edges of the category range are accepted (<category> <price>)
    When I create a product:
      | Name     | Category   | Price   | Quantity |
      | Product1 | <category> | <price> | 1        |
    Then the response status code is 201

    Examples:
      | category    | price |
      | Electronics | 50    |
      | Electronics | 50000 |
      | Books       | 5     |
      | Books       | 500   |
      | Clothing    | 10    |
      | Clothing    | 5000  |

  Scenario Outline: Prices outside the category range are rejected (<category> <price>)
    When I create a product:
      | Name     | Category   | Price   | Quantity |
      | Product1 | <category> | <price> | 1        |
    Then the response status code is 400
    And the response contains a validation error for field "price"

    Examples:
      | category    | price    |
      | Electronics | 49.99    |
      | Electronics | 50000.01 |
      | Books       | 4.99     |
      | Books       | 500.01   |
      | Clothing    | 9.99     |
      | Clothing    | 5000.01  |
      | Books       | 0        |
      | Books       | -10      |

  Scenario: The price range is also enforced on update
    Given the following products exist:
      | Name  | Category | Price | Quantity |
      | Novel | Books    | 20    | 1        |
    When I update product "Novel" with:
      | Name  | Category | Price | Quantity |
      | Novel | Books    | 600   | 1        |
    Then the response status code is 400
    And the response contains a validation error for field "price"

  Scenario: Changing the category applies the range of the new category
    Given the following products exist:
      | Name  | Category | Price | Quantity |
      | Item1 | Clothing | 20    | 1        |
    When I update product "Item1" with:
      | Name  | Category    | Price | Quantity |
      | Item1 | Electronics | 20    | 1        |
    Then the response status code is 400
    And the validation error for field "price" contains "Electronics"

  Scenario: Price can have at most two decimal places
    When I create a product:
      | Name  | Category | Price  | Quantity |
      | Novel | Books    | 19.999 | 1        |
    Then the response status code is 400
    And the response contains a validation error for field "price"

  Scenario: Category name is not case sensitive
    When I create a product:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | electronics | 1000  | 1        |
    Then the response status code is 201
    And the product details are:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 1000  | 1        |

  Scenario Outline: Unknown categories are rejected (<category>)
    When I create a product:
      | Name     | Category   | Price | Quantity |
      | Product1 | <category> | 100   | 1        |
    Then the response status code is 400
    And the response contains a validation error for field "category"
    And the response contains no validation error for field "price"

    Examples:
      | category |
      | Food     |
      | 1        |
      | <null>   |
