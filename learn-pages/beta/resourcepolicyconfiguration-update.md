---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Update resourcePolicyConfiguration - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the tenant-wide [resourcePolicyConfiguration](resources/resourcepolicyconfiguration) singleton.

Retrieve the current configuration and supply its `@odata.etag` value in the `If-Match` header to protect against concurrent changes. A stale ETag causes `412 Precondition Failed`; retrieve the latest configuration before retrying the update. When configuring the singleton for the first time, the initial GET response represents the default configuration and has no ETag.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyConfiguration.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyConfiguration.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /admin/resourcePolicy/configuration
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| If-Match | The current configuration's ETag, returned in `@odata.etag`. Use when updating a stored configuration. |

## Request body

In the request body, supply the following properties.

| Property | Type | Description |
| --- | --- | --- |
| privilegedReadSetting | [privilegedReadSetting](resources/privilegedreadsetting) | The privileged-read application setting. Setting **appId** activates that application; setting it to null disables privileged reads. |

## Response

Updating a stored configuration returns `204 No Content`. Setting **privilegedReadSetting.appId** to a valid application ID for the first time creates the stored configuration and returns `201 Created`. By default, neither response has a response body.

## Examples

### Example 1: Update a stored configuration

#### Request

```http
PATCH https://graph.microsoft.com/beta/admin/resourcePolicy/configuration
Content-Type: application/json
If-Match: "81c7c027-5530-4cd8-a915-110813a315ed"

{
  "privilegedReadSetting": {
    "appId": "47f68495-2543-41f3-85cd-bfa4da6c615a"
  }
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Configure the privileged-read application for the first time

The initial default configuration has no ETag, so this request doesn't include `If-Match`.

#### Request

```http
PATCH https://graph.microsoft.com/beta/admin/resourcePolicy/configuration
Content-Type: application/json

{
  "privilegedReadSetting": {
    "appId": "47f68495-2543-41f3-85cd-bfa4da6c615a"
  }
}
```

#### Response

```http
HTTP/1.1 201 Created
```