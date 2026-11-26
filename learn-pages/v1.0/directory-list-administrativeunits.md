---
ms.date: 2024-10-29T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List administrativeUnits - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Retrieve a list of [administrativeUnit](resources/administrativeunit) objects.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AdministrativeUnit.Read.All | AdministrativeUnit.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AdministrativeUnit.Read.All | AdministrativeUnit.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be a member user or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Privileged Role Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
GET /directory/administrativeUnits
```

## Optional query parameters

This method supports the `$count`, `$select`, `$search`, `$filter` (`eq`), and `$expand`[OData query parameters](/en-us/graph/query-parameters) to help customize the response. Extension properties also support query parameters as follows:

| Extension type | Comments |
| --- | --- |
| Schema extensions | Returned only with `$select`. Supports `$filter` (`eq`). |
| Directory extensions | Returned by default. Supports `$filter` (`eq`). |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and collection of [administrativeUnit](resources/administrativeunit) objects in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/directory/administrativeUnits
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
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#directory/administrativeUnits",
    "value": [
        {
            "id": "4d7ea995-bc0f-45c0-8c3e-132e93bf95f8",
            "deletedDateTime": null,
            "displayName": "Seattle District Technical Schools",
            "description": "Seattle district technical schools administration",
            "isMemberManagementRestricted": false,
            "membershipRule": "(user.country -eq \"United States\")",
            "membershipType": "Dynamic",
            "membershipRuleProcessingState": "On",
            "visibility": "HiddenMembership"
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/directory-list-administrativeunits?view=graph-rest-beta&accept=text/markdown)
