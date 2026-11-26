---
ms.date: 2026-11-02T00:00:00.0000000Z
updated_at: 2026-11-24T00:41:00.0000000Z
git_commit_id: 395df974bf884c7ba4a1e8780672e5b8ff68cd3e
---

# List contents - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.contentManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List the [installedContentItem](resources/security-contentmanagement-installedcontentitem) resources installed under a specific [installedPackage](resources/security-contentmanagement-installedpackage) in the calling tenant.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ContentHub-Installed.Read.All | ContentHub-Installed.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ContentHub-Installed.Read.All | ContentHub-Installed.ReadWrite.All |

## HTTP request

```http
GET /security/contentManagement/installedPackages/{packageId}/contents
```

## Optional query parameters

This method supports `$select`, `$filter` (`id`, `contentProductId`, `kind`, `version`, `packageId`, `packageVersion`, `installedDateTime`, and `lastModifiedDateTime`), `$orderby` (`version`, `installedDateTime`, and `lastModifiedDateTime`), `$count`, `$top` (default and maximum 100), and `$skiptoken` (server-driven paging via `@odata.nextLink`). It doesn't support `$skip`, `$search`, `$expand`, or delta queries. For general information, see [OData query parameters](/en-us/graph/query-parameters).

The supported `$filter` operators are `eq` and `ne` for all filterable properties. The `installedDateTime` and `lastModifiedDateTime` properties also support `gt`, `ge`, `lt`, and `le`.

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| packageId | String | The stable identifier (`id`) of the parent [installedPackage](resources/security-contentmanagement-installedpackage). |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.contentManagement.installedContentItem](resources/security-contentmanagement-installedcontentitem) objects in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/security/contentManagement/installedPackages/azuresentinel.azure-sentinel-solution-entraid/contents?$filter=kind eq 'AnalyticsRule'&$orderby=version&$top=100
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#security/contentManagement/installedPackages/azuresentinel.azure-sentinel-solution-entraid/contents",
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.contentManagement.installedContentItem",
      "id": "EntraIDSuspiciousConsentGrant",
      "contentProductId": "azuresentinel.analyticsrule.entraidsuspiciousconsentgrant",
      "kind": "AnalyticsRule",
      "version": "2.0.1",
      "packageId": "azuresentinel.azure-sentinel-solution-entraid-sl",
      "packageVersion": "3.1.0",
      "installedDateTime": "2026-08-25T09:21:47Z",
      "lastModifiedDateTime": "2026-08-25T09:21:47Z"
    }
  ]
}
```