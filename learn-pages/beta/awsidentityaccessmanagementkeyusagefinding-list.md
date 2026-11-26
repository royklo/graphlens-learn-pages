---
ms.date: 2024-04-18T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List awsIdentityAccessManagementKeyUsageFinding objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

Get a list of the [awsIdentityAccessManagementKeyUsageFinding](resources/awsidentityaccessmanagementkeyusagefinding) objects and their properties.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PermissionsAnalytics.Read.OwnedBy | Not available. |

## HTTP request

```http
GET /identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.awsIdentityAcessManagementKeyUsageFinding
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

If successful, this method returns a `200 OK` response code and a collection of [awsIdentityAccessManagementKeyUsageFinding](resources/awsidentityaccessmanagementkeyusagefinding) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.awsIdentityAcessManagementKeyUsageFinding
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
  "@odata.context": "https://graph.microsoft.com/beta/identityGovernance/$metadata#permissionsAnalytics/aws/findings/microsoft.graph.awsIdentityAcessManagementKeyUsageFinding",
  "value": [
    {
      "@odata.type": "graph.awsIdentityAcessManagementKeyUsageFinding",
      "id": "aWRlbnRpdHlBY2Vzc01hbmFnZW1lbnRLZXlVc2FnZUZpbmRpbmcxMjM",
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
        "id":"QUtJQTU1VUhNS0IzNUJPSUpHUkk=",
        "externalId":"AKIA55UHMKB35BOIJGRI",
        "displayName": "AKIA55UHMKB35BOIJGRI",
        "authorizationSystem": {
          "@odata.type": "graph.awsAuthorizationSystem",
          "id": "{Id}",
          "authorizationSystemId": "956987887735",
          "authorizationSystemName": "cloudknox-development",
          "authorizationSystemType": "aws"
        },
        "owner": { // NOTE: Because of a limit in our current data model, we do not have all of the standard identity information
          "@odata.type": "graph.awsUser",
          "id": "YXJuOmF3czppYW06Ojk1Njk4Nzg4NzczNTp1c2VyL2dlZXRh",
          "externalId":"arn:aws:iam::956987887735:user/geeta",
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
    },

  ]
}
```