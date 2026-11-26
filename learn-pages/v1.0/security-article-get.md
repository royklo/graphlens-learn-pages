---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Get article - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph.security

Note

The Microsoft Threat Intelligence APIs are available to all customers with a Microsoft Defender XDR or Microsoft Sentinel license. No separate license is required to access these APIs.

Read the properties and relationships of an [article](resources/security-article) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatIntelligence.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatIntelligence.Read.All | Not available. |

## HTTP request

```http
GET /security/threatIntelligence/articles/{articleId}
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

If successful, this method returns a `200 OK` response code and a [microsoft.graph.security.article](resources/security-article) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/security/threatIntelligence/articles/a272d5ab
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```json
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "$metadata#articles/$entity",
  "id": "a272d5ab",
  "createdDateTime": "2023-03-03T18:20:22.677Z",
  "lastUpdatedDateTime": "2023-03-03T18:20:22.677Z",
  "title": "Batloader Malware Abuses Legitimate Tools Uses Obfuscated JavaScript Files in Q4 2022 Attacks",
  "summary": {
      "content": "Trend Micro discusses Batloader campaigns that were observed in the last quarter of 2022.",
      "format": "markdown"
  },
  "isFeatured": false,
  "body": {
      "content": "#### Description\r\nTrend Micro discusses Batloader...",
      "format": "markdown"
  },
  "tags": [
      "OSINT",
      "Batloader",
      "RoyalRansomware",
      "Python",
      "JavaScript",
      "MSI",
      "PowerShell"
  ],
  "imageUrl": null
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/security-article-get?view=graph-rest-beta&accept=text/markdown)
