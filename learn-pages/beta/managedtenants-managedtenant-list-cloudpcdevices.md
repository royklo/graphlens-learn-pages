---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List cloudPcDevices - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.managedTenants

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [cloudPcDevice](resources/managedtenants-cloudpcdevice) objects and their properties.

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
GET /tenantRelationships/managedTenants/cloudPcDevices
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

If successful, this method returns a `200 OK` response code and a collection of [cloudPcDevice](resources/managedtenants-cloudpcdevice) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/tenantRelationships/managedTenants/cloudPcDevices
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
            "id": "2fd04a0b-ed49-46c0-a62d-e7980d829058",
            "organizationId": "8fd04a0b-ed49-46c0-a62d-e7980d829118",
            "organizationDisplayName": "Fabrikam",
            "displayName": "Test Cloud PC Device - Deprovisioning",
            "managedDeviceId": "618f7b25-b146-4c0e-a21b-2f1c67e78648",
            "managedDeviceName": "device01",
            "userPrincipalName": "lisa@fabrikam.com",
            "servicePlanName": "Cloud PC Business 2vCPU/8GB/128GB",
            "servicePlanType": "Business",
            "deviceSpecification": "2vCPU/8GB/128GB",
            "status": "deprovisioning",
            "lastRefreshedDateTime": "2022-02-16T11:32:37.5389729Z"
        },
        {
            "id": "1fd04a0b-ed49-46c0-a62d-e7980d829058",
            "organizationId": "4fd04a0b-ed49-46c0-a62d-e7980d829118",
            "organizationDisplayName": "Fabrikam",
            "displayName": "Test Cloud PC Device - Not Provisioned",
            "managedDeviceId": "318f7b25-b146-4c0e-a21b-2f1c67e78648",
            "managedDeviceName": "device02",
            "userPrincipalName": "john@fabrikam.com",
            "servicePlanName": "Cloud PC Enterprise 2vCPU/4GB/64GB",
            "servicePlanType": "Enterprise",
            "deviceSpecification": "2vCPU/4GB/64GB",
            "status": "notProvisioned",
            "lastRefreshedDateTime": "2022-01-16T11:32:33.5382129Z"
        }
    ]
}
```