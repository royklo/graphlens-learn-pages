---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# Get loginPage - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a [loginPage](resources/loginpage) associated with an attack simulation campaign for a tenant. Login pages are shown to users in attack simulations that use *credential harvest* and *link in attachment* social engineering techniques.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | AttackSimulation.Read.All, AttackSimulation.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | AttackSimulation.Read.All, AttackSimulation.ReadWrite.All |

## HTTP request

```http
GET /security/attackSimulation/loginPages/{loginPageId}
GET /security/attackSimulation/simulations/{simulationId}/loginPage
```

## Optional query parameters

This method doesn't currently support the [OData query parameters](/en-us/graph/query-parameters) to customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [loginPage](resources/loginpage) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/attackSimulation/loginPages/2f5548d1-0dd8-4cc8-9de0-e0d6ec7ea3dc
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
    "id": "2f5548d1-0dd8-4cc8-9de0-e0d6ec7ea3dc",
    "diplayName": "AttackSimTest loginPage",
    "description": "AttackSim Test loginPage",
    "status": "draft",
    "source": "tenant",
    "language": "en",
    "createdBy": {
      "email": "alexwaber@contoso.com",
      "id": "1rdfcb49-1065-46a6-b1c3-672071e20a6b",
      "displayName": "Alex Waber"
    },
    "createdDateTime": "2022-01-12T03:15:01.5906699Z",
    "lastModifiedBy": {
      "email": "alexwaber@contoso.com",
      "id": "1rdfcb49-1065-46a6-b1c3-672071e20a6b",
      "displayName": "Alex Waber"
    },
    "lastModifiedDateTime": "2021-10-07T12:23:18.8157586Z",
    "content": "<meta http-equiv=\"Content-Type\" content=\"text/html>\">"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/loginpage-get?view=graph-rest-1.0&accept=text/markdown)
