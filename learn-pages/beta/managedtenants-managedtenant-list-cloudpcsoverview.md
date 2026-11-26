---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List cloudPcOverviews - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.managedTenants

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [cloudPcOverview](resources/managedtenants-cloudpcoverview) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /tenantRelationships/managedTenants/cloudPcsOverview
```

## Optional query parameters

This method supports the [OData query parameters](/en-us/graph/query-parameters) to help customize the response, including `$apply`, `$count`, `$filter`, `$orderby`, `$select`, `$skip`, and `$top`.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcOverview](resources/managedtenants-cloudpcoverview) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/tenantRelationships/managedTenants/cloudPcsOverview
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "value": [
        {
            "id":"8fd04a0b-ed49-46c0-a62d-e7980d829022",
            "organizationDisplayName":"Fabrikam",
            "cloudPcStatus_total": 100,
            "numberOfCloudPcStatusNotProvisioned": 10,
            "numberOfCloudPcStatusProvisioning": 20,
            "numberOfCloudPcStatusProvisioned": 30,
            "numberOfCloudPcStatusUpgrading": 1,
            "numberOfCloudPcStatusInGracePeriod": 2,
            "numberOfCloudPcStatusDeprovisioning": 2,
            "numberOfCloudPcStatusFailed": 30,
            "numberOfCloudPcStatusUnknown": 5,
            "totalCloudPcConnectionStatus": 40,
            "numberOfCloudPcConnectionStatusPending": 10,
            "numberOfCloudPcConnectionStatusRunning": 3,
            "numberOfCloudPcConnectionStatusPassed": 12,
            "numberOfCloudPcConnectionStatusFailed": 15,
            "numberOfCloudPcConnectionStatusUnkownFutureValue": 0,
            "totalEnterpriseLicenses":  43,
            "totalEnterpriseLicenses":  57,
            "lastRefreshedDateTime":"2021-02-01T09:28:32.8260338Z"
        },
        {
            "id":"8fd04a0b-ed49-46c0-a62d-e7980d829051",
            "organizationDisplayName":"Alpine Skis",
            "cloudPcStatus_total": 100,
            "numberOfCloudPcStatusNotProvisioned": 10,
            "numberOfCloudPcStatusProvisioning": 20,
            "numberOfCloudPcStatusProvisioned": 30,
            "numberOfCloudPcStatusUpgrading": 1,
            "numberOfCloudPcStatusInGracePeriod": 2,
            "numberOfCloudPcStatusDeprovisioning": 2,
            "numberOfCloudPcStatusFailed": 30,
            "numberOfCloudPcStatusUnknown": 5,
            "totalCloudPcConnectionStatus": 40,
            "numberOfCloudPcConnectionStatusPending": 10,
            "numberOfCloudPcConnectionStatusRunning": 3,
            "numberOfCloudPcConnectionStatusPassed": 12,
            "numberOfCloudPcConnectionStatusFailed": 15,
            "numberOfCloudPcConnectionStatusUnkownFutureValue": 0,
            "totalEnterpriseLicenses": 43,
            "totalEnterpriseLicenses": 57,
            "lastRefreshedDateTime":"2021-03-01T09:28:32.8260338Z"
        }
    ]
}
```