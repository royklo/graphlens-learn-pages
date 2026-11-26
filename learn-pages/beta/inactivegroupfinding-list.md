---
ms.date: 2024-04-17T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# List inactiveGroupFinding objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

Get a list of the [inactiveGroupFinding](resources/inactivegroupfinding) objects and their properties in AWS, Azure, and GCP environments.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PermissionsAnalytics.Read.OwnedBy | Not available. |

## HTTP request

List AWS inactive groups:

```http
GET /identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.inactiveGroupFinding
```

List Azure inactive groups:

```http
GET /identityGovernance/permissionsAnalytics/azure/findings/microsoft.graph.inactiveGroupFinding
```

List GCP inactive groups:

```http
GET /identityGovernance/permissionsAnalytics/gcp/findings/microsoft.graph.inactiveGroupFinding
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

If successful, this method returns a `200 OK` response code and a collection of [inactiveGroupFinding](resources/inactivegroupfinding) objects in the response body.

## Examples

### Request

The following example shows a request to list GCP inactive groups.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/permissionsAnalytics/gcp/findings/microsoft.graph.inactiveGroupFinding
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identityGovernance/permissionsAnalytics/gcp/findings/microsoft.graph.inactiveGroupFinding",
    "value": [
        {
            "id": "MSxJbmFjdGl2ZUdyb3VwRmluZGluZyw2MDI0NA",
            "createdDateTime": "2023-10-17T15:46:31.448597Z",
            "permissionsCreepIndex": {
                "score": 1
            },
            "actionSummary": {
                "assigned": 3011,
                "exercised": 0,
                "available": 7075
            },
            "group": {
                "@odata.type": "#microsoft.graph.gcpGroup",
                "id": "dGVzdGdyb3VwQGNsb3Vka25veC5pbw",
                "externalId": "testgroup@cloudknox.io",
                "displayName": "testgroup",
                "source": {
                    "@odata.type": "#microsoft.graph.gsuiteSource",
                    "identityProviderType": "gsuite",
                    "domain": "carbide-bonsai-205017"
                },
                "authorizationSystem": {
                    "@odata.type": "#microsoft.graph.gcpAuthorizationSystem",
                    "authorizationSystemId": "carbide-bonsai-205017",
                    "authorizationSystemName": "ck-staging",
                    "authorizationSystemType": "gcp",
                    "id": "MSxnY3AsY2FyYmlkZS1ib25zYWktMjA1MDE3"
                }
            }
        },
        {
            "id": "MSxJbmFjdGl2ZUdyb3VwRmluZGluZyw2MDI0NQ",
            "createdDateTime": "2023-10-17T15:46:31.448597Z",
            "permissionsCreepIndex": {
                "score": 1
            },
            "actionSummary": {
                "assigned": 3061,
                "exercised": 0,
                "available": 7075
            },
            "group": {
                "@odata.type": "#microsoft.graph.gcpGroup",
                "id": "ZW5naW5lZXJpbmdAY2xvdWRrbm94Lmlv",
                "externalId": "engineering@cloudknox.io",
                "displayName": "engineering",
                "source": {
                    "@odata.type": "#microsoft.graph.gsuiteSource",
                    "identityProviderType": "gsuite",
                    "domain": "carbide-bonsai-205017"
                },
                "authorizationSystem": {
                    "@odata.type": "#microsoft.graph.gcpAuthorizationSystem",
                    "authorizationSystemId": "carbide-bonsai-205017",
                    "authorizationSystemName": "ck-staging",
                    "authorizationSystemType": "gcp",
                    "id": "MSxnY3AsY2FyYmlkZS1ib25zYWktMjA1MDE3"
                }
            }
        }
    ]
}
```