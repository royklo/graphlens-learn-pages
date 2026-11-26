---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2024-11-27T15:54:00.0000000Z
git_commit_id: fd5f2260d0e5cf72fbe148c454a65a8d5ccd202d
---

# teamsAppInstallation in personal scope: upgrade - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Upgrade an [app installation](resources/teamsappinstallation) in the personal scope of the specified [user](resources/user) to the latest version of the app.

> 
> **Note:** This API works differently in one or more national clouds. For details, see [Microsoft Teams API implementation differences in national clouds](/en-us/graph/teamwork-national-cloud-differences).

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TeamsAppInstallation.ReadWriteSelfForUser | TeamsAppInstallation.ManageSelectedForUser, TeamsAppInstallation.ReadWriteAndConsentForUser, TeamsAppInstallation.ReadWriteAndConsentSelfForUser, TeamsAppInstallation.ReadWriteForUser, TeamsAppInstallation.ReadWriteSelectedForUser |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | TeamsAppInstallation.ReadWriteSelfForUser.All | TeamsAppInstallation.ManageSelectedForUser.All, TeamsAppInstallation.ReadWriteAndConsentForUser.All, TeamsAppInstallation.ReadWriteAndConsentSelfForUser.All, TeamsAppInstallation.ReadWriteForUser.All, TeamsAppInstallation.ReadWriteSelectedForUser.All |

## HTTP request

```http
POST /users/{user-id | user-principal-name}/teamwork/installedApps/{app-installation-id}/upgrade
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply a JSON representation of the properties.

The following table shows the properties that can be used with this method.

| Parameter | Type | Description |
| --- | --- | --- |
| consentedPermissionSet | [teamsAppPermissionSet](resources/teamsappdefinition) | Set of resource-specific permissions that are being consented to. Optional. |

> 
> **Note:** The permissions consented to during the install must be the same as the resource-specific permissions present in the [teamsAppDefinition](resources/teamsappdefinition) of the app. To get the application and delegated resource-specific permissions, see [List apps installed in the personal scope of a user](userteamwork-list-installedapps). If only delegated resource-specific permissions are present in the **teamsAppDefinition**, then the permissions can be omitted from the request body.

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Upgrade a specific app installed for a user

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/users/5b649834-7412-4cce-9e69-176e95a394f5/teamwork/installedApps/NWI2NDk4MzQtNzQxMi00Y2NlLTllNjktMTc2ZTk1YTM5NGY1IyNhNmI2MzM2NS0zMWE0LTRmNDMtOTJlYy03MTBiNzE1NTdhZjk/upgrade
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Upgrade a specific app installed for a user and consent to the resource specific permissions

To get the list of resource-specific permissions required by the app, get the app from the **appCatalog**. For details, see [List apps installed in the personal scope of a user](userteamwork-list-installedapps).

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/users/5b649834-7412-4cce-9e69-176e95a394f5/teamwork/installedApps/NWI2NDk4MzQtNzQxMi00Y2NlLTllNjktMTc2ZTk1YTM5NGY1IyNhNmI2MzM2NS0zMWE0LTRmNDMtOTJlYy03MTBiNzE1NTdhZjk/upgrade
Content-Type: application/json

{
  "consentedPermissionSet": {
    "resourceSpecificPermissions": [
      {
        "permissionValue": "TeamsActivity.Send.User",
        "permissionType": "Application"
      }
    ]
  }
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/userteamwork-teamsappinstallation-upgrade?view=graph-rest-beta&accept=text/markdown)
