---
ms.date: 2025-04-21T00:00:00.0000000Z
updated_at: 2026-11-26T00:40:00.0000000Z
git_commit_id: 4e0fc72e3534046b781f28d448d9909ae7fb5b51
---

# Get usageRightsIncluded - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get the usage rights granted to the calling user for a specific sensitivity label that has admin-defined permissions.

Before calling this API, ensure that your organization meets the following requirements:

- **Conditional Access configuration:** If your organization uses Microsoft Entra Conditional Access policies that restrict access to cloud applications, exclude **Microsoft Information Protection Sync Service** (MIP Sync Service), application ID `870c4f2e-85b6-4d43-bdda-6ed9a579b725`, from the applicable policies. Otherwise, these policies can block sensitivity label and usage rights evaluation, resulting in authorization failures.
- **Rights Management activation:** Ensure that Azure Rights Management (Azure RMS) is activated for your organization. Azure RMS is required for sensitivity label protection and rights evaluation.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | SensitivityLabel.Read | SensitivityLabels.Read.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | SensitivityLabel.Read | SensitivityLabels.Read.All |

## HTTP request

```http
GET /security/dataSecurityAndGovernance/sensitivityLabels/{labelId}/rights
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Client-Request-Id | Optional. A client-generated GUID to trace the request. Recommended for troubleshooting. |

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [usageRights](resources/usagerights) enum values in the response body, representing the rights granted to the user for the specified label.

If the label is not found, doesn't have admin-defined protection, or the user doesn't have the `VIEW` right, the API might return an error response (for example, `403 Forbidden` or `404 Not Found`) with details in an [error object](/en-us/graph/errors).

## Examples

Request to get the rights for a specific sensitivity label `4e4234dd-377b-42a3-935b-0e42f138fa23` for the user.

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/security/dataSecurityAndGovernance/sensitivityLabels/4e4234dd-377b-42a3-935b-0e42f138fa23/rights?ownerEmail=bob@contoso.com
Authorization: Bearer {token}
Client-Request-Id: 7c9b1b4c-5b5a-4e3e-9f1b-2d9b0b4a9a0a
```

---

### Response

The following example shows the response containing the usage rights granted to the user.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#Collection(microsoft.graph.usageRights)",
  "id": "f306e677-4c14-4136-b2c3-d9c7dd448cc1",
  "ownerEmail": "bob@contoso.com",
  "value": "docEdit, edit, forward, print, reply, replyAll, view, extract, viewRightsData, objModel"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/usagerightsincluded-get?view=graph-rest-beta&accept=text/markdown)
