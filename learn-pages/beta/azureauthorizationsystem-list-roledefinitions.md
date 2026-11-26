---
ms.date: 2024-04-17T00:00:00.0000000Z
updated_at: 2025-05-07T01:58:00.0000000Z
git_commit_id: 1f5035a8efda199e4b26780d5cfbe3c1462d403d
---

# List roleDefinitions (for an Azure authorization system) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

Effective April 1, 2025, Microsoft Entra Permissions Management will no longer be available for purchase, and on October 1, 2025, we'll retire and discontinue support of this product. More information can be found [here](https://aka.ms/MEPMretire).

Get a list of the [azureRoleDefinition](resources/azureroledefinition) objects and their properties. Returns all Azure roles in an Azure authorization system.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
GET /external/authorizationSystems/{id}/microsoft.graph.azureAuthorizationSystem/roleDefinitions

```

## Optional query parameters

This method supports the `$select`, `$filter`, `$count`, `$top`, and `$skipToken` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [azureRoleDefinition](resources/azureroledefinition) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/external/authorizationSystems/{id}/microsoft.graph.azureAuthorizationSystem/roleDefinitions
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#external/authorizationSystems/{id}/microsoft.graph.azureAuthorizationSystem/roleDefinitions",
  "value": [
    {
      "id": "YjI0OTg4YWMtNjE4MC00MmEwLWFiODgtMjBmNzM4MmRkMjRj",
      "externalId": "b24988ac-6180-42a0-ab88-20f7382dd24c",
      "displayName": "Contributor",
      "azureRoleDefinitionType": "system",
      "assignableScopes": ["/"]
    },
    {
      "id": "ODg3YTk2ODgtYjBlZi00YjYxLWI1ODEtM2M3Njk5YjMzYTBk",
      "externalId": "887a9688-b0ef-4b61-b581-3c7699b33a0d",
      "displayName": "ck_pod_user_1665116757198",
      "azureRoleDefinitionType": "custom",
      "assignableScopes": ["/subscriptions/2c47abb7-ade6-4700-9a19-ac8c191a2ab8"]
    }
  ]
}
```