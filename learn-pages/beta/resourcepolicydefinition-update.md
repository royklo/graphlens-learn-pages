---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Update resourcePolicyDefinition - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update a [resourcePolicyDefinition](resources/resourcepolicydefinition) object.

The service extracts metadata from the updated Rego policy. Updating a definition with changed Rego source creates a new current version and moves its previous current version into **previousVersions**. Resubmitting identical Rego source succeeds without creating a new version. For a changed policy, the new semantic version must be greater than the current version. For example, updating version `1.0.0` to `1.1.0` makes version `1.0.0` available at `/admin/resourcePolicy/definitions/{uniqueName}/previousVersions/1.0.0`. Existing assignments remain pinned to their referenced version. This method updates customer-authored definitions; built-in definitions are read-only.

Changing **paramsSchema** requires an increase to the major version. For example, if the current version is `1.2.0`, a schema change requires `2.0.0` or a later major version, not `1.3.0`. You can't change `__metadata__.selector.resourceName` for an existing definition, such as from `microsoft.graph.application` to `microsoft.graph.group`.

Retrieve the current definition and supply its ETag in the `If-Match` header. When changing the Rego source, a stale ETag causes `412 Precondition Failed`; retrieve the latest definition before retrying the update.

For policy structure, metadata, parameters, and examples, see [Author policies with Rego](/en-us/entra/id-governance/tenant-governance/resource-policy-rego).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyDefinition.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyDefinition.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /admin/resourcePolicy/definitions/{resourcePolicyDefinition-uniqueName}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | `application/json` or `text/plain`. Required. |
| If-Match | Required. The current definition's ETag, returned in `@odata.etag` for JSON or the `ETag` header for a plain-text GET response. |

## Request body

For `Content-Type: application/json`, supply the following properties. JSON-escape the Rego policy text and supply it as a string in **rule.policy**.

| Property | Type | Description |
| --- | --- | --- |
| rule | [resourcePolicyRule](resources/resourcepolicyrule) | The Rego policy in **rule.policy**. The service computes **rule.appliesTo** and the definition metadata. |

For `Content-Type: text/plain`, supply the unescaped Rego policy as the entire body.

For either format, the unique name in the request URL must match the unique name in the Rego package. If the JSON body also specifies **uniqueName**, it must match as well. The package name supplies the new version, such as `package graph.require_application_name["1.1.0"]`; applicability comes from `__metadata__.selector`. For details, see [resourcePolicyDefinition](resources/resourcepolicydefinition).

## Response

If successful, this method returns `204 No Content` with no response body.

## Examples

### Example 1: Update a definition with JSON

#### Request

```http
PATCH https://graph.microsoft.com/beta/admin/resourcePolicy/definitions/require_application_name
Content-Type: application/json
If-Match: "972dd856-91ff-4539-be09-50ea8235b76c"

{
  "rule": {
    "policy": "package graph.require_application_name[\"1.1.0\"]\n\n__metadata__ := {\n  \"title\": \"Require an application name\",\n  \"description\": \"Require applications to have a display name\",\n  \"category\": \"identityAndTenant\",\n  \"selector\": {\n    \"resourceName\": \"microsoft.graph.application\",\n    \"operations\": [\n      \"create\"\n    ]\n  }\n}\n\ndefault deny := {\"result\": false, \"reasons\": []}\n\ndeny := {\"result\": true, \"reasons\": [\"A display name is required.\"]} if {\n  object.get(input.resource, \"displayName\", \"\") == \"\"\n}\n"
  }
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Update a definition with a plain-text policy

The package name identifies the same definition as the request URL and supplies version `1.1.0`.

#### Request

```http
PATCH https://graph.microsoft.com/beta/admin/resourcePolicy/definitions/require_application_name
Content-Type: text/plain
If-Match: "972dd856-91ff-4539-be09-50ea8235b76c"

package graph.require_application_name["1.1.0"]

__metadata__ := {
  "title": "Require an application name",
  "description": "Require applications to have a display name",
  "category": "identityAndTenant",
  "selector": {
    "resourceName": "microsoft.graph.application",
    "operations": ["create"]
  }
}

default deny := {"result": false, "reasons": []}

deny := {"result": true, "reasons": ["A display name is required."]} if {
  object.get(input.resource, "displayName", "") == ""
}
```

#### Response

```http
HTTP/1.1 204 No Content
```