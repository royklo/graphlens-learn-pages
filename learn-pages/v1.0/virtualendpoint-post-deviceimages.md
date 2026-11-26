---
ms.date: 2024-09-27T00:00:00.0000000Z
updated_at: 2026-05-12T23:36:00.0000000Z
git_commit_id: 08ac8dfcf73a73b9a374f0d90a1c5c28f95450cb
---

# Create cloudPcDeviceImage - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Create a new [cloudPcDeviceImage](resources/cloudpcdeviceimage) object. Upload a custom OS image that you can later provision on Cloud PCs.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.ReadWrite.All | Not available. |

> 
> **Note:** When using application-only authentication, you need to grant the `Subscriptions.Read` permission to Windows 365 in advance. For more information, see [Customer permissions](/en-us/windows-365/enterprise/customer-permissions).

## HTTP request

```http
POST /deviceManagement/virtualEndpoint/deviceImages
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [cloudPcDeviceImage](resources/cloudpcdeviceimage) object.

The following table lists the properties that are required when you create a [cloudPcDeviceImage](resources/cloudpcdeviceimage).

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | The display name of this image. |
| sourceImageResourceId | String | The ID of the source image resource on Azure. The required ID format is: "/subscriptions/{subscription-id}/resourceGroups/{resourceGroupName}/providers/Microsoft.Compute/images/{imageName}". |
| version | String | The image version. For example, `0.0.1` and `1.5.13`. |

## Response

If successful, this method returns a `201 Created` response code and a [cloudPcDeviceImage](resources/cloudpcdeviceimage) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/deviceManagement/virtualEndpoint/deviceImages
Content-Type: application/json

{
  "displayName": "ImageForDev",
  "version": "0.0.1",
  "sourceImageResourceId": "/subscriptions/0ac520ee-14c0-480f-b6c9-0a90c58ffff/resourceGroups/Example/providers/Microsoft.Compute/images/exampleImage"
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
  "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#deviceManagement/virtualEndpoint/deviceImages/$entity",
  "id": "eda7ed64-7705-4079-9d08-c2bd883fffff",
  "displayName": "ImageForDev",
  "osBuildNumber": null,
  "operatingSystem": null,
  "version": "0.0.1",
  "sourceImageResourceId": "/subscriptions/0ac520ee-14c0-480f-b6c9-0a90c58ffff/resourceGroups/Example/providers/Microsoft.Compute/images/exampleImageForDev",
  "lastModifiedDateTime": "2023-11-03T07:03:44.97Z",
  "status": "pending",
  "errorCode": null,
  "osStatus": null,
  "expirationDate": null,
  "osVersionNumber": null,
  "sizeInGB": 64
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/virtualendpoint-post-deviceimages?view=graph-rest-beta&accept=text/markdown)
