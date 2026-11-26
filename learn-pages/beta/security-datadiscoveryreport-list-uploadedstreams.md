---
ms.date: 2024-11-19T00:00:00.0000000Z
updated_at: 2026-11-24T00:41:00.0000000Z
git_commit_id: c1767d726b9b68c43ca280c570bb50c6ddd12060
---

# List uploadedStreams - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get visibility into all the manually uploaded streams from your firewalls and proxies.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudApp-Discovery.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudApp-Discovery.Read.All | Not available. |

## HTTP request

```http
GET /security/dataDiscovery/cloudAppDiscovery/uploadedStreams
```

## Optional query parameters

This method doesn't currently support [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.cloudAppDiscoveryReport](resources/security-cloudappdiscoveryreport) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/dataDiscovery/cloudAppDiscovery/uploadedStreams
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
      "@odata.type": "#microsoft.graph.security.cloudAppDiscoveryReport",
      "id": "e05b6a3f-629f-c591-6ce5-2bdc3d962faf",
      "displayName": "Checkpoint report",
      "createdDateTime": "2024-06-13T13:03:40.887Z",
      "lastDataReceivedDateTime": null,
      "lastModifiedDateTime": "2024-06-13T13:03:40.887Z",
      "receiverProtocol": "ftp",
      "supportedEntityTypes": [
        "ipAddress", 
        "userName"
      ],
      "supportedTrafficTypes": [
        "uploadedBytes",
        "downloadedBytes"
      ],
      "anonymizeMachineData": false,
      "anonymizeUserData": true,
      "logDataProvider": "checkpoint",
      "description": "Checkpoint cloud discovery report",
      "logFileCount": 5,
      "isSnapshotReport": false
    }
  ]
}
```