---
ms.date: 2024-06-18T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update oneRosterApiDataConnector - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.industryData

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [oneRosterApiDataConnector](resources/industrydata-onerosterapidataconnector) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IndustryData-DataConnector.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IndustryData-DataConnector.ReadWrite.All | Not available. |

## HTTP request

```http
PATCH /external/industryData/dataConnectors/{industryDataConnectorId}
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
| displayName | String | The name of the data connector. Inherited from [industryDataConnector](resources/industrydata-industrydataconnector). Required. |
| apiFormat | microsoft.graph.industryData.apiFormat | The API format of the external system being connected to. Inherited from [apiDataConnector](resources/industrydata-apidataconnector). The possible values are: `oneRoster`, `unknownFutureValue`. Required. |
| baseUrl | String | The base URI including the scheme, host, and path for the API (with or without a trailing '/'). Example: `https://example.com/ims/oneRoster/v1p1`. Inherited from [apiDataConnector](resources/industrydata-apidataconnector). Required. |
| credential | [microsoft.graph.industryData.credential](resources/industrydata-credential) | The base type for all supported credentials. Inherited from [apiDataConnector](resources/industrydata-apidataconnector). Required. |
| apiVersion | String | The API version of the OneRoster source. Required. |
| isDemographicsEnabled | Boolean | Indicates whether the user specified to import optional demographics data. Required. |
| isFlagsEnabled | Boolean | Indicates whether the user specified to import optional flags data. Required. |
| isContactsEnabled | Boolean | Indicates whether the user specified to import optional contacts data. Required. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/external/industryData/dataConnectors/51dca0a0-85f6-4478-f526-08daddab2271
Content-type: application/json

{
  "@odata.type": "microsoft.graph.industryData.oneRosterApiDataConnector",
  "displayName": "One Roster Connector"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```