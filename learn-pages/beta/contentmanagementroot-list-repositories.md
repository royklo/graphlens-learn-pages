---
ms.date: 2026-10-29T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# List repositories - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.contentManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List the [contentManagementRepository](resources/security-contentmanagement-contentmanagementrepository) connections in the tenant. An empty tenant returns an empty collection.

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
GET /security/contentManagement/repositories
```

## Optional query parameters

This method supports `$select`, `$top`, `$skip`, `$count`, `$filter` (`eq`, `ne`) on **id**, **displayName**, and **repoType**, and `$orderby` on **displayName**. It doesn't support `$search`, `$expand`, or delta queries.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer token. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.contentManagement.contentManagementRepository](resources/security-contentmanagement-contentmanagementrepository) objects in the response body.

## Examples

### Request

```http
GET https://graph.microsoft.com/beta/security/contentManagement/repositories
```

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.contentManagement.contentManagementRepository",
      "id": "5f8d1c2e-3b4a-4c9d-9e10-2a3b4c5d6e7f",
      "displayName": "Contoso detections",
      "description": "Detection-as-code content for Contoso",
      "repoType": "gitHub",
      "contentTypes": [
        "customDetection"
      ],
      "sourceLocation": {
        "url": "https://github.com/contoso/detections",
        "branch": "main",
        "deploymentLogsUrl": null
      },
      "deploymentIdentity": {
        "@odata.type": "#microsoft.graph.security.contentManagement.servicePrincipalDeploymentIdentity",
        "applicationId": "00000000-1111-2222-3333-444444444444"
      },
      "deploymentScope": {
        "scopeType": "managementGroup",
        "id": "/providers/Microsoft.Management/managementGroups/contoso-secops"
      },
      "servicePrincipal": null,
      "workloadIdentityFederation": null,
      "lastDeploymentInfo": null,
      "pullRequest": null,
      "systemData": null
    }
  ]
}
```