---
ms.date: 2024-04-18T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List openAwsSecurityGroupFinding objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

Get a list of the [openAwsSecurityGroupFinding](resources/openawssecuritygroupfinding) objects and their properties.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PermissionsAnalytics.Read.OwnedBy | Not available. |

## HTTP request

```http
GET /identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.openAwsSecurityGroupFinding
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

If successful, this method returns a `200 OK` response code and a collection of [openAwsSecurityGroupFinding](resources/openawssecuritygroupfinding) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/permissionsAnalytics/aws/findings/microsoft.graph.openAwsSecurityGroupFinding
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
  "@odata.context": "https://graph.microsoft.com/beta/identityGovernance/$metadata#permissionsAnalytics/aws/findings/microsoft.graph.openAwsSecurityGroupFinding",
  "value": [
    {
        "@odata.type": "graph.openAwsSecurityGroupFinding",
        "id": "b3BlbkF3c1NlY3VyaXR5R3JvdXBGaW5kaW5nMTAwMDAy",
        "securityGroup": {
            "@odata.type": "graph.awsAuthorizationSystemResource",
            "id": "YXJuOmF3czplYzI6dXMtZWFzdC0xOjk1Njk4Nzg4NzczNTpzZWN1cml0eS1ncm91cC9zZy0wN2RhODgxNzU2NGVkMzM4MQ==",
            "externalId": "arn:aws:ec2:us-east-1:956987887735:security-group/sg-07da8817564ed3381",
            "displayName": "s10-sg",
            "resourceType": "networkSecurityGroups",
            "authorizationSystem": {
              "@odata.type": "graph.awsAuthorizationSystem",
              "id": "{Id}",
              "authorizationSystemId": "377596131774",
              "authorizationSystemName": "cloudknox-staging",
              "authorizationSystemType": "aws"
            }
        },
        "inboundPorts": {
            "@odata.type": "graph.allInboundPorts"
        },
        "assignedComputeInstancesDetails@odata.count": 1, // We created a work item for the future implementation of expanding this the assignedComputeInstancesDetails property https://identitydivision.visualstudio.com/Engineering/_workitems/edit/2503297
        "totalStorageBucketCount": 0,
        "createdDateTime ": "2020-10-09T20:11:45.671Z"
    }
  ]
}
```