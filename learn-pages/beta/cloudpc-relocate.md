---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# cloudPC: relocate - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Move a [cloudPC](resources/cloudpc) to a different region or network without modifying its associated provisioning policy.

This API backs the **Move** user experience (UX) in Windows 365.

The **domainJoinConfigurations** parameter uses the existing [cloudPcDomainJoinConfiguration](resources/cloudpcdomainjoinconfiguration) resource type.

For this action, the **geographicLocationType**, **regionGroup**, and **regionName** properties are accepted as input for Microsoft-hosted networks.

Important

The **relocate** action moves a Cloud PC without reprovisioning it. The following limitations apply:

- Relocation can make the Cloud PC temporarily unavailable while the move is in progress.
- Restore points from the previous region or Azure network connection (ANC) are deleted after the relocation and are no longer accessible.
- You can't change the **domainJoinType** of the Cloud PC.
- The action doesn't update the provisioning policy. Consequently, a later policy-based action, such as reprovisioning, can return the Cloud PC to the region and network defined by the provisioning policy.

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
POST /deviceManagement/virtualEndpoint/cloudPCs/{cloudPCId}/relocate
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table lists the parameters that are required when you call this action.

| Parameter | Type | Description |
| --- | --- | --- |
| domainJoinConfigurations | [cloudPcDomainJoinConfiguration](resources/cloudpcdomainjoinconfiguration) collection | Required. The target domain join configurations for the Cloud PC. |

## Response

If successful, this action returns a `204 No Content` response code. The relocation continues asynchronously after the response is returned. Use [getActionStatusReports](cloudpcreports-getactionstatusreports) to monitor the relocation status.

## Examples

### Example 1: Relocate a Cloud PC by using an Azure network connection

The following example shows how to relocate a Cloud PC by using an Azure network connection.

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/cloudPCs/b0a9cde2-e170-4dd9-97c3-ad1d3328a711/relocate
Content-Type: application/json

{
  "domainJoinConfigurations": [
    {
      "domainJoinType": "hybridAzureADJoin",
      "onPremisesConnectionId": "16ee6c71-fc10-438b-88ac-daa1ccafffff"
    }
  ]
}
```

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Relocate a Cloud PC by using a Microsoft-hosted network

The following example shows how to relocate a Cloud PC by using a Microsoft-hosted network.

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/cloudPCs/b0a9cde2-e170-4dd9-97c3-ad1d3328a711/relocate
Content-Type: application/json

{
  "domainJoinConfigurations": [
    {
      "domainJoinType": "azureADJoin",
      "regionName": "automatic",
      "regionGroup": "automatic",
      "geographicLocationType": "asia"
    }
  ]
}
```

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```