---
updated_at: 2026-12-11T00:38:00.0000000Z
---

# List delegators - Microsoft Graph beta

Namespace: microsoft.graph

Caution

The call delegation APIs in Microsoft Graph beta are deprecated and will stop returning data on December 31, 2026. Don't use these APIs in new applications. For administrative scenarios, use [Get-CsUserCallingSettings](/en-us/powershell/module/microsoftteams/get-csusercallingsettings) in Microsoft Teams PowerShell to view a user's delegates and delegators. This cmdlet isn't a drop-in replacement for applications that require a Microsoft Graph REST API. This deprecation applies to the Microsoft Graph APIs, not to the call delegation feature in Microsoft Teams.

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of all delegators for a user.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CallDelegation.Read | CallDelegation.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

To list all delegators for the signed-in user (`/me`) or a specific user (`/users/{userId}/`):

```http
GET /me/communications/callSettings/delegators
GET /users/{userId}/communications/callSettings/delegators
```

## Optional query parameters

This method supports the `filter` and `count` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

| Scenario | Parameter | Example |
| --- | --- | --- |
| Get the delegators who granted the signed-in user permission to perform calls. | `$filter` | `GET /me/communications/callSettings/delegators?$filter=allowedActions/makeCalls eq true` |
| Get the number of delegators configured for the signed-in user. | `$count` | `GET /me/communications/callSettings/delegators?$count=true` |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [delegationSettings](resources/delegationsettings) objects in the response body.

## Examples

### Example 1: Get all delegators

The following example shows how to get all delegators for the signed-in user (`me`).

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/me/communications/callSettings/delegators
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.delegationSettings",
      "id": "62de48e1-a72c-40db-9193-a3bd8cf167c9",
      "createdDateTime": "2025-01-01T00:00:00Z",
      "isActive": true,
      "allowedActions": {
        "@odata.type": "microsoft.graph.delegateAllowedActions",
        "makeCalls": true,
        "receiveCalls": true,
        "manageCallAndDelegateSettings": true,
        "pickUpHeldCalls": true,
        "joinActiveCalls": false
      }
    },
    {
      "@odata.type": "#microsoft.graph.delegationSettings",
      "id": "739cfec7-7956-409a-a1c8-a76daab23c2a",
      "createdDateTime": "2025-02-01T00:00:00Z",
      "isActive": true,
      "allowedActions": {
        "@odata.type": "microsoft.graph.delegateAllowedActions",
        "makeCalls": false,
        "receiveCalls": true,
        "manageCallAndDelegateSettings": true,
        "pickUpHeldCalls": true,
        "joinActiveCalls": false
      }
    }
  ]
}
```

### Example 2: Get all delegators who are able to make calls

The following example shows how to get all delegators who area able to make calls.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/me/communications/callSettings/delegators?filter=allowedActions/makeCalls eq true 
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.delegationSettings",
      "id": "62de48e1-a72c-40db-9193-a3bd8cf167c9",
      "createdDateTime": "2025-01-01T00:00:00Z",
      "isActive": true,
      "allowedActions": {
        "@odata.type": "microsoft.graph.delegateAllowedActions",
        "makeCalls": true,
        "receiveCalls": true,
        "manageCallAndDelegateSettings": true,
        "pickUpHeldCalls": true,
        "joinActiveCalls": false
      }
    }
  ]
}
```