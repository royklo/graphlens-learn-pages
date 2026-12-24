---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Get contentPackage - Microsoft Graph beta

Namespace: microsoft.graph.security.contentManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of a [contentPackage](resources/security-contentmanagement-contentpackage) object at its latest published catalog version.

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
GET /security/contentManagement/packages/{packageId}
```

## Optional query parameters

This method supports `$select` and `$expand` on `contents`. By-key reads include **source**, **dependencies**, and **mainTemplate** by default. It doesn't support `$search` or delta queries. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| packageId | String | The stable identifier (`id`) of the [contentPackage](resources/security-contentmanagement-contentpackage). |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [microsoft.graph.security.contentManagement.contentPackage](resources/security-contentmanagement-contentpackage) object in the response body.

## Examples

### Request

The following example shows a request that retrieves a catalog package and expands its contained content items.

```http
GET https://graph.microsoft.com/beta/security/contentManagement/packages/azuresentinel.azure-sentinel-solution-entraid?$expand=contents($select=id,contentProductId,kind,displayName,version)
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#security/contentManagement/packages/$entity",
  "@odata.type": "#microsoft.graph.security.contentManagement.contentPackage",
  "id": "azuresentinel.azure-sentinel-solution-entraid",
  "contentProductId": "azuresentinel.azure-sentinel-solution-entraid-sl",
  "kind": "Solution",
  "version": "3.1.0",
  "displayName": "Microsoft Entra ID",
  "description": "Detects suspicious sign-in and consent activity.",
  "descriptionHtml": "<p>Detects suspicious sign-in and consent activity.</p>",
  "icon": "https://store-images.s-microsoft.com/image/package.png",
  "publisherDisplayName": "Microsoft",
  "source": {
    "@odata.type": "#microsoft.graph.security.contentManagement.contentPackageSource",
    "kind": "marketplace",
    "displayName": "Microsoft Sentinel content hub",
    "sourceId": "azuresentinel.azure-sentinel-solution-entraid-sl"
  },
  "author": {
    "@odata.type": "#microsoft.graph.security.contentManagement.contentAuthor",
    "displayName": "Microsoft",
    "email": null,
    "link": "https://www.microsoft.com"
  },
  "support": {
    "@odata.type": "#microsoft.graph.security.contentManagement.contentSupport",
    "displayName": "Microsoft Corporation",
    "email": "support@microsoft.com",
    "tier": "microsoft",
    "link": "https://support.microsoft.com"
  },
  "providers": [
    "Microsoft Entra ID"
  ],
  "categories": {
    "@odata.type": "#microsoft.graph.security.contentManagement.contentCategories",
    "domains": [
      "Identity"
    ],
    "verticals": []
  },
  "dependencies": {
    "@odata.type": "#microsoft.graph.Json",
    "operator": "and",
    "criteria": [
      {
        "contentId": "EntraIDWorkbook",
        "version": "1.4.0"
      }
    ]
  },
  "mainTemplate": {
    "@odata.type": "#microsoft.graph.Json",
    "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentTemplate.json#",
    "contentVersion": "1.0.0.0",
    "resources": []
  },
  "migratedToPackageId": null,
  "isPreview": false,
  "isFeatured": true,
  "isNew": false,
  "isDeprecated": false,
  "contents": [
    {
      "@odata.type": "#microsoft.graph.security.contentManagement.contentItem",
      "id": "EntraIDSuspiciousConsentGrant",
      "contentProductId": "azuresentinel.analyticsrule.entraidsuspiciousconsentgrant",
      "kind": "AnalyticsRule",
      "displayName": "Suspicious OAuth consent grant",
      "version": "2.0.1"
    }
  ]
}
```