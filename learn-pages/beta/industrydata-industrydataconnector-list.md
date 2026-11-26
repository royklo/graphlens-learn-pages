---
ms.date: 2024-06-11T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List industryDataConnectors - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.industryData

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the [industryDataConnector](resources/industrydata-industrydataconnector) resources from the **dataConnector** navigation property.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IndustryData-DataConnector.Read.All | IndustryData-DataConnector.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IndustryData-DataConnector.Read.All | IndustryData-DataConnector.ReadWrite.All |

## HTTP request

```http
GET /external/industryData/dataConnectors
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.industryData.industryDataConnector](resources/industrydata-industrydataconnector) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/external/industryData/dataConnectors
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#external/industryData/dataConnectors",
    "@odata.nextLink": "https://graph.microsoft.com/beta/external/industryData/dataConnectors?$skiptoken=id-%27ff8c6a87-31d2-43ad-e990-08dacc85e8cd%27",
    "value": [
        {
            "@odata.type": "#microsoft.graph.industryData.azureDataLakeConnector",
            "id": "51dca0a0-85f6-4478-f526-08daddab2271",
            "displayName": "Rostering connector"
        },
        {
            "@odata.type": "#microsoft.graph.industryData.azureDataLakeConnector",
            "id": "f02aa680-4cdc-4d57-f4e1-08daddab2271",
            "displayName": "CSV connector"
        },
        {
          "@odata.type": "#microsoft.graph.industryData.oneRosterApiDataConnector",
          "id": "f72b2c92-4b8b-461d-3725-08dc3fc158ff",
          "displayName": "Generic OAuth2 Connector",
          "apiFormat": "oneRoster",
          "baseUrl": "https://fakeProvider.net/ims/oneroster/v1p1",
          "apiVersion": "1.1",
          "isDemographicsEnabled": false,
          "isFlagsEnabled": false,
          "isContactsEnabled": false,
          "credential": {
            "@odata.type": "#microsoft.graph.industryData.oAuth2ClientCredential",
            "displayName": "One Roster API Credentials",
            "isValid": true,
            "lastValidDateTime": null,
            "clientId": "530be723-6af3-4952-8658-668fb2598ad7",
            "tokenUrl": "https://login.microsoftonline.com/c27f982b-f7ee-4b8b-bb0e-3c55bd1dc02c/oauth2/token",
            "scope": null
          }
        }
    ]
}
```