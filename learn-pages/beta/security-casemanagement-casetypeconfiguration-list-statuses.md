---
ms.date: 2026-07-20T00:00:00.0000000Z
updated_at: 2026-11-10T23:40:00.0000000Z
git_commit_id: 63ee6155ea0513c814081f2ba1d1f35f66a59046
---

# List statuses - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.caseManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the [statusDefinition](resources/security-casemanagement-statusdefinition) objects that make up the allowed status tree for a [caseTypeConfiguration](resources/security-casemanagement-casetypeconfiguration). Each top-level status carries its inline custom statuses in the **customStatuses** property.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CaseManagement.Read.All | CaseManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CaseManagement.Read.All | CaseManagement.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This API supports the following built-in roles:

- Global Reader
- Security Reader
- Security Operator
- Security Administrator

## HTTP request

```http
GET /security/caseManagement/caseTypeConfigurations/{caseTypeConfigurationId}/statuses
```

## Optional query parameters

This method supports the `$count`, `$filter`, `$orderby`, `$select`, and `$top` OData query parameters. The `$skip` query parameter isn't supported. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [statusDefinition](resources/security-casemanagement-statusdefinition) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/security/caseManagement/caseTypeConfigurations/incidentCase/statuses
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#security/caseManagement/caseTypeConfigurations('incidentCase')/statuses",
  "value": [
    {
      "id": "2b1f4e6a-9c3d-4b7a-8e21-5f6a7b8c9d01",
      "displayName": "Active",
      "sortOrder": 1,
      "customStatuses": [
        {
          "customStatusId": "3c2f5e7b-0d4e-4c8b-9f32-6a7b8c9d0e12",
          "displayName": "Triage",
          "sortOrder": 1,
          "isFinal": false
        }
      ]
    },
    {
      "id": "4d3f6e8c-1e5f-4d9c-a043-7b8c9d0e1f23",
      "displayName": "Resolved",
      "sortOrder": 2,
      "customStatuses": [
        {
          "customStatusId": "5e4f7e9d-2f60-4ead-b154-8c9d0e1f2a34",
          "displayName": "Closed - Fixed",
          "sortOrder": 1,
          "isFinal": true
        }
      ]
    }
  ]
}
```