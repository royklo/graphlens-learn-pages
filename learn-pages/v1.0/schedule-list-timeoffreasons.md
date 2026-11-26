---
ms.date: 2024-09-18T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List timeOffReasons - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get the list of [timeOffReasons](resources/timeoffreason) in a [schedule](resources/schedule).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Schedule.Read.All | Schedule.ReadWrite.All, Group.Read.All, Group.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Schedule.Read.All | Schedule.ReadWrite.All |

> 
> **Note**: This API supports admin permissions. Users with admin roles can access groups that they are not a member of.

## HTTP request

```http
GET /teams/{teamId}/schedule/timeOffReasons
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| MS-APP-ACTS-AS (deprecated) | A user ID (GUID). Required only if the authorization token is an application token; otherwise, optional. The `MS-APP-ACTS-AS` header is deprecated and no longer required with application tokens. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [timeOffReason](resources/timeoffreason) objects in the response body.

## Example

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/teams/{teamId}/schedule/timeOffReasons
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "value": [
        {
            "id": "TOR_7e5935da-7031-4dc1-850b-7304dbb822af",
            "createdDateTime": null,
            "lastModifiedDateTime": "2024-11-29T07:46:02.635Z",
            "displayName": "Parental Leave",
            "iconType": "cake",
            "isActive": false,
            "lastModifiedBy": {
                "application": null,
                "device": null,
                "user": {
                    "id": "24af8b1e-f894-491c-bde2-0c705ef3fbcd",
                    "displayName": "John Doe",
                    "userIdentityType": "aadUser",
                    "tenantId": null
                }
            },
            "code": "ParentalLeave"
        },
        {
            "id": "TOR_078523b9-8c8e-4a2b-8c20-3a3b52410975",
            "createdDateTime": null,
            "lastModifiedDateTime": "2024-11-29T07:34:58.879Z",
            "displayName": "Sick Day",
            "iconType": "doctor",
            "isActive": false,
            "lastModifiedBy": {
                "application": null,
                "device": null,
                "user": {
                    "id": "24af8b1e-f894-491c-bde2-0c705ef3fbcd",
                    "displayName": "John Doe",
                    "userIdentityType": "aadUser",
                    "tenantId": null
                }
            },
            "code": null
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/schedule-list-timeoffreasons?view=graph-rest-beta&accept=text/markdown)
