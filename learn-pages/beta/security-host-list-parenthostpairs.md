---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# List parentHostPairs - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

The Microsoft Threat Intelligence APIs are available to all customers with a Microsoft Defender XDR or Microsoft Sentinel license. No separate license is required to access these APIs.

Get the list of [hostPair](resources/security-hostpair) resources associated with a specified host, where that host is the *child* and has an incoming pairing with a *parent*.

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
GET /security/threatIntelligence/hosts/{hostId}/parentHostPairs
```

## Optional query parameters

This method supports `$count`, `$filter`, `$orderby`, `$select`, `$skip`, and `$top` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

The following properties can be used for `$filter` calls.

| Property | Example | Notes |
| --- | --- | --- |
| All [hostPair](resources/security-hostpair) properties | `$filter=(linkKind eq 'redirect')` | Use the name as it appears in the [hostPair](resources/security-hostpair) resource. |
| childHost/id | `$filter=(childHost/id eq 'contoso.com')` | Full path is requried for `$filter` usage. |
| parentHost/id | `$filter=(parentHost/id in ('contoso.com','downstream.consoso.com'))` | Full path is required for `$filter` usage. |

The following properties can be used for `$orderby` calls.

| Property | Example |
| --- | --- |
| firstSeenDateTime | `$orderby=firstSeenDateTime desc` |
| lastSeenDateTime | `$orderby=lastSeenDateTime asc` |

The following properties can be used for `$select` calls.

| Property | Example | Notes |
| --- | --- | --- |
| All [hostPair](resources/security-hostpair) properties | `$select=id,firstSeenDateTime` | Use the name as it appears in the [hostPair](resources/security-hostpair) resource. |
| parentHost | `$select=parentHost` | Doesn't support selecting on nested properties (for example `parentHost/id`). |
| childHost | `$select=childHost` | Doesn't support selecting on nested properties (for example `childHost/id`). |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.hostPair](resources/security-hostpair) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/threatIntelligence/hosts/contoso.com/parentHostPairs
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
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.hostPair",
      "id": "ZmluYWxSZWRpcmVjdCQkY29udG9zby5jb20kJGNvbnRvc28uY29tJCRjb250b3NvLmNvbQ==",
      "firstSeenDateTime": "2022-05-11T01:27:14.187Z",
      "lastSeenDateTime": "2023-06-23T06:33:31.493Z",
      "linkKind": "finalRedirect",
      "parentHost": {
        "id": "contoso.com"
      },
      "childHost": {
        "id": "microsoft.com"
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-host-list-parenthostpairs?view=graph-rest-1.0&accept=text/markdown)
