---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List permissionsCreepIndexDistributions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

Get a list of the [permissionsCreepIndexDistribution](resources/permissionscreepindexdistribution) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

List the Permissions Creep Index distribution for identities and resources in AWS:

```http
GET /identityGovernance/permissionsAnalytics/aws/permissionsCreepIndexDistributions
```

List the Permissions Creep Index distribution for identities and resources in Azure:

```http
GET /identityGovernance/permissionsAnalytics/azure/permissionsCreepIndexDistributions
```

List the Permissions Creep Index distribution for identities and resources in GCP:

```http
GET /identityGovernance/permissionsAnalytics/gcp/permissionsCreepIndexDistributions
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

If successful, this method returns a `200 OK` response code and a collection of [permissionsCreepIndexDistribution](resources/permissionscreepindexdistribution) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/permissionsAnalytics/aws/permissionsCreepIndexDistributions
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identityGovernance/permissionsAnalytics/aws/permissionsCreepIndexDistributions",
    "value": [
        {
            "id": "MSxQZXJtaXNzaW9uc0NyZWVwSW5kZXhEaXN0cmlidXRpb24sMjM4MTcxLTIzODE3Mi0yMzgxNzM",
            "createdDateTime": "2023-11-08T22:31:11.518839Z",
            "lowRiskProfile": {
                "humanCount": 30,
                "nonHumanCount": 187
            },
            "mediumRiskProfile": {
                "humanCount": 0,
                "nonHumanCount": 0
            },
            "highRiskProfile": {
                "humanCount": 35,
                "nonHumanCount": 14
            },
            "authorizationSystem": {
                "authorizationSystemId": "377596131774",
                "authorizationSystemName": "cloudknox-staging",
                "authorizationSystemType": "Aws",
                "id": "MSxBd3MsMzc3NTk2MTMxNzc0"
            }
        },
        {
            "id": "MSxQZXJtaXNzaW9uc0NyZWVwSW5kZXhEaXN0cmlidXRpb24sMTA4MzEzLTEwODMxNC0xMDgzMTU",
            "createdDateTime": "2023-01-12T19:59:04.087998Z",
            "lowRiskProfile": {
                "humanCount": 4,
                "nonHumanCount": 51
            },
            "mediumRiskProfile": {
                "humanCount": 0,
                "nonHumanCount": 0
            },
            "highRiskProfile": {
                "humanCount": 0,
                "nonHumanCount": 1
            },
            "authorizationSystem": {
                "authorizationSystemId": "912000090514",
                "authorizationSystemName": "ck-test-stack",
                "authorizationSystemType": "Aws",
                "id": "MSxBd3MsOTEyMDAwMDkwNTE0"
            }
        },
        {
            "id": "MSxQZXJtaXNzaW9uc0NyZWVwSW5kZXhEaXN0cmlidXRpb24sMjM4MDgxLTIzODA4Mi0yMzgwODM",
            "createdDateTime": "2023-11-08T20:01:53.554943Z",
            "lowRiskProfile": {
                "humanCount": 9,
                "nonHumanCount": 164
            },
            "mediumRiskProfile": {
                "humanCount": 0,
                "nonHumanCount": 0
            },
            "highRiskProfile": {
                "humanCount": 19,
                "nonHumanCount": 11
            },
            "authorizationSystem": {
                "authorizationSystemId": "956987887735",
                "authorizationSystemName": "956987887735",
                "authorizationSystemType": "Aws",
                "id": "MSxBd3MsOTU2OTg3ODg3NzM1"
            }
        }
    ]
}
```