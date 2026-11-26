---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2025-12-22T21:47:00.0000000Z
git_commit_id: 6fa75d5c15ed916457f1326a1b61647215e58988
---

# contentModel: getAppliedDrives - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List all the [contentModelUsage](resources/contentmodel) information related to a [contentModel](resources/contentmodel) applied to a SharePoint document library.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Sites.Read.All | Sites.Manage.All, Sites.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Sites.Read.All | Sites.Manage.All, Sites.ReadWrite.All |

## HTTP request

```http
GET /sites/{sitesId}/contentModels/{contentModelId}/getAppliedDrives
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [contentModelUsage](resources/contentmodelusage) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/sites/ede4bb84-6c94-4c39-8acf-3d9dbb667fba/contentModels/ede4bb84-6c94-4c39-8acf-3d9dbb667fba/getAppliedDrives
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "createdBy": {
            "user": {
              "displayName": "Travis Li",
              "email": "travisli@microsoft.com",
              "resourceVisualization": {
                    "acronym": "TL",
                    "color": "#881798"
                }
              }
      },
      "createdDateTime": "2023-04-30T08:32:00Z",
      "lastModifiedBy": {
            "user": {
              "displayName": "Travis Li",
              "email": "travisli@microsoft.com",
              "resourceVisualization": {
                    "acronym": "TL",
                    "color": "#881798"
                }
              }
      },
      "lastModifiedDateTime": "2023-05-31T20:31:51Z",
      "modelVersion": "1.0",
      "driveId": "b!HEq8Q8ZfAkuMECqSaQFnJVwNMbAGLHhHnXMz1C32pozpolsoEg-MT47fBTiYcbnd",
      "modelId": "17139234-22d4-205c-e7bd-1c5bc1ab19e0"
    }
  ]
}
```