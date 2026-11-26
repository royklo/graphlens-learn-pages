---
ms.date: 2026-03-23T00:00:00.0000000Z
updated_at: 2026-05-27T01:15:00.0000000Z
git_commit_id: 757a047b6002f603cd3846af4e4c9fd46e8fc325
---

# Create cloudPcPool - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [cloudPcPool](resources/cloudpcpool) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.ReadWrite.All | Not available. |

## HTTP request

```http
POST /deviceManagement/virtualEndpoint/cloudPcPools
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of a [cloudPcPool](resources/cloudpcpool) object.

The **@odata.type** property is required in the request body to specify the derived type. The supported value is `#microsoft.graph.cloudPcAgentPool`.

The following table lists the properties that are required when you create a [cloudPcPool](resources/cloudpcpool).

| Property | Type | Description |
| --- | --- | --- |
| billingConfiguration | [cloudPcAgentPoolBillingConfiguration](resources/cloudpcagentpoolbillingconfiguration) | Required. The billing configuration for the agent pool, including billing type and billing plan identifier. Applies to the [cloudPcAgentPool](resources/cloudpcagentpool) derived type. |
| capabilities | [cloudPcPoolCapabilityConfiguration](resources/cloudpcpoolcapabilityconfiguration) | Required. The capabilities configuration for the pool, including single sign-on settings. |
| cloudPcConfiguration | [cloudPcConfiguration](resources/cloudpcconfiguration) | Required. The Cloud PC specification, including image and operating system locale settings for provisioning. |
| description | String | Optional. The description of the pool. The maximum length is 512 characters. |
| displayName | String | Required. The display name of the pool. The name is unique across Cloud PC pools in an organization. The maximum length is 60 characters. |
| networkConfiguration | [cloudPcNetworkConfiguration](resources/cloudpcnetworkconfiguration) | Required. The network configuration for the pool. Supported derived types: [cloudPcMicrosoftHostedNetworkConfiguration](resources/cloudpcmicrosofthostednetworkconfiguration). |
| scalingPolicy | [cloudPcAgentPoolScalingPolicy](resources/cloudpcagentpoolscalingpolicy) | Required. The scaling policy defining minimum and maximum Cloud PC counts for the pool. Applies to the [cloudPcAgentPool](resources/cloudpcagentpool) derived type. |

## Response

If successful, this method returns a `201 Created` response code and a [cloudPcPool](resources/cloudpcpool) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/cloudPcPools
Content-Type: application/json

{
  "@odata.type":"#microsoft.graph.cloudPcAgentPool",
  "displayName": "Contoso Development Pool",
  "cloudPcConfiguration": {
    "imageId": "microsoftwindowsdesktop_windows-ent-cpc_win11-23h2-ent-cpc-m365",
    "imageType": "gallery",
    "osLocale": "en-US"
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
    "@odata.type": "#microsoft.graph.cloudPcAgentPoolCapabilityConfiguration",
    "enableSingleSignOn": true
  }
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
  "id": "00000000-0000-0000-0000-000000000000",
  "displayName": "Contoso Development Pool",
  "cloudPcConfiguration": {
    "imageId": "microsoftwindowsdesktop_windows-ent-cpc_win11-23h2-ent-cpc-m365",
    "imageType": "gallery",
    "osLocale": "en-US"
  },
  "networkConfiguration": {
    "@odata.type": "#microsoft.graph.cloudPcMicrosoftHostedNetworkConfiguration",
    "geographicLocationType": "usWest",
    "regionGroups": [
      {
        "regionGroup": "usWest",
        "regions": [
          "westus2",
          "westus3"
        ]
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
    "@odata.type": "#microsoft.graph.cloudPcAgentPoolCapabilityConfiguration",
    "enableSingleSignOn": true
  }
}
```