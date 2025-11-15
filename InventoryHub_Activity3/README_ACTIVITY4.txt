INVENTORYHUB - ACTIVITY 4: STRUCTURED JSON
==========================================

COMPLETED:
1. Nested category object in JSON response
2. Strongly-typed DTOs: ProductDto, CategoryDto
3. Industry-standard JSON formatting
4. Client displays category name
5. Postman collection for testing

TEST WITH POSTMAN:
1. Import: Postman/InventoryHub_Activity4.postman_collection.json
2. Send GET https://localhost:5001/api/productlist
3. Verify nested category object

EXAMPLE JSON RESPONSE:
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 1200.5,
    "stock": 25,
    "category": { "id": 101, "name": "Electronics" }
  },
  {
    "id": 2,
    "name": "Headphones",
    "price": 50.0,
    "stock": 100,
    "category": { "id": 102, "name": "Accessories" }
  }
]

SUBMISSION:
Run: Compress-Archive -Path * -DestinationPath '../InventoryHub_Activity4_Submission.zip'
