---
ms.date: 2025-07-23T00:00:00.0000000Z
updated_at: 2025-08-20T01:15:00.0000000Z
git_commit_id: 396a80c37ad843a3c75069ccfc2e812c404ec58e
---

# List userPasswordResetsAndChangesSummary objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Gets a list of password resets and changes that occurred in a given aggregation window as defined in the [userPasswordResetsAndChangesSummary](resources/userpasswordresetsandchangessummary) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AuditLog.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AuditLog.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be an owner or member of the group or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Reports Reader
- Security Reader
- Security Administrator
- Global Reader

## HTTP request

```http
GET /reports/authenticationMethods/userPasswordResetsAndChangesSummary
```

## Optional query parameters

This method supports the `$filter`[OData query parameter](/en-us/graph/query-parameters) to help customize the response. You can apply `$filter` on one or more of the following properties of the [userPasswordResetsAndChangesSummary](resources/userpasswordresetsandchangessummary) resource.

| Property | Description | Example |
| --- | --- | --- |
| passwordResetsByAdminCount | Filter for results containing password resets by an admin greater than a specific number. | `/reports/authenticationMethods/userPasswordResetsAndChangesSummary?$filter=passwordResetsByAdminCount gt 10` |
| passwordResetsSelfServiceCount | Filter for results containing self service password resets greater than a specific number. | `/reports/authenticationMethods/userPasswordResetsAndChangesSummary?$filter=passwordResetsSelfServiceCount gt 10` |
| changePasswordSelfServiceCount | Filter for results containing self service password changes greater than a specific number. | `/reports/authenticationMethods/userPasswordResetsAndChangesSummary?$filter=changePasswordSelfServiceCount gt 10` |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [userPasswordResetsAndChangesSummary](resources/userpasswordresetsandchangessummary) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/reports/authenticationMethods/userPasswordResetsAndChangesSummary
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#reports/authenticationMethods/userPasswordResetsAndChangesSummary",  
  "value": [
    {
      "@odata.type": "#microsoft.graph.userPasswordResetsAndChangesSummary",
      "id": "8c50a914-4ca3-85fd-0939-251441259472",
      "aggregatedDateTime": "2025-07-16T16:19:18Z",
      "passwordResetsByAdminCount": 100,
      "passwordResetsSelfServiceCount": 75,
      "changePasswordSelfServiceCount": 100
    },

    {
      "@odata.type": "#microsoft.graph.userPasswordResetsAndChangesSummary",
      "id": "05c13e12-e8e7-4b8f-8963-db3257ddc39d",
      "aggregatedDateTime": "2025-07-05T16:19:18Z",
      "passwordResetsByAdminCount": 50,
      "passwordResetsSelfServiceCount": 0,
      "changePasswordSelfServiceCount": 10
    }    
  ]
}
```