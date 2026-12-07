---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-04-13T23:28:00.0000000Z
git_commit_id: 9733c1bc4f1e03a64fa05ac08f159d311c5099cd
---

# retrieveSchema action - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Retrieves the managed application configurations schema for the specified Android app.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.Read.All, DeviceManagementConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.Read.All, DeviceManagementConfiguration.ReadWrite.All |

## HTTP Request

```http
POST /deviceManagement/androidAppConfigurationSchema/retrieveSchema
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply JSON representation of the parameters.

The following table shows the parameters that can be used with this action.

| Property | Type | Description |
| --- | --- | --- |
| requestDetail | [appConfigurationSchemaRequestDetail](resources/intune-androidforwork-appconfigurationschemarequestdetail) |  |

## Response

If successful, this action returns a `200 OK` response code and a [androidAppConfigurationSchema](resources/intune-androidforwork-androidappconfigurationschema) in the response body.

## Example

### Request

Here is an example of the request.

```http
POST https://graph.microsoft.com/beta/deviceManagement/androidAppConfigurationSchema/retrieveSchema

Content-type: application/json
Content-length: 145

{
  "requestDetail": {
    "@odata.type": "microsoft.graph.androidLobAppConfigurationSchemaRequestDetail",
    "appId": "App Id value"
  }
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 813

{
  "value": {
    "@odata.type": "#microsoft.graph.androidAppConfigurationSchema",
    "id": "6348e750-e750-6348-50e7-486350e74863",
    "exampleJson": "ZXhhbXBsZUpzb24=",
    "schemaItems": [
      {
        "@odata.type": "microsoft.graph.appConfigurationSchemaItemType",
        "index": 5,
        "parentIndex": 11,
        "schemaItemKey": "Schema Item Key value",
        "displayName": "Display Name value",
        "description": "Description value"
      }
    ],
    "nestedSchemaItems": [
      {
        "@odata.type": "microsoft.graph.appConfigurationSchemaItemType",
        "index": 5,
        "parentIndex": 11,
        "schemaItemKey": "Schema Item Key value",
        "displayName": "Display Name value",
        "description": "Description value"
      }
    ]
  }
}
```