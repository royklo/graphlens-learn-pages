---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-04-07T22:18:00.0000000Z
git_commit_id: 9457d214a76a937894f10214bc7813882bbde483
---

# Get directoryObject - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the properties and relationships of a directoryObject object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Directory.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Directory.Read.All | Not available. |

## HTTP request

```http
GET /directoryObjects/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and [directoryObject](resources/directoryobject) object in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/directoryObjects/{id}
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#directoryObjects/$entity",
    "@odata.type": "#microsoft.graph.user",
    "@odata.id": "https://graph.microsoft.com/v2/84841066-274d-4ec0-a5c1-276be684bdd3/directoryObjects/6ea91a8d-e32e-41a1-b7bd-d2d185eed0e0/Microsoft.DirectoryServices.User",
    "id": "6ea91a8d-e32e-41a1-b7bd-d2d185eed0e0",
    "accountEnabled": true,
    "displayName": "Conf Room Adams",
    "mail": "Adams@Contoso.com",
    "mailNickname": "Adams",
    "proxyAddresses": [
        "SMTP:Adams@Contoso.com"
    ],
    "refreshTokensValidFromDateTime": "2021-08-09T09:30:59Z",
    "signInSessionsValidFromDateTime": "2021-08-09T09:30:59Z",
    "userPrincipalName": "Adams@Contoso.com",
    "userType": "Member",
    "identities": [
        {
            "signInType": "userPrincipalName",
            "issuer": "Contoso.com",
            "issuerAssignedId": "Adams@Contoso.com"
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/directoryobject-get?view=graph-rest-1.0&accept=text/markdown)
