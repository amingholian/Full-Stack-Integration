INVENTORYHUB - ACTIVITY 1 (PowerShell Auto-Setup)
===============================================

FIXED: 404 Not Found
- HttpClient.BaseAddress = https://localhost:5001
- Fixed ports in launchSettings.json

RUN:
1. Open terminal in this folder
2. Run: .\Setup-InventoryHub-Activity1.ps1
3. Two apps will start
4. Browser opens: https://localhost:7001/fetchproducts

VERIFIED:
- API: https://localhost:5001/api/products
- UI: Product list displays correctly
