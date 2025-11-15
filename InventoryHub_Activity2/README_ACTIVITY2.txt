INVENTORYHUB - ACTIVITY 2: DEBUG INTEGRATION
============================================

FIXED:
1. Route: /api/products → /api/productlist
2. CORS: Added AllowAnyOrigin()
3. JSON: Manual deserialization + try/catch
4. 404: HttpClient.BaseAddress = https://localhost:5001

RUN:
- Script auto-starts both apps
- Open: https://localhost:7001/fetchproducts

SUBMISSION:
- Run: Compress-Archive below
