---
updated_at: 2026-03-21T00:39:00.0000000Z
---

# Delete userConfiguration - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a [userConfiguration](resources/userconfiguration) object.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | MailboxConfigItem.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | MailboxConfigItem.ReadWrite | Not available. |
| Application | MailboxConfigItem.ReadWrite | Not available. |

## HTTP request

```http
DELETE /me/mailFolders/{mailFolderId}/userConfigurations/{userConfigurationId}
DELETE /users/{usersId}/mailFolders/{mailFolderId}/userConfigurations/{userConfigurationId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/me/mailFolders/inbox/userConfigurations/MyApp
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```