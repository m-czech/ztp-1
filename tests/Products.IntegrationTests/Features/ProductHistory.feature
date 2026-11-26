Feature: Product change history
  Every change of a product is stored in the database,
  so the history of modifications can be reviewed later.

  Background:
    Given the following products exist:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |

  Scenario: Creating a product records its initial values
    When I request the history of product "Laptop1"
    Then the response status code is 200
    And the history contains the following entries:
      | ChangeType | PropertyName | OldValue | NewValue    |
      | Created    | Category     |          | Electronics |
      | Created    | Name         |          | Laptop1     |
      | Created    | Price        |          | 2999.99     |
      | Created    | Quantity     |          | 10          |

  Scenario: Changing price and quantity records old and new values
    When I update product "Laptop1" with:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2499.50 | 8        |
    And I request the history of product "Laptop1"
    Then the history contains the following entries:
      | ChangeType | PropertyName | OldValue | NewValue    |
      | Created    | Category     |          | Electronics |
      | Created    | Name         |          | Laptop1     |
      | Created    | Price        |          | 2999.99     |
      | Created    | Quantity     |          | 10          |
      | Updated    | Price        | 2999.99  | 2499.50     |
      | Updated    | Quantity     | 10       | 8           |

  Scenario: Every change is kept, not only the latest one
    When I update product "Laptop1" with:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 5        |
    And I update product "Laptop1" with:
      | Name    | Category    | Price   | Quantity |
      | Laptop2 | Electronics | 2999.99 | 0        |
    And I request the history of product "Laptop1"
    Then the history contains the following entries:
      | ChangeType | PropertyName | OldValue | NewValue    |
      | Created    | Category     |          | Electronics |
      | Created    | Name         |          | Laptop1     |
      | Created    | Price        |          | 2999.99     |
      | Created    | Quantity     |          | 10          |
      | Updated    | Quantity     | 10       | 5           |
      | Updated    | Name         | Laptop1  | Laptop2     |
      | Updated    | Quantity     | 5        | 0           |

  Scenario: An update without real changes does not add entries
    When I update product "Laptop1" with:
      | Name    | Category    | Price   | Quantity |
      | Laptop1 | Electronics | 2999.99 | 10       |
    And I request the history of product "Laptop1"
    Then the history contains the following entries:
      | ChangeType | PropertyName | OldValue | NewValue    |
      | Created    | Category     |          | Electronics |
      | Created    | Name         |          | Laptop1     |
      | Created    | Price        |          | 2999.99     |
      | Created    | Quantity     |          | 10          |

  Scenario: A rejected update does not add entries
    When I update product "Laptop1" with:
      | Name    | Category    | Price | Quantity |
      | Laptop1 | Electronics | 1     | 10       |
    Then the response status code is 400
    When I request the history of product "Laptop1"
    Then the history contains the following entries:
      | ChangeType | PropertyName | OldValue | NewValue    |
      | Created    | Category     |          | Electronics |
      | Created    | Name         |          | Laptop1     |
      | Created    | Price        |          | 2999.99     |
      | Created    | Quantity     |          | 10          |

  Scenario: History is kept after the product is deleted
    When I delete product "Laptop1"
    And I request the history of product "Laptop1"
    Then the response status code is 200
    And the history contains the following entries:
      | ChangeType | PropertyName | OldValue | NewValue    |
      | Created    | Category     |          | Electronics |
      | Created    | Name         |          | Laptop1     |
      | Created    | Price        |          | 2999.99     |
      | Created    | Quantity     |          | 10          |
      | Deleted    |              |          |             |

  Scenario: History of a product that never existed
    When I request the history of the product with id 999999
    Then the response status code is 404
