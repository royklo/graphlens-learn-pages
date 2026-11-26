---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Create acronym - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.search

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [acronym](resources/search-acronym) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | SearchConfiguration.Read.All | SearchConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | SearchConfiguration.Read.All | SearchConfiguration.ReadWrite.All |

## HTTP request

```http
POST /search/acronyms
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [acronym](resources/search-acronym) object.

The following table shows the properties that are available when you create an [acronym](resources/search-acronym).

| Property | Type | Description |
| --- | --- | --- |
| description | String | A brief description of the acronym that gives users more information about the acronym and what it stands for. Inherited from [searchAnswer](resources/search-searchanswer). |
| displayName | String | The actual short form or acronym. Inherited from [searchAnswer](resources/search-searchanswer). |
| standsFor | String | What the acronym stands for. |
| state | microsoft.graph.search.answerState | State of the acronym. The possible values are: `published`, `draft`, `excluded`, `unknownFutureValue`. |
| webUrl | String | The URL of the page or website where users can go for more information about the acronym. Inherited from [searchAnswer](resources/search-searchanswer). |

## Response

If successful, this method returns a `201 Created` response code with the ID of the acronym created.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/search/acronyms
Content-Type: application/json

{
  "displayName": "DNN",
  "standsFor": "Deep Neural Network",
  "description": "A deep neural network is a neural network with a certain level of complexity, a neural network with more than two layers.",
  "webUrl": "http://microsoft.com/deep-neural-network",
  "state": "draft"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "id": "733b26d5-af76-4eea-ac69-1a0ce8716897"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/search-searchentity-post-acronyms?view=graph-rest-1.0&accept=text/markdown)
