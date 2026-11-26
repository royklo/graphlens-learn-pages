---
ms.date: 2024-04-17T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List inactiveUserFinding objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

Get a list of the [inactiveUserFinding](resources/inactiveuserfinding) objects and their properties.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PermissionsAnalytics.Read.OwnedBy | Not available. |

## HTTP request

List AWS inactive users:

```http
GET /identityGovernance/permissionsAnalytics/azure/findings/microsoft.graph.inactiveUserFinding
```

List Azure inactive groups:

```http
GET /identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.inactiveUserFinding
```

List GCP inactive groups:

```http
GET /identityGovernance/permissionsAnalytics/gcp/findings/microsoft.graph.inactiveUserFinding
```

## Optional query parameters

This method supports the `$filter` and `$orderby` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [inactiveUserFinding](resources/inactiveuserfinding) objects in the response body.

## Examples

### Request

The following example shows a request to retrieve AWS inactive users.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.inactiveUserFinding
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.inactiveUserFinding",
    "value": [
        {
            "id": "MSxJbmFjdGl2ZVVzZXJGaW5kaW5nLDEyMw",
            "createdDateTime": "2023-10-11T19:37:40.7989473Z",
            "actionSummary": {
                "assigned": 1,
                "exercised": 2,
                "available": 3
            },
            "identityDetails": {
              "createdDateTime": "String (timestamp)",
              "lastActiveDateTime": "String (timestamp)"
            },
            "identityDetails": {
                "createdDateTime": "2023-10-11T19:37:40.7989483Z",
                "lastActiveDateTime": "2023-10-11T19:37:40.7989485Z"
            },
            "permissionsCreepIndex": {
                "score": 10
            },
            "identity": {
                "@odata.type": "#microsoft.graph.awsUser",
                "id": "TW9kZWxJRA",
                "externalId": "ModelID",
                "displayName": "LoadTesting",
                "source": {
                    "@odata.type": "#microsoft.graph.awsSource",
                    "identityProviderType": "aws",
                    "accountId": "AuthorizationSystemId"
                },
                "authorizationSystem": {
                    "@odata.type": "#microsoft.graph.awsAuthorizationSystem",
                    "authorizationSystemId": "AuthorizationSystemId",
                    "authorizationSystemName": "AuthSystemName",
                    "authorizationSystemType": "aws",
                    "id": "MSxhd3MsQXV0aG9yaXphdGlvblN5c3RlbUlk"
                }
            }
        }
    ]
}
```