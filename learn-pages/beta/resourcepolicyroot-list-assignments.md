---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# List resourcePolicyAssignment objects - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the [resourcePolicyAssignment](resources/resourcepolicyassignment) objects in the tenant.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyAssignment.Read.All | ResourcePolicyAssignment.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyAssignment.Read.All | ResourcePolicyAssignment.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Reader* is the least privileged role supported for this operation.

## HTTP request

```http
GET /admin/resourcePolicy/assignments
```

## Optional query parameters

This method supports `$filter` on **isEnabled** (`eq`), **assignedPolicy/microsoft.graph.policyDefinitionReference/policyUniqueName** (`eq`), and **createdDateTime** and **lastModifiedDateTime** (`le`, `gt`). Cast **assignedPolicy** to [policyDefinitionReference](resources/policydefinitionreference) to filter by **policyUniqueName**, which isn't declared on the [assignedPolicyReference](resources/assignedpolicyreference) base type. For general information, see [OData query parameters](/en-us/graph/query-parameters).

Use `$expand=assignedPolicy/microsoft.graph.policyDefinitionReference/policyDefinition` to include each assignment's referenced [policy definition](resources/resourcepolicydefinition) inline. The `microsoft.graph.policyDefinitionReference` segment casts **assignedPolicy** to the type that declares the **policyDefinition** relationship.

Expanding the referenced definition also requires permission to read policy definitions. The least privileged combination is `ResourcePolicyAssignment.Read.All` and `ResourcePolicyDefinition.Read.All`.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body.

## Response

If successful, this method returns `200 OK` and a collection of [resourcePolicyAssignment](resources/resourcepolicyassignment) objects in the response body.

## Examples

### Example 1: List assignments

#### Request

```http
GET https://graph.microsoft.com/beta/admin/resourcePolicy/assignments
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.resourcePolicyAssignment",
      "@odata.etag": "\"c84ce7ba-aa4b-4f10-8f3a-7c65814597c1\"",
      "uniqueName": "tenant_application_baseline",
      "isEnabled": true,
      "scope": "/",
      "enforcementMode": "doNotEnforce",
      "createdDateTime": "2026-10-22T12:05:00Z",
      "lastModifiedDateTime": "2026-10-22T12:05:00Z",
      "deletedDateTime": null,
      "assignedPolicy": {
        "@odata.type": "#microsoft.graph.policyDefinitionReference",
        "policyUniqueName": "require_application_name",
        "version": "1.0.0"
      },
      "params": {}
    }
  ]
}
```

### Example 2: List assignments for a policy definition

Filter by **policyUniqueName** to retrieve assignments that reference `require_application_name`, regardless of their assigned version.

#### Request

```http
GET https://graph.microsoft.com/beta/admin/resourcePolicy/assignments?$filter=assignedPolicy/microsoft.graph.policyDefinitionReference/policyUniqueName eq 'require_application_name'
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.resourcePolicyAssignment",
      "@odata.etag": "\"c84ce7ba-aa4b-4f10-8f3a-7c65814597c1\"",
      "uniqueName": "tenant_application_baseline",
      "isEnabled": true,
      "scope": "/",
      "enforcementMode": "doNotEnforce",
      "createdDateTime": "2026-10-22T12:05:00Z",
      "lastModifiedDateTime": "2026-10-22T12:05:00Z",
      "deletedDateTime": null,
      "assignedPolicy": {
        "@odata.type": "#microsoft.graph.policyDefinitionReference",
        "policyUniqueName": "require_application_name",
        "version": "1.0.0"
      },
      "params": {}
    }
  ]
}
```

### Example 3: List assignments with their policy definitions

Use `$expand` to retrieve assignments and their referenced definitions in one request.

#### Request

```http
GET https://graph.microsoft.com/beta/admin/resourcePolicy/assignments?$expand=assignedPolicy/microsoft.graph.policyDefinitionReference/policyDefinition
```

#### Response

The response is shortened to show the assignment reference and expanded definition.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.resourcePolicyAssignment",
      "uniqueName": "tenant_application_baseline",
      "assignedPolicy": {
        "@odata.type": "#microsoft.graph.policyDefinitionReference",
        "policyUniqueName": "require_application_name",
        "version": "1.0.0",
        "policyDefinition": {
          "@odata.type": "#microsoft.graph.resourcePolicyDefinition",
          "uniqueName": "require_application_name",
          "displayName": "Require an application name",
          "version": "1.0.0"
        }
      }
    }
  ]
}
```