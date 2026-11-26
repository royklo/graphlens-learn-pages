---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# Upsert resourcePolicyAssignment - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [resourcePolicyAssignment](resources/resourcepolicyassignment) if it doesn't exist, or update it if it exists.

The unique name in the request URL identifies the object. Supply the fields needed to create the object if it doesn't exist. An existing object is updated with a `204 No Content` response.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyAssignment.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyAssignment.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /admin/resourcePolicy/assignments/{resourcePolicyAssignment-uniqueName}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| Prefer | `create-if-missing`. Required to create an object when the unique name doesn't exist. |

## Request body

In the request body, supply the following properties.

| Property | Type | Description |
| --- | --- | --- |
| assignedPolicy | [assignedPolicyReference](resources/assignedpolicyreference) | Required when creating an assignment. A **policyDefinitionReference** with `@odata.type`, **policyUniqueName**, and **version**. |
| enforcementMode | [enforcementMode](resources/enums#enforcementmode-values) | Controls whether the effect is applied. The default is `doNotEnforce`. The possible values are: `doNotEnforce`, `enforce`, `unknownFutureValue`. |
| isEnabled | Boolean | Whether the assignment is evaluated. The default is `true`. |
| params | [Json](resources/json) | The parameter values validated against the referenced definition's **paramsSchema**. |
| scope | String | The assignment scope. Currently only `/` (tenant-wide) is supported and is the default. |

## Response

If the object is created, this method returns `201 Created` and a [resourcePolicyAssignment](resources/resourcepolicyassignment) object. If the object is updated, it returns `204 No Content` with no response body.

## Examples

### Example 1: Create an object that doesn't exist

#### Request

```http
PATCH https://graph.microsoft.com/beta/admin/resourcePolicy/assignments/tenant_application_baseline
Content-Type: application/json
Prefer: create-if-missing

{
  "isEnabled": true,
  "scope": "/",
  "enforcementMode": "doNotEnforce",
  "assignedPolicy": {
    "@odata.type": "#microsoft.graph.policyDefinitionReference",
    "policyUniqueName": "require_application_name",
    "version": "1.0.0"
  }
}
```

#### Response

```http
HTTP/1.1 201 Created
Content-Type: application/json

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
```

### Example 2: Update an existing object

#### Request

```http
PATCH https://graph.microsoft.com/beta/admin/resourcePolicy/assignments/tenant_application_baseline
Content-Type: application/json
Prefer: create-if-missing

{
  "isEnabled": true,
  "scope": "/",
  "enforcementMode": "doNotEnforce",
  "assignedPolicy": {
    "@odata.type": "#microsoft.graph.policyDefinitionReference",
    "policyUniqueName": "require_application_name",
    "version": "1.0.0"
  }
}
```

#### Response

```http
HTTP/1.1 204 No Content
```