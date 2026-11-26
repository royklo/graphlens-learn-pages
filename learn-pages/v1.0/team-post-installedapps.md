---
ms.date: 2024-10-17T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Add app to team - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Install an [app](resources/teamsapp) to the specified [team](resources/team).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | TeamsAppInstallation.ReadWriteSelfForTeam^1^, TeamsAppInstallation.ReadWriteForTeam^1^, TeamsAppInstallation.ReadWriteAndConsentSelfForTeam, Group.ReadWrite.All^2^, Directory.ReadWrite.All^2^ |
| Delegated (personal Microsoft account) | Not supported. |
| Application | TeamsAppInstallation.ReadWriteSelfForTeam.All^1^, TeamsAppInstallation.ReadWriteForTeam.All^1^, TeamsAppInstallation.ReadWriteAndConsentForTeam.All, TeamsAppInstallation.ReadWriteAndConsentSelfForTeam.All, Group.ReadWrite.All^2^, Directory.ReadWrite.All^2^ |

> 
> **Note**: ^1^ These permissions cannot be used to install apps that require consent to [resource-specific consent](/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent) permissions ^2^ These permissions are supported only for backward compatibility. We recommend that you update your solutions to use an alternative permission and avoid using these permissions going forward.

## HTTP request

```http
POST /teams/{team-id}/installedApps
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

The request body should include the generated app ID of the catalog app. For more information, see [teamsApp properties](resources/teamsapp#properties).

The following table lists additional properties that can be included in the request body.

| Property | Type | Description |
| --- | --- | --- |
| teamsApp | String | The ID of the app to add. |
| consentedPermissionSet | [teamsAppPermissionSet](resources/teamsapppermissionset) | The set of resource-specific permissions that are being consented to. |

> 
> **Note**: The permissions consented to during the installation must match the resource-specific permissions specified in the [teamsAppDefinition](resources/teamsappdefinition) of the app. To get the application and delegated resource-specific permissions, see [Example 6](appcatalogs-list-teamsapps#example-6-list-applications-with-a-given-id-and-return-only-the-resource-specific-permissions-required-by-the-app). If only delegated resource-specific permissions are specified in the **teamsAppDefinition**, permissions can be omitted in the request body.

## Response

If successful, this method returns a `200 OK` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Install an app in a team

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/teams/87654321-0abc-zqf0-321456789q/installedApps
Content-type: application/json

{
   "teamsApp@odata.bind":"https://graph.microsoft.com/v1.0/appCatalogs/teamsApps/12345678-9abc-def0-123456789a"
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
```

### Example 2: Install an app in a team with consent to the resource-specific permissions required by the app

To get the list of resource-specific permissions required by the app, get the app from **appCatalog**, as shown in [Example 6](appcatalogs-list-teamsapps#example-6-list-applications-with-a-given-id-and-return-only-the-resource-specific-permissions-required-by-the-app).

#### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/teams/7023576d-9e40-47ca-9cf2-daae6838e785/installedApps
Content-Type: application/json

{
  "teamsApp@odata.bind" : "https://graph.microsoft.com/v1.0/appCatalogs/teamsApps/7023576d-9e40-47ca-9cf2-daae6838e785",
    "consentedPermissionSet": {
        "resourceSpecificPermissions": [
        {
          "permissionValue": "OnlineMeeting.ReadBasic.Chat",
          "permissionType": "delegated"
        },
        {
          "permissionValue": "ChatMessage.Read.Chat",
          "permissionType": "application"
        }]
      }
}
```

---

#### Response

```http
HTTP/1.1 201 Created
```

If your call results in an error message that states `The required permissions have not been consented to by the caller`, the request body doesn't specify all the RSC permissions required by the app to which the user must grant consent. Make sure that you build your request as shown in the example.

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/team-post-installedapps?view=graph-rest-beta&accept=text/markdown)
