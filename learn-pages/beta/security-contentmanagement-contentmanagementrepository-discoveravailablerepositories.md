---
ms.date: 2026-10-29T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# contentManagementRepository: discoverAvailableRepositories - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.contentManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Discover source-control repositories accessible through a supplied write-only **accessCredential**. The result contains up to 200 transient candidates and isn't paged.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Repository.Read.All | Repository.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Repository.Read.All | Repository.ReadWrite.All |

## HTTP request

```http
POST /security/contentManagement/repositories/microsoft.graph.security.contentManagement.discoverAvailableRepositories
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer token. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required when a JSON body is supplied. |

## Request body

In the request body, supply a JSON representation of the parameters. The following table describes the supported parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| accessCredential | [microsoft.graph.security.contentManagement.repositoryAccessCredential](resources/security-contentmanagement-repositoryaccesscredential) | Required. Provider credential authorizing repository discovery. Not persisted; used only for this call. Write-only; never returned. |

## Response

If successful, this action returns a `200 OK` response code and a collection of [microsoft.graph.security.contentManagement.discoveredRepository](resources/security-contentmanagement-discoveredrepository) objects in the response body.

## Examples

### Request

```http
POST https://graph.microsoft.com/beta/security/contentManagement/repositories/microsoft.graph.security.contentManagement.discoverAvailableRepositories
Content-Type: application/json

{
  "accessCredential": {
    "@odata.type": "#microsoft.graph.security.contentManagement.repositoryPatCredential",
    "token": "ghp_example_token"
  }
}
```

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.contentManagement.discoveredRepository",
      "url": "https://github.com/contoso/detections",
      "fullName": "contoso/detections",
      "branches": [
        "main",
        "dev"
      ]
    }
  ]
}
```