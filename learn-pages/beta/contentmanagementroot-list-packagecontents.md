---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# List packageContents - Microsoft Graph beta

Namespace: microsoft.graph.security.contentManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List [contentItem](resources/security-contentmanagement-contentitem) resources across all published packages in the security content catalog. This flat, query-only collection enables cross-package discovery; to read a single content item by ID, use [Get contentItem](security-contentmanagement-contentitem-get) on `/security/contentManagement/packages/{packageId}/contents/{contentId}`.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ContentHub-Catalog.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ContentHub-Catalog.Read.All | Not available. |

## HTTP request

```http
GET /security/contentManagement/packageContents
```

## Optional query parameters

This method supports `$select` (**dependencies** and **mainTemplate** aren't available on collection reads, even with `$select`), `$filter` (`id`, `contentProductId`, `kind`, `version`, `displayName`, `packageId`, `packageVersion`, and `isDeprecated`), `$orderby` (`displayName` and `version`), `$count`, `$top` (default and maximum 100), `$skiptoken` (server-driven paging via `@odata.nextLink` for non-search requests), and `$search` (free-text search returning up to 100 results without `@odata.nextLink`). It doesn't support `$skip`, `$expand`, or delta queries. For general information, see [OData query parameters](/en-us/graph/query-parameters).

The supported `$filter` operators are `eq` and `ne` for all filterable properties.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.contentManagement.contentItem](resources/security-contentmanagement-contentitem) objects in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/security/contentManagement/packageContents?$search=suspicious%20consent&$filter=kind eq 'AnalyticsRule'&$orderby=displayName&$top=100&$count=true
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#security/contentManagement/packageContents",
  "@odata.count": 2,
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.contentManagement.contentItem",
      "id": "EntraIDSuspiciousConsentGrant",
      "contentProductId": "azuresentinel.analyticsrule.entraidsuspiciousconsentgrant",
      "packageId": "azuresentinel.azure-sentinel-solution-entraid-sl",
      "kind": "AnalyticsRule",
      "displayName": "Suspicious OAuth consent grant",
      "version": "2.0.1",
      "packageVersion": "3.1.0",
      "isDeprecated": false
    }
  ]
}
```