---
ms.date: 2024-04-18T00:00:00.0000000Z
updated_at: 2025-05-07T01:58:00.0000000Z
git_commit_id: 1f5035a8efda199e4b26780d5cfbe3c1462d403d
---

# List resources (for an AWS authorization system) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

List the [awsAuthorizationSystemResource](resources/awsauthorizationsystemresource) objects and their properties for a provided AWS authorization system.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /external/authorizationSystems/{id}/microsoft.graph.awsAuthorizationSystem/resources
```

## Optional query parameters

This method supports the `$select`, `$filter`, `$top`, and `$skipToken` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [awsAuthorizationSystemResource](resources/awsauthorizationsystemresource) objects in the response body.

## Examples

### Request

The following example shows a request to list the AWS resources for a provided AWS authorization system.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/external/authorizationSystems/{id}/microsoft.graph.awsAuthorizationSystem/resources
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#external/authorizationSystems/{id}/resources",
  "value": [
    {
      "id": "YXJuOmF3czpzMzo6OnRlc3RidWNrZXQ=",
      "externalId": "arn:aws:s3:::testbucket",
      "displayName": "testbucket",
      "resourceType": "bucket",
      "service": {
        "id": "s3"
      }
    },
    {
      "id": "YXJuOmF3czplYzI6dXMtd2VzdC0yOjEyMzQ1Njc4OTAxMjppbnN0YW5jZS9pLTA0ZjVkNWJmOGUwNDZiZDAw",
      "externalId": "arn:aws:ec2:us-west-2:123456789012:instance/i-04f5d5bf8e046bd00",
      "displayName": "staging-instance",
      "resourceType": "instance",
      "service": {
        "id": "ec2"
      }
    }
  ]
}
```