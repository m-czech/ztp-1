Feature: Product management
  As a shop administrator
  I want to add, view, edit and delete products
  So that the product catalogue stored in the database stays up to date

  Scenario: Listing products returns the most important information
    Given the following products exist:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |
      | Novel   | Books       | 39.90   | 100      |
    When I request the list of products
    Then the response status code is 200
    And the product list contains:
      | Name    | Price   |
      | Laptop1 | 2999.99 |
      | Novel   | 39.90   |

  Scenario: Listing products when the catalogue is empty
    When I request the list of products
    Then the response status code is 200
    And the product list contains:
      | Name | Price |

  Scenario: Getting the details of a product
    Given the following products exist:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |
    When I request product "Laptop1"
    Then the response status code is 200
    And the product details are:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |

  Scenario: Getting a product that does not exist
    When I request the product with id 999999
    Then the response status code is 404

  Scenario: Creating a valid product
    When I create a product:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |
    Then the response status code is 201
    And the response contains the location of the created product
    And the product details are:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |

  Scenario: Created product is stored and can be read back
    When I create a product:
      | Name   | Category | Price | Quantity |
      | Shirt1 | Clothing | 79.99 | 25       |
    And I request product "Shirt1"
    Then the response status code is 200
    And the product details are:
      | Name   | Category | Price | Quantity |
      | Shirt1 | Clothing | 79.99 | 25       |

  Scenario: Missing fields are reported for each field
    When I create a product:
      | Name   | Category | Price  | Quantity |
      | <null> | <null>   | <null> | <null>   |
    Then the response status code is 400
    And the response contains a validation error for field "name"
    And the response contains a validation error for field "category"
    And the response contains a validation error for field "price"
    And the response contains a validation error for field "quantity"

  Scenario: Updating a product
    Given the following products exist:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |
    When I update product "Laptop1" with:
      | Name    | Category    | Price   | Quantity |
      | Laptop2 | Electronics | 2499.00 | 7        |
    Then the response status code is 200
    And the product details are:
      | Name    | Category    | Price   | Quantity |
      | Laptop2 | Electronics | 2499.00 | 7        |
    When I request product "Laptop2"
    Then the product details are:
      | Name    | Category    | Price   | Quantity |
      | Laptop2 | Electronics | 2499.00 | 7        |

  Scenario: Updating a product that does not exist
    When I update the product with id 999999 with:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 100   | 1        |
    Then the response status code is 404

  Scenario: Deleting a product
    Given the following products exist:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |
    When I delete product "Laptop1"
    Then the response status code is 204
    And product "Laptop1" no longer exists

  Scenario: Deleting a product that does not exist
    When I delete the product with id 999999
    Then the response status code is 404
