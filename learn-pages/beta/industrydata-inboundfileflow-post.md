---
ms.date: 2024-06-05T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Create inboundFileFlow - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.industryData

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [inboundFileFlow](resources/industrydata-inboundfileflow) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IndustryData-InboundFlow.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IndustryData-InboundFlow.ReadWrite.All | Not available. |

## HTTP request

```http
POST /external/industryData/inboundFlows
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [inboundFileFlow](resources/industrydata-inboundfileflow) object.

The following table lists the required and optional properties for creating an **inboundFileFlow** object.

| Property | Type | Description |
| --- | --- | --- |
| dataDomain | microsoft.graph.industryData.inboundDomain | The category of data that is being imported in this flow. The possible values are: `educationRostering`, `unknownFutureValue`. Required. |
| displayName | String | The name of the process. Inherited from [industryDataActivity](resources/industrydata-industrydataactivity). Required. |
| effectiveDateTime | DateTimeOffset | The start of the time window when the flow is allowed to run. The Timestamp type represents date and time information using ISO 8601 format and is always in UTC time. For example, midnight UTC on Jan 1, 2014 is `2014-01-01T00:00:00Z`. Required. |
| expirationDateTime | DateTimeOffset | The end of the time window when the flow is allowed to run. The Timestamp type represents date and time information using ISO 8601 format and is always in UTC time. For example, midnight UTC on Jan 1, 2014 is `2014-01-01T00:00:00Z`. Optional. |
| dataConnector | [microsoft.graph.industryData.industryDataConnector](resources/industrydata-industrydataconnector) | The data connector to the source system from where this flow gets its data. Inherited from [inboundFlow](resources/industrydata-inboundflow). |
| year | [microsoft.graph.industryData.yearTimePeriodDefinition](resources/industrydata-yeartimeperioddefinition) | The year associated to the data that this flow brings in. Inherited from [inboundFlow](resources/industrydata-inboundflow). |

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.industryData.inboundFileFlow](resources/industrydata-inboundfileflow) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/external/industryData/inboundFlows
Content-Type: application/json
Content-length: 246

{
  "@odata.type": "#microsoft.graph.industryData.inboundFileFlow",
  "dataConnector@odata.bind": "https://graph.microsoft.com/beta/external/industryData/dataConnectors/51dca0a0-85f6-4478-f526-08daddab2271",
  "dataDomain": "educationRostering",
  "displayName": "Inbound rostering flow",
  "effectiveDateTime": "2023-03-12T16:40:46.924769+05:30",
  "expirationDateTime": "2023-03-13T16:40:46.924769+05:30",
  "year@odata.bind": "https://graph.microsoft.com/beta/external/industryData/years/ebf18762-ab92-487e-21d1-08daddab28bb"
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
  "@odata.type": "#microsoft.graph.industryData.inboundFileFlow",
  "dataDomain": "educationRostering",
  "displayName": "Inbound rostering fow",
  "effectiveDateTime": "2023-03-12T11:10:46.924769Z",
  "expirationDateTime": "2023-03-13T11:10:46.924769Z",
  "id": "7bd62d17-8c37-4494-f68d-08daddab2911",
  "readinessStatus": "ready"
}
```