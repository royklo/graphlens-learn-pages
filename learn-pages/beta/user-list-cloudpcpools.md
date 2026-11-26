---
ms.date: 2026-03-23T00:00:00.0000000Z
updated_at: 2026-05-27T01:15:00.0000000Z
git_commit_id: 757a047b6002f603cd3846af4e4c9fd46e8fc325
---

# List cloudPcPools for user - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List the [cloudPcPool](resources/cloudpcpool) objects that the signed-in user can access.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite | CloudPC.Read.All, CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /me/cloudPcPools
```

## Optional query parameters

This method doesn't support the [OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcPool](resources/cloudpcpool) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/me/cloudPcPools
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#me/cloudPcPools",
  "value": [
    {
      "@odata.type": "#microsoft.graph.cloudPcAgentPool",
      "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "displayName": "Contoso Development Pool",
      "description": "A Cloud PC Pool for development agents",
      "cloudPcConfiguration": {
        "imageId": "microsoftwindowsdesktop_windows-ent-cpc_win11-23h2-ent-cpc-m365",
        "imageType": "gallery",
        "osLocale": "en-US",
        "imageDisplayName": "Windows 11 Enterprise + Microsoft 365 Apps 23H2"
      },
      "networkConfiguration": {
        "@odata.type": "#microsoft.graph.cloudPcMicrosoftHostedNetworkConfiguration",
        "geographicLocationType": "usWest",
        "regionGroups": [
          {
            "regionGroup": "usWest",
            "regions": ["westus2", "westus3"]
          }
        ]
      },
      "billingConfiguration": {
        "billingType": "payAsYouGo",
        "billingPlanId": "00000000-0000-0000-0000-000000000001"
      },
      "scalingPolicy": {
        "minimumCount": 2,
        "maximumCount": 10
      },
      "capabilities": {
        "enableSingleSignOn": true
      },
      "sessionUsage": {
        "activeSessionsCount": 3,
        "availableSessionsCount": 5
      },
      "poolUrl": "https://westus2.sessionmanagement.regional.cloudinferenceplatform.azure.com/sessions",
      "createdDateTime": "2026-01-15T10:00:00Z",
      "lastModifiedDateTime": "2026-01-20T14:30:00Z"
    }
  ]
}
```