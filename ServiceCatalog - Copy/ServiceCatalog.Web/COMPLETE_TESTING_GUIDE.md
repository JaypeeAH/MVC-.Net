# ?? COMPLETE TESTING GUIDE - ALL CRUD OPERATIONS

## ?? **TEST ALL FORMS AFTER FIX**

Restart the app first, then test each operation in order.

---

## 1?? **TEST: Create Service**

### **URL:** `https://localhost:7081/Admin/CreateService`

### **Fill Form:**
- Name: `Integration Test Service`
- Capability: Select any (e.g., "Customer Service")
- Description: `Testing service creation after fix`
- Order: `999`

### **Expected:**
? Page redirects to Services list  
? Green modal: "Service created successfully!"  
? Service appears in table  
? Terminal shows: `ModelState.IsValid: True`

### **If Fails:**
? Check console for JavaScript errors  
? Check terminal for ModelState errors  
? Verify capability exists in database

---

## 2?? **TEST: Create Process**

### **URL:** `https://localhost:7081/Admin/CreateProcess`

### **Fill Form:**
- Service: Select any service
- Name: `Test Process After Fix`
- Description: `Testing process creation`
- Order: `1`

### **Expected:**
? Page redirects to Processes list  
? Green modal: "Process created successfully with default applicabilities!"  
? Process appears in table  
? 4 applicabilities auto-created  
? Terminal shows: `ModelState.IsValid: True`

### **Before Fix Would Show:**
? `ModelState Error: The Service field is required.`

---

## 3?? **TEST: Edit Applicability**

### **URL:** `https://localhost:7081/Admin/Applicabilities`

### **Steps:**
1. Click edit icon (??) on any applicability
2. Toggle "Is Applicable" checkbox
3. Click "Update Applicability"

### **Expected:**
? Page redirects to Applicabilities list  
? Green modal: "Applicability updated successfully!"  
? Status changed in table  
? Terminal shows: `ModelState.IsValid: True`

### **Before Fix Would Show:**
? `ModelState Error: The ServiceProcess field is required.`

---

## 4?? **TEST: Create Location**

### **URL:** `https://localhost:7081/Admin/CreateLocation`

### **Fill Form:**
- Name: `Test Location`
- Country: `Ireland`
- Region: `EMEA`
- Employee Count: `100`
- Latitude: `53.3498`
- Longitude: `-6.2603`

### **Expected:**
? Page redirects to Locations list  
? Green modal: "Location created successfully!"  
? Location appears in table  
? Terminal shows: `ModelState.IsValid: True`

### **New Validation:**
- Latitude must be -90 to 90
- Longitude must be -180 to 180
- Employee count must be 0+

---

## 5?? **TEST: Create Capability**

### **URL:** `https://localhost:7081/Admin/CreateCapability`

### **Fill Form:**
- Name: `Test Capability`
- Description: `Testing capability creation`
- Order: `99`
- Color: `#EC5A62` (Cardinal Red)

### **Expected:**
? Page redirects to Capabilities list  
? Green modal: "Capability created successfully!"  
? Capability appears in table  
? Terminal shows: `ModelState.IsValid: True`

### **New Validation:**
- Color must be valid hex format (#RRGGBB)

---

## 6?? **TEST: Edit Service**

### **URL:** `https://localhost:7081/Admin/Services`

### **Steps:**
1. Click edit icon on any service
2. Change any field
3. Click "Update Service"

### **Expected:**
? Page redirects to Services list  
? Green modal: "Service updated successfully!"  
? Changes reflected in table

---

## 7?? **TEST: Edit Process**

### **URL:** `https://localhost:7081/Admin/Processes`

### **Steps:**
1. Click edit icon on any process
2. Change any field
3. Click "Update Process"

### **Expected:**
? Page redirects to Processes list  
? Green modal: "Process updated successfully!"  
? Changes reflected in table

---

## 8?? **TEST: Edit Location**

### **URL:** `https://localhost:7081/Admin/Locations`

### **Steps:**
1. Click edit icon on any location
2. Change any field
3. Click "Update Location"

### **Expected:**
? Page redirects to Locations list  
? Green modal: "Location updated successfully!"  
? Changes reflected in table

---

## 9?? **TEST: Edit Capability**

### **URL:** `https://localhost:7081/Admin/Capabilities`

### **Steps:**
1. Click edit icon on any capability
2. Change any field
3. Click "Update Capability"

### **Expected:**
? Page redirects to Capabilities list  
? Green modal: "Capability updated successfully!"  
? Changes reflected in table

---

## ?? **TEST: Delete Operations**

### **For Each Entity (Service, Process, Location, Capability):**

### **Steps:**
1. Click delete button (??? red trash icon)
2. Orange warning modal appears
3. Shows item name
4. Click "Yes, Delete It"

### **Expected:**
? Modal closes  
? Page redirects to list  
? Green modal: "[Item] deleted successfully!"  
? Item removed from table

---

## ?? **VALIDATION TESTS**

### **Test Required Field Validation:**

**Try to create a service WITHOUT filling required fields:**

1. Go to CreateService
2. Leave Name empty
3. Don't select capability
4. Click submit

**Expected:**
? Red validation errors appear  
? "Service name is required"  
? "Please select a capability"  
? Form doesn't submit

### **Test Range Validation:**

**Try to create a location with invalid coordinates:**

1. Go to CreateLocation
2. Enter Latitude: `100` (invalid, must be -90 to 90)
3. Click submit

**Expected:**
? Red validation error  
? "Latitude must be between -90 and 90"  
? Form doesn't submit

### **Test Hex Color Validation:**

**Try to create a capability with invalid color:**

1. Go to CreateCapability
2. Manually change color value in HTML to `#ZZZZZZ` (invalid)
3. Click submit

**Expected:**
? Validation error  
? "Please enter a valid hex color"

---

## ?? **TERMINAL LOG CHECKLIST**

When testing, watch the terminal for these logs:

### **? Success Pattern:**
```
info: [EntityName] POST called - ModelState.IsValid: True
info: [Entity] Details - Name: xxx, [FK]Id: X, Order: X
info: [Entity] saved with ID: X
```

### **? Error Pattern (Should NOT See Anymore):**
```
warn: ModelState Error: The [NavigationProperty] field is required.
```

---

## ?? **COMPLETE TEST MATRIX**

| Entity | Create | Edit | Delete | Expected Result |
|--------|--------|------|--------|-----------------|
| Service | ? | ? | ? | All work |
| Process | ? | ? | ? | All work |
| Applicability | N/A | ? | N/A | Works |
| Location | ? | ? | ? | All work |
| Capability | ? | ? | ? | All work |

---

## ? **SUCCESS CRITERIA**

You'll know everything is fixed when:

1. ? All create forms submit successfully
2. ? All edit forms submit successfully
3. ? All delete operations work
4. ? Success modals appear for all operations
5. ? Terminal shows `ModelState.IsValid: True` for all operations
6. ? NO "field is required" errors for navigation properties
7. ? Proper validation errors for actual missing data
8. ? Data saves to database correctly
9. ? Can create multiple items without issues
10. ? Foreign key relationships work correctly

---

## ?? **DIAGNOSTIC COMMANDS**

If any operation fails, run in browser console:

```javascript
// Check form validation
var form = document.querySelector('form');
console.log('Form valid:', form.checkValidity());

// Check form data
var formData = new FormData(form);
for (var pair of formData.entries()) {
    console.log(pair[0] + ':', pair[1]);
}

// Check for JavaScript errors
console.log('Errors:', 'Check above for red errors');
```

---

## ?? **TESTING CHECKLIST**

- [ ] Create Service - Works
- [ ] Create Process - Works
- [ ] Edit Applicability - Works
- [ ] Create Location - Works
- [ ] Create Capability - Works
- [ ] Edit Service - Works
- [ ] Edit Process - Works
- [ ] Edit Location - Works
- [ ] Edit Capability - Works
- [ ] Delete Service - Works
- [ ] Delete Process - Works
- [ ] Delete Location - Works
- [ ] Delete Capability - Works
- [ ] Validation errors display correctly
- [ ] Success modals appear
- [ ] No navigation property errors
- [ ] Terminal logs show success

---

## ?? **QUICK TEST (5 Minutes)**

**Minimum test to verify fix:**

1. ? Create one service
2. ? Create one process for that service
3. ? Edit one applicability
4. ? Create one location
5. ? Create one capability

**If all 5 work ? FIX SUCCESSFUL!** ??

---

**RESTART APP AND START TESTING NOW!** 

All CRUD operations should work perfectly! ??
