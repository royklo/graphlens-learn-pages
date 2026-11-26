---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2025-12-22T21:47:00.0000000Z
git_commit_id: 6fa75d5c15ed916457f1326a1b61647215e58988
---

# contentModel: addToDrive - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Apply a [contentModel](resources/contentmodel) to SharePoint document libraries. For an existing model that's already trained, this action automatically processes new documents that are added to the SharePoint libraries.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Site.Manage.All | Site.Manage.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Site.Manage.All | Site.Manage.All |

## HTTP request

```http
POST /sites/{sitesId}/contentModels/{contentModelId}/addToDrive
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table lists the parameters that are required when you call this action.

| Parameter | Type | Description |
| --- | --- | --- |
| driveId | String | The model applied to drive ID. |

## Response

If successful, this action returns a `200 OK` response code and a [contentModelUsage](resources/contentmodelusage) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/sites/ede4bb84-6c94-4c39-8acf-3d9dbb667fba/contentModels/17139234-22d4-205c-e7bd-1c5bc1ab19e0/addToDrive
Content-Type: application/json

{
  "driveId": "b!HEq8Q8ZfAkuMECqSaQFnJVwNMbAGLHhHnXMz1C32pozpolsoEg-MT47fBTiYcbnd"
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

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
```