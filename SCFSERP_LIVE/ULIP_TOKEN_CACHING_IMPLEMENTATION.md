# ULIP Bearer Token Caching Implementation

## Problem Solved
ULIP API threatened to blacklist the account due to excessive login API calls. Previously, every "Gate In" button click was generating a new bearer token.

## Solution
Implemented a 24-hour token caching mechanism using ASP.NET Application state.

---

## How It Works

### Backend Changes (`ImportRemoteGateInController.cs`)

#### New Method: `GetULIPBearerToken()`
- **Purpose**: Get cached token or generate new one if expired
- **Cache Location**: `HttpContext.Application["ULIPBearerToken"]`
- **Cache Timestamp**: `HttpContext.Application["ULIPBearerTokenTimestamp"]`
- **Token Validity**: 24 hours (refreshes at 23.5 hours for safety margin)

**Logic Flow**:
```
1. Check if token exists in Application cache
2. Check if token timestamp exists
3. Calculate token age
4. If age < 23.5 hours → Return cached token
5. If age >= 23.5 hours or no token → Call ULIP login API
6. Store new token + timestamp in Application cache
7. Return new token
```

#### Updated Method: `CallULIPLDBAPI()`
- Simplified to only accept token from request parameter
- Removed hardcoded fallback tokens
- Returns error if no token provided

---

### Frontend Changes (`GIndex.cshtml`)

#### Updated: Gate In Button Handler
**Old Flow**:
```
Click → Call Login API → Get Token → Call LDB API → Navigate
```

**New Flow**:
```
Click → Get Cached Token → Call LDB API → Navigate
```

**Benefits**:
- Faster (no waiting for login API if token cached)
- Prevents account blacklisting
- Console shows token status (cached vs new)

#### Updated: Manual "Call API" Button
- Now calls `GetULIPBearerToken` instead of `CallULIPLoginAPI`
- Shows token status in alert dialog
- Useful for testing token caching

---

## Testing Instructions

### Test 1: Verify Token Caching
1. Click "Call API" button → Should show "New token generated"
2. Immediately click "Call API" again → Should show "Using cached token"
3. Check console for token age and expiry time

### Test 2: Verify Gate In Flow
1. Click any "Gate In" button
2. Check browser console:
   - First time: "✓ New token generated and cached for 24 hours"
   - Subsequent clicks: "✓ Using cached token (Age: X hours, Expires in: Y hours)"
3. Form should load with auto-filled container data

### Test 3: Verify Token Expiry
1. Wait 24+ hours (or manually clear Application cache)
2. Click "Gate In" button
3. Should automatically generate new token

---

## Benefits

✅ **Prevents Account Blacklisting**: Login API called once per 24 hours  
✅ **Better Performance**: No login delay on cached token usage  
✅ **Automatic Refresh**: Token refreshes 30 minutes before expiry  
✅ **Shared Across Users**: Application state is server-wide  
✅ **Transparent**: Users don't notice any difference  
✅ **Better Logging**: Console shows token status for debugging  

---

## Technical Details

### Cache Storage
- **Type**: ASP.NET Application State
- **Scope**: Server-wide (shared across all sessions)
- **Persistence**: In-memory (cleared on app restart)
- **Thread Safety**: Uses `Application.Lock()` / `Application.UnLock()`

### Token Lifecycle
- **Generated**: On first request or after 23.5 hours
- **Cached**: Immediately after generation
- **Expires**: After 24 hours (per ULIP specification)
- **Refresh Window**: 30 minutes before expiry (safety margin)

### API Endpoints

| Endpoint | Purpose | When Called |
|----------|---------|-------------|
| `GetULIPBearerToken` | Get/refresh cached token | Every Gate In click, Manual test |
| `CallULIPLDBAPI` | Fetch container data | After token retrieved |
| `StoreLDBDataInSession` | Store LDB data | Before form navigation |

---

## Maintenance

### Manually Clear Cache (if needed)
Add this admin endpoint to the controller:

```csharp
[HttpGet]
public ActionResult ClearULIPTokenCache()
{
    HttpContext.Application.Lock();
    HttpContext.Application["ULIPBearerToken"] = null;
    HttpContext.Application["ULIPBearerTokenTimestamp"] = null;
    HttpContext.Application.UnLock();
    return Content("ULIP token cache cleared successfully");
}
```

### Monitor Token Status
Add this admin endpoint to view current token status:

```csharp
[HttpGet]
public ActionResult ULIPTokenStatus()
{
    var cachedToken = HttpContext.Application["ULIPBearerToken"] as string;
    var tokenTimestamp = HttpContext.Application["ULIPBearerTokenTimestamp"] as DateTime?;
    
    if (string.IsNullOrEmpty(cachedToken) || !tokenTimestamp.HasValue)
    {
        return Content("No token currently cached");
    }
    
    TimeSpan tokenAge = DateTime.Now - tokenTimestamp.Value;
    TimeSpan remainingTime = TimeSpan.FromHours(24) - tokenAge;
    
    return Content($"Token Status:\n" +
                   $"Generated: {tokenTimestamp.Value:yyyy-MM-dd HH:mm:ss}\n" +
                   $"Age: {tokenAge.TotalHours:F2} hours\n" +
                   $"Remaining: {remainingTime.TotalHours:F2} hours\n" +
                   $"Token: {cachedToken.Substring(0, 30)}...");
}
```

---

## Files Modified

1. **scfs/Controllers/Import/ImportRemoteGateInController.cs**
   - Added: `GetULIPBearerToken()` method
   - Updated: `CallULIPLDBAPI()` method

2. **scfs/Views/ImportRemoteGateIn/GIndex.cshtml**
   - Updated: Gate In button click handler
   - Updated: Manual "Call API" button handler

---

## Date Implemented
2026-01-28

## Developer Notes
- Token stored in Application state (server-wide, in-memory)
- App pool recycle will clear cache → new token generated on next request
- Consider moving to Redis/database for multi-server scenarios
- Current implementation suitable for single-server deployment
