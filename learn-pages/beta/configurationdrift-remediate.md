---
ms.date: 2026-11-02T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# configurationDrift: remediate - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Restore all drifted properties of a [configurationDrift](resources/configurationdrift) to their desired values in the baseline.

This action operates synchronously on one resource instance represented by the drift. It returns success if all drifted properties are updated to the values specified in the baseline; otherwise, it returns failure. On success, the drift's **status** changes to `fixed`. On failure, it remains `active`.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ConfigurationMonitoring.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ConfigurationMonitoring.ReadWrite.All | Not available. |

Remediation supports delegated permissions only. In addition to the calling app's delegated `ConfigurationMonitoring.ReadWrite.All` permission, the TCM service principal needs delegated permissions for the target workload, and the signed-in user needs the appropriate resource-management role. See [Set up permissions for remediation and applyOnce](/en-us/graph/utcm-authentication-setup#set-up-permissions-for-remediation-and-applyonce-preview).

## HTTP request

```http
POST /admin/configurationManagement/configurationDrifts/{configurationDrift-id}/remediate
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [configurationDriftRemediationResult](resources/configurationdriftremediationresult) object in the response body.

A `200 OK` response means that a remediation result was returned. Check **status** to determine whether remediation succeeded or failed. The current preview doesn't return partial results. An already-fixed drift returns `409 Conflict`.

## Examples

### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/admin/configurationManagement/configurationDrifts/33333333-4444-5555-6666-777777777777/remediate
```

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.configurationDriftRemediationResult",
  "configurationDriftId": "33333333-4444-5555-6666-777777777777",
  "tenantId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
  "status": "succeeded",
  "resourceType": "microsoft.entra.securitydefaults",
  "baselineResourceDisplayName": "Security defaults",
  "resourceInstanceIdentifier": {
    "IsSingleInstance": "Yes"
  },
  "remediatedProperties": [
    {
      "propertyName": "IsEnabled",
      "previousValue": false,
      "currentValue": true,
      "desiredValue": true
    }
  ],
  "remediationFailedProperties": []
}
```