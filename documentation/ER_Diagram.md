
# AM Tech & Electronics
## Entity Relationship Diagram (ERD)

```mermaid
erDiagram
    CATEGORIES ||--o{ PRODUCTS : contains
    PRODUCTS ||--o{ REVIEWS : receives
    PRODUCTS ||--o{ CART_ITEMS : appears_in
    CARTS ||--o{ CART_ITEMS : contains
    PRODUCTS ||--o{ ORDER_ITEMS : included_in
    ORDERS ||--o{ ORDER_ITEMS : contains

    ASP_NET_USERS ||--o{ ASP_NET_USER_ROLES : assigned
    ASP_NET_ROLES ||--o{ ASP_NET_USER_ROLES : includes
    ASP_NET_USERS ||--o{ ASP_NET_USER_CLAIMS : has
    ASP_NET_USERS ||--o{ ASP_NET_USER_LOGINS : uses
    ASP_NET_USERS ||--o{ ASP_NET_USER_TOKENS : owns
    ASP_NET_ROLES ||--o{ ASP_NET_ROLE_CLAIMS : has

    CATEGORIES {
        int CategoryId PK
        string Name
        string Description
        bool IsActive
    }
    PRODUCTS {
        int ProductId PK
        string Name
        string Description
        decimal Price
        int StockQuantity
        string ImageUrl
        int CategoryId FK
        bool IsAvailable
    }
    REVIEWS {
        int ReviewId PK
        int ProductId FK
        string UserId
        int Rating
        string Comment
        datetime ReviewDate
    }
    CARTS {
        int CartId PK
        string UserId
    }
    CART_ITEMS {
        int CartItemId PK
        int CartId FK
        int ProductId FK
        int Quantity
    }
    ORDERS {
        int OrderId PK
        string UserId
        datetime OrderDate
        decimal TotalAmount
        string PaymentMethod
        string OrderStatus
        string DeliveryFullName
        string DeliveryPhoneNumber
        string DeliveryStreetAddress
        string DeliveryCity
        string DeliveryState
        string DeliveryPostalCode
        string DeliveryCountry
    }
    ORDER_ITEMS {
        int OrderItemId PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }
    CUSTOMER_PROFILES {
        int CustomerProfileId PK
        string UserId
        string FullName
        string PhoneNumber
    }
    ADDRESSES {
        int AddressId PK
        string UserId
        string FullName
        string PhoneNumber
        string StreetAddress
        string City
        string State
        string PostalCode
        string Country
        bool IsDefault
    }
    ASP_NET_USERS {
        string Id PK
        string UserName
        string Email
        string PasswordHash
    }
    ASP_NET_ROLES {
        string Id PK
        string Name
        string NormalizedName
    }
    ASP_NET_USER_ROLES {
        string UserId PK, FK
        string RoleId PK, FK
    }
    ASP_NET_USER_CLAIMS {
        int Id PK
        string UserId FK
    }
    ASP_NET_ROLE_CLAIMS {
        int Id PK
        string RoleId FK
    }
    ASP_NET_USER_LOGINS {
        string LoginProvider PK
        string ProviderKey PK
        string UserId FK
    }
    ASP_NET_USER_TOKENS {
        string UserId PK, FK
        string LoginProvider PK
        string Name PK
    }
```
