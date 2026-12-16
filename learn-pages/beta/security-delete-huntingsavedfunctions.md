---
updated_at: 2026-12-15T00:42:00.0000000Z
---

# Delete huntingSavedFunction - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a [huntingSavedFunction](resources/security-huntingsavedfunction) by its caller-provided ID.

Delegated calls respect the signed-in user's existing Defender hunting access. Application-only callers can delete only shared organizational functions.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatHunting.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatHunting.ReadWrite.All | Not available. |

## HTTP request

```http
DELETE /security/huntingSavedFunctions/{huntingSavedFunctionId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

The service doesn't expose an ETag or enforce `If-Match` version preconditions. Deletion uses last-write-wins semantics and can remove a function modified since it was last read.

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code.

Returns `404 Not Found` if the function doesn't exist or isn't visible to the caller.

## Examples

### Request

```http
DELETE https://graph.microsoft.com/beta/security/huntingSavedFunctions/function-001
```

### Response

```http
HTTP/1.1 204 No Content
```