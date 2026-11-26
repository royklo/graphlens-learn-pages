---
ms.date: 2026-01-21T00:00:00.0000000Z
updated_at: 2026-10-28T00:48:00.0000000Z
git_commit_id: 70e42995c9d061fcde61d34397f0a02e0d5dd234
---

# cloudPcExternalPartner: retrieveActionReports - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve action reports of external partner.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | CloudPC.ReadWrite.All |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/externalPartners/{cloudPcExternalPartnerId}/retrieveActionReports
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [cloudPcExternalPartnerActionReport](resources/cloudpcexternalpartneractionreport) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/externalPartners/b3548526-e615-3785-3118-be70b3968ec5/retrieveActionReports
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
        "actionType": "configureAgent",
        "authenticatedMethod": "normalUser",
        "authenticatedAppId": "de8bc8b5-d9f9-48b1-a8ad-b748da725064",
        "authenticatedAppName": null,
        "authenticatedUserPrincipalName": null,
        "createdDateTime": "2025-12-13T02:54:27.0440529Z",
        "cloudPcId": "",
        "cloudPcName": "",
        "agentName": null,
        "activityId": null,
        "activityMessage": null,
        "agentSetting": {
            "agentUrl": "https://rmmExample.microsoft.com/agent/rmmExampleAgent.msi",
            "agentSha256": "EC6AF1EA0367D16DDE6639A89A080A524CEBC4D4BEDFE00ED0CAC4B865A918D8",
            "installParameters": [
                "/quiet",
                "/norestart",
                "TOKENID=e69c1577-d465-4e57-af33-0ddea43feeb1"
            ],
            "autoDeploymentEnabled": true
        }
    },
    {
        "actionType": "deployAgent",
        "authenticatedMethod": "normalUser",
        "authenticatedAppId": "de8bc8b5-d9f9-48b1-a8ad-b748da725064",
        "authenticatedAppName": null,
        "authenticatedUserPrincipalName": null,
        "createdDateTime": "2025-12-13T02:54:27.0440529Z",
        "cloudPcId": "7c82a3e3-9459-44e4-94d9-b92f93bf78dd",
        "cloudPcName": "",
        "agentName": null,
        "activityId": "9adc7d86-6411-407e-b936-abfa0470dccf",
        "activityMessage": null,
        "agentSetting": null
    }
  ]
}
```