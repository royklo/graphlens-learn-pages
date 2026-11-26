---
ms.date: 2026-08-04T00:00:00.0000000Z
updated_at: 2026-09-05T00:43:00.0000000Z
git_commit_id: c423144b2d98a55ccdfc2c0a2a0e02dd104b27ac
---

# List alertRecords - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.deviceManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [alertRecord](resources/devicemanagement-alertrecord) objects and their properties.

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
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /deviceManagement/monitoring/alertRecords
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.deviceManagement.alertRecord](resources/devicemanagement-alertrecord) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/deviceManagement/monitoring/alertRecords
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#deviceManagement/monitoring/alertRecords",
    "value": [
        {
            "id": "6c46a7ba-e78a-45e5-a81c-179ab8fd3e8e",
            "displayName": "Upload failure for Device Images",
            "status": "active",
            "severity": "warning",
            "alertRuleId": "30070507-6514-443b-8fa5-06979cedacdf",
            "alertRuleTemplate": "cloudPcImageUploadScenario",
            "detectedDateTime": "2022-03-30T11:55:00.1147865Z",
            "resolvedDateTime": null,
            "lastUpdatedDateTime": "2022-03-31T01:10:20.9648579Z",
            "alertImpact": {
                "value": 2,
                "aggregationType": "count"
            }
        },
        {
            "id": "44336915-dfcb-479b-a4d6-54bd66fa1ad6",
            "displayName": "Azure network connection failure impacting Cloud PCs",
            "status": "resolved",
            "severity": "warning",
            "alertRuleId": "215c55cc-b1c9-4d36-a870-be5778101714",
            "alertRuleTemplate": "cloudPcOnPremiseNetworkConnectionCheckScenario",
            "detectedDateTime": "2022-03-29T08:00:30.1313929Z",
            "resolvedDateTime": "2022-03-30T08:24:35.7020041Z",
            "lastUpdatedDateTime": "2022-03-30T08:24:35.7020041Z",
            "alertImpact": {
                "value": 100,
                "aggregationType": "count"
            }
        }
    ]
}
```