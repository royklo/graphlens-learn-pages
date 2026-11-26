---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# Get resourcePolicyDefinitionVersion - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read a previous [resourcePolicyDefinitionVersion](resources/resourcepolicydefinitionversion) of an active customer-authored or built-in policy definition.

Set `Accept: text/plain` to retrieve the unescaped Rego policy for an individual previous version.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyDefinition.Read.All | ResourcePolicyDefinition.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyDefinition.Read.All | ResourcePolicyDefinition.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Reader* is the least privileged role supported for this operation.

## HTTP request

```http
GET /admin/resourcePolicy/definitions/{resourcePolicyDefinition-uniqueName}/previousVersions/{resourcePolicyDefinitionVersion-version}
GET /admin/resourcePolicy/builtInDefinitions/{resourcePolicyDefinition-uniqueName}/previousVersions/{resourcePolicyDefinitionVersion-version}
```

## Request headers

| Name | Description |
| --- | --- |
| Accept | `application/json` (default) or `text/plain`. Optional. Use `text/plain` to retrieve the unescaped Rego policy. |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body.

## Response

If successful, this method returns `200 OK`. With `Accept: application/json`, or when **Accept** is omitted, the response body is a [resourcePolicyDefinitionVersion](resources/resourcepolicydefinitionversion) object. With `Accept: text/plain`, the response has `Content-Type: text/plain` and contains only the unescaped Rego policy for the requested version, without a JSON wrapper.

## Examples

### Example 1: Get a previous version as JSON

#### Request

```http
GET https://graph.microsoft.com/beta/admin/resourcePolicy/definitions/require_application_name/previousVersions/1.0.0
Accept: application/json
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.resourcePolicyDefinitionVersion",
  "version": "1.0.0",
  "lastModifiedDateTime": "2026-10-22T12:00:00Z",
  "policy": "package graph.require_application_name[\"1.0.0\"]\n\n__metadata__ := {\n  \"title\": \"Require an application name\",\n  \"description\": \"Require applications to have a display name\",\n  \"category\": \"identityAndTenant\",\n  \"selector\": {\n    \"resourceName\": \"microsoft.graph.application\",\n    \"operations\": [\n      \"create\",\n      \"updateOrUpsert\"\n    ]\n  }\n}\n\ndefault deny := {\"result\": false, \"reasons\": []}\n\ndeny := {\"result\": true, \"reasons\": [\"A display name is required.\"]} if {\n  object.get(input.resource, \"displayName\", \"\") == \"\"\n}\n",
  "paramsSchema": null
}
```

### Example 2: Get a previous version as a plain-text policy

#### Request

```http
GET https://graph.microsoft.com/beta/admin/resourcePolicy/definitions/require_application_name/previousVersions/1.0.0
Accept: text/plain
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: text/plain

package graph.require_application_name["1.0.0"]

__metadata__ := {
  "title": "Require an application name",
  "description": "Require applications to have a display name",
  "category": "identityAndTenant",
  "selector": {
    "resourceName": "microsoft.graph.application",
    "operations": ["create", "updateOrUpsert"]
  }
}

default deny := {"result": false, "reasons": []}

deny := {"result": true, "reasons": ["A display name is required."]} if {
  object.get(input.resource, "displayName", "") == ""
}
```