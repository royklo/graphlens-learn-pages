---
ms.date: 2024-04-18T00:00:00.0000000Z
updated_at: 2025-10-23T23:41:00.0000000Z
git_commit_id: da1b73a3ea519b875c56da0a914bad672f7bd895
---

# List awsIdentityAccessManagementKeyAgeFinding objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

Get a list of the [awsIdentityAccessManagementKeyAgeFinding](resources/awsidentityaccessmanagementkeyagefinding) objects and their properties.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PermissionsAnalytics.Read.OwnedBy | Not available. |

## HTTP request

```http
GET /identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.awsIdentityAccessManagementKeyAgeFinding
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

If successful, this method returns a `200 OK` response code and a collection of [awsIdentityAccessManagementKeyAgeFinding](resources/awsidentityaccessmanagementkeyagefinding) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.awsIdentityAccessManagementKeyAgeFinding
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
  "@odata.context": "https://graph.microsoft.com/beta/identityGovernance/$metadata#permissionsAnalytics/aws/findings/microsoft.graph.awsIdentityAccessManagementKeyAgeFinding",
  "value": [
    {
      "@odata.type": "graph.awsIdentityAccessManagementKeyAgeFinding",
      "id": "aWRlbnRpdHlBY2Vzc01hbmFnZW1lbnRLZXlBZ2VGaW5kaW5nNjcyODY",
      "actionSummary": {
        "assigned": 10783,
        "exercised": 0,
        "available": 10793
      },
      "awsAccessKeyDetails": {
        "createdDateTime": "2021-09-21T05:15:52Z",
        "lastUsedDateTime": "2023-08-10T03:12:00Z"
      },
      "accessKey": {
        "@odata.type": "graph.awsAccessKey",
        "id":"QUtJQ...UpHUkk=",
        "externalId":"AKIA...IJGRI",
        "displayName": "AKIA...IJGRI",
        "authorizationSystem": {
          "@odata.type": "graph.awsAuthorizationSystem",
          "id": "{Id}",
          "authorizationSystemId": "956987887735",
          "authorizationSystemName": "contoso-development",
          "authorizationSystemType": "aws"
        },
        "owner": {
          "@odata.type": "graph.awsUser",
          "id": "YXJuOmF3czppYW06Ojk1Njk4Nzg4NzczNTp1c2VyL2dlZXRh",
          "externalId":"arn:aws:iam::956987887735:user/contoso",
          "displayName": "geeta",
          "source": {
            "@odata.type": "graph.awsSource",
            "identityProviderType": "aws",
            "accountId": "956987887735"
          }
        }
      },
      "status": "inactive",
      "permissionsCreepIndex": {
        "score": 99
      },
      "createdDateTime": "2020-10-11T20:11:45.6711Z"
    }
  ]
}
```