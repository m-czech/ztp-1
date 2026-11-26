Feature: Forbidden phrases in product names
  Products whose name contains a phrase from the (dynamic) list of forbidden phrases
  cannot be created or edited. The list can be changed at runtime through the API.

  Scenario: Adding forbidden phrases and listing them
    When I add the forbidden phrase "scam"
    Then the response status code is 201
    When I add the forbidden phrase "fake"
    And I request the list of forbidden phrases
    Then the response status code is 200
    And the forbidden phrase list contains exactly:
      | Phrase |
      | scam   |
      | fake   |

  Scenario Outline: Creating a product whose name contains a forbidden phrase is blocked (<name>)
    Given the following forbidden phrases exist:
      | Phrase |
      | scam   |
    When I create a product:
      | Name   | Category    | Price | Quantity |
      | <name> | Electronics | 100   | 1        |
    Then the response status code is 400
    And the validation error for field "name" contains "forbidden phrase"

    Examples:
      | name           |
      | scam           |
      | SuperScamPhone |
      | SCAM2024       |

  Scenario: Updating a product to a name containing a forbidden phrase is blocked
    Given the following forbidden phrases exist:
      | Phrase |
      | fake   |
    And the following products exist:
      | Name   | Category | Price | Quantity |
      | Watch1 | Clothing | 200   | 1        |
    When I update product "Watch1" with:
      | Name       | Category | Price | Quantity |
      | FakeWatch1 | Clothing | 200   | 1        |
    Then the response status code is 400
    And the validation error for field "name" contains "forbidden phrase"

  Scenario: A phrase added at runtime takes effect immediately
    Given the following products exist:
      | Name      | Category | Price | Quantity |
      | FakeShirt | Clothing | 50    | 1        |
    When I add the forbidden phrase "fake"
    And I create a product:
      | Name     | Category | Price | Quantity |
      | FakeShoe | Clothing | 50    | 1        |
    Then the response status code is 400
    And the validation error for field "name" contains "forbidden phrase"

  Scenario: Deleting a phrase allows such names again
    Given the following forbidden phrases exist:
      | Phrase |
      | scam   |
    When I delete the forbidden phrase "scam"
    Then the response status code is 204
    When I create a product:
      | Name      | Category    | Price | Quantity |
      | ScamPhone | Electronics | 100   | 1        |
    Then the response status code is 201

  Scenario: Deleting a phrase that does not exist
    When I delete the forbidden phrase with id 999999
    Then the response status code is 404

  Scenario Outline: Invalid phrases are rejected (<description>)
    Given the following forbidden phrases exist:
      | Phrase |
      | scam   |
    When I add the forbidden phrase "<phrase>"
    Then the response status code is 400
    And the response contains a validation error for field "phrase"

    Examples:
      | description               | phrase                                              |
      | duplicate                 | scam                                                |
      | duplicate, other case     | SCAM                                                |
      | empty                     |                                                     |
      | longer than 50 characters | abcdefghijabcdefghijabcdefghijabcdefghijabcdefghijX |

  Scenario: A phrase made only of whitespace is rejected
    When I add the forbidden phrase "   "
    Then the response status code is 400
    And the response contains a validation error for field "phrase"
