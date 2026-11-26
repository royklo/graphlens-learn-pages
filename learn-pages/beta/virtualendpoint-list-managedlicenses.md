---
ms.date: 2025-09-04T00:00:00.0000000Z
updated_at: 2026-09-23T00:47:00.0000000Z
git_commit_id: 45260c8157400f3604ada7f9e392b117606b09b6
---

# List managedLicenses - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get information about [cloudPcManagedLicense](resources/cloudpcmanagedlicense) objects that the Cloud PC service manages directly.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | CloudPC.ReadWrite.All |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/managedLicenses
```

## Optional query parameters

This method supports the `$select` and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcManagedLicense](resources/cloudpcmanagedlicense) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/managedLicenses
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
      "@odata.type": "#microsoft.graph.cloudPcManagedLicense",
      "id": "7c3adc13-42ff-14c5-c29f-24fb5528f76b",
      "licenseType": "reserve",
      "status": "active",
      "displayName": "Windows 365 Reserve 2 vCPU 8 GB 128 GB",
      "licensesCount": 100,
      "assignedCount": 75,
      "allotmentLicensesCount": 25,
      "subscriptionId": "12345678-1234-1234-1234-123456789012",
      "servicePlanId": "beb10e72-c936-4008-a780-146daa26c0c7",
      "expirationDateTime": "2024-12-31T23:59:59Z",
      "latestLicenseStartDateTime": "2024-01-01T00:00:00Z",
      "nextBillingDateTime": "2024-11-01T00:00:00Z",
      "activeDateTime": "2024-01-01T08:30:00Z"
    }
  ]
}
```