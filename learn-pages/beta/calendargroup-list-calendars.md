---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2026-10-10T00:49:00.0000000Z
git_commit_id: 4129ab4d535a3307f2b7f621386eeadda5ebed35
---

# List calendars - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve a list of calendars belonging to a calendar group.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Calendars.ReadBasic | Calendars.ReadWrite, Calendars.Read, Calendars.Read.Shared |
| Delegated (personal Microsoft account) | Calendars.ReadBasic | Calendars.ReadWrite, Calendars.Read, Calendars.Read.Shared |
| Application | Calendars.ReadBasic | Calendars.ReadWrite, Calendars.Read |

## HTTP request

A user's default [calendarGroup](resources/calendargroup).

```http
GET /me/calendars
GET /users/{id | userPrincipalName}/calendars
```

Any [calendarGroup](resources/calendargroup) of a user.

```http
GET /me/calendarGroups/{id}/calendars
GET /users/{id | userPrincipalName}/calendarGroups/{id}/calendars
```

## Optional query parameters

This method supports the [OData Query Parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and collection of [Calendar](resources/calendar) objects in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/me/calendarGroups/{id}/calendars
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "value": [
    {
      "id": "AAMkADYCQM0GfRAAAcrRD-AAA=",
      "name": "Marketing calendar",
      "color": "auto",
      "calendarGroupId": "AAMkAGRkZTFiMDQxLWYz=",
      "changeKey": "4xTfgHLeDkOqYVAkDNBn0QAAHKl46A==",
      "canShare": true,
      "canViewPrivateItems": true,
      "canEdit": true,
      "owner": {
        "name": "Adele Vance",
        "address": "adelev@contoso.com"
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/calendargroup-list-calendars?view=graph-rest-1.0&accept=text/markdown)
