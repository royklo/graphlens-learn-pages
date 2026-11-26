---
ms.date: 2026-08-04T00:00:00.0000000Z
updated_at: 2026-09-05T00:43:00.0000000Z
git_commit_id: c423144b2d98a55ccdfc2c0a2a0e02dd104b27ac
---

# alertRecord: changeAlertRecordsPortalNotificationAsSent - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.deviceManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Set the **isPortalNotificationSent** property of all [portal notification](resources/devicemanagement-portalnotification) resources associated with the specified [alertRecord](resources/devicemanagement-alertrecord) to `true`, marking them as sent. A maximum of 100 [alertRecord](resources/devicemanagement-alertrecord) IDs can be received at one time, and a maximum of 100 **portal notification** resources can be changed in the **isPortalNotificationSent** property status.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.ReadWrite.All | Not available. |

## HTTP request

```http
POST /deviceManagement/monitoring/alertRecords/changeAlertRecordsPortalNotificationAsSent
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| alertRecordIds | String collection | A list of up to 100 [alertRecord](resources/devicemanagement-alertrecord) IDs. |

## Response

If successful, this action returns a `202 Accepted` response code.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/deviceManagement/monitoring/alertRecords/changeAlertRecordsPortalNotificationAsSent

{
  "alertRecordIds": [
    "1d2b92e3-539a-481f-b38a-c2c050b422ad",
    "4bf624c4-a801-4631-989c-7f1a3a0d1d83",
  ]

}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 202 ACCEPTED
```