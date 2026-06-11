# ?? QUICK START GUIDE - API & SWAGGER

## ? **3 SIMPLE STEPS TO GET STARTED**

### **Step 1: Restore NuGet Packages**

```powershell
# Stop the app if running (Shift+F5)
cd ServiceCatalog.Web
dotnet restore
```

This installs the Swashbuckle.AspNetCore package for Swagger.

### **Step 2: Restart the Application**

```
Press F5 in Visual Studio Code
```

Wait for the app to start...

### **Step 3: Access Swagger UI**

Open your browser and go to:

```
https://localhost:7081/api/docs
```

**You should see the interactive API documentation!** ??

---

## ?? **TRY IT OUT!**

### **Test 1: Get All Capabilities**

1. In Swagger UI, find `GET /api/CapabilitiesApi`
2. Click the dropdown to expand it
3. Click **"Try it out"** button
4. Click **"Execute"** button
5. Scroll down to see the response!

You should see JSON data with all capabilities:

```json
[
  {
    "id": 1,
    "name": "Customer Service",
    "description": "Customer Service Operations",
    "order": 1,
    "colorHex": "#EC5A62",
    "icon": "??",
    "services": [...]
  }
]
```

### **Test 2: Get a Single Service**

1. Find `GET /api/ServicesApi/{id}`
2. Click **"Try it out"**
3. Enter `1` in the `id` field
4. Click **"Execute"**
5. See the service details!

### **Test 3: Create a New Service (POST)**

1. Find `POST /api/ServicesApi`
2. Click **"Try it out"**
3. Edit the request body:

```json
{
  "name": "Test API Service",
  "capabilityId": 1,
  "category": "",
  "description": "Created through Swagger UI!",
  "order": 99
}
```

4. Click **"Execute"**
5. You should get a **201 Created** response!
6. The new service is now in the database!

---

## ?? **DIRECT API URLS**

You can also test APIs directly in the browser (for GET requests):

- All Capabilities: `https://localhost:7081/api/CapabilitiesApi`
- All Services: `https://localhost:7081/api/ServicesApi`
- Services by Capability: `https://localhost:7081/api/ServicesApi/by-capability/1`
- All Locations: `https://localhost:7081/api/LocationsApi`
- Locations by Region: `https://localhost:7081/api/LocationsApi/by-region/EMEA`

---

## ?? **WHAT YOU CAN DO NOW**

### **Through Swagger UI:**
- ? Browse all available API endpoints
- ? See request/response formats
- ? Test endpoints interactively
- ? See example responses
- ? Copy curl commands

### **Through Your Code:**
- ? Call APIs from JavaScript
- ? Build mobile apps using the API
- ? Integrate with other systems
- ? Create automated tests

### **Architecture Benefits:**
- ? **Entity Framework**: All data access through EF Core
- ? **RESTful APIs**: Standard HTTP methods (GET, POST, PUT, DELETE)
- ? **Swagger**: Live, always up-to-date documentation
- ? **Bootstrap**: Already fully implemented in UI
- ? **JSON**: Standard data format

---

## ?? **EXAMPLE: Using APIs in JavaScript**

You can now fetch data from your APIs in JavaScript:

```javascript
// Example: Get all capabilities
async function loadCapabilities() {
    try {
        const response = await fetch('https://localhost:7081/api/CapabilitiesApi');
        const capabilities = await response.json();
        console.log('Capabilities:', capabilities);
        return capabilities;
    } catch (error) {
        console.error('Error:', error);
    }
}

// Example: Create a new service
async function createService(serviceData) {
    try {
        const response = await fetch('https://localhost:7081/api/ServicesApi', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(serviceData)
        });
        
        if (response.ok) {
            const newService = await response.json();
            console.log('Created:', newService);
            return newService;
        } else {
            const error = await response.json();
            console.error('Error:', error);
        }
    } catch (error) {
        console.error('Error:', error);
    }
}

// Usage
loadCapabilities();

createService({
    name: "JavaScript Service",
    capabilityId: 1,
    description: "Created from JavaScript",
    order: 100
});
```

---

## ?? **AVAILABLE APIS**

### **Capabilities API**
- `GET /api/CapabilitiesApi` - List all
- `GET /api/CapabilitiesApi/{id}` - Get one
- `POST /api/CapabilitiesApi` - Create
- `PUT /api/CapabilitiesApi/{id}` - Update
- `DELETE /api/CapabilitiesApi/{id}` - Delete

### **Services API**
- `GET /api/ServicesApi` - List all
- `GET /api/ServicesApi/{id}` - Get one
- `GET /api/ServicesApi/by-capability/{id}` - Filter by capability
- `POST /api/ServicesApi` - Create
- `PUT /api/ServicesApi/{id}` - Update
- `DELETE /api/ServicesApi/{id}` - Delete

### **Locations API**
- `GET /api/LocationsApi` - List all
- `GET /api/LocationsApi/{id}` - Get one
- `GET /api/LocationsApi/by-region/{region}` - Filter by region
- `POST /api/LocationsApi` - Create
- `PUT /api/LocationsApi/{id}` - Update
- `DELETE /api/LocationsApi/{id}` - Delete

---

## ? **SUMMARY**

**You now have:**
1. ? **Entity Framework** - All data operations use EF Core
2. ? **RESTful APIs** - Standard HTTP endpoints
3. ? **Swagger Documentation** - Interactive API docs at `/api/docs`
4. ? **Bootstrap UI** - Modern, responsive design (already implemented)
5. ? **JSON Responses** - Standard data format

**Your existing web pages still work exactly as before!**

The APIs are an **addition** - you can now:
- Build mobile apps
- Integrate with other systems
- Create SPAs (Single Page Applications)
- Write automated tests
- Use Postman/curl for testing

---

## ?? **NEXT STEPS**

1. **Explore Swagger UI**: `https://localhost:7081/api/docs`
2. **Test the APIs**: Use "Try it out" on any endpoint
3. **Read the full documentation**: See `API_SWAGGER_IMPLEMENTATION_COMPLETE.md`
4. **Build something cool**: Use the APIs in your own code!

---

**RESTART THE APP NOW AND VISIT /api/docs TO GET STARTED!** ???
