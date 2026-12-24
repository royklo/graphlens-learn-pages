---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Get contentItem - Microsoft Graph beta

Namespace: microsoft.graph.security.contentManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of a [contentItem](resources/security-contentmanagement-contentitem) object shipped by a published [contentPackage](resources/security-contentmanagement-contentpackage).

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
GET /security/contentManagement/packages/{packageId}/contents/{contentId}
```

## Optional query parameters

This method supports `$select`. By-key reads include **dependencies** and **mainTemplate** by default. It doesn't support `$search`, `$expand`, or delta queries. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| packageId | String | The stable identifier (`id`) of the parent [contentPackage](resources/security-contentmanagement-contentpackage). |
| contentId | String | The customer-facing identifier (`id`) of the [contentItem](resources/security-contentmanagement-contentitem). |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [microsoft.graph.security.contentManagement.contentItem](resources/security-contentmanagement-contentitem) object in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/security/contentManagement/packages/azuresentinel.azure-sentinel-solution-entraid/contents/EntraIDSuspiciousConsentGrant
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#security/contentManagement/packages/azuresentinel.azure-sentinel-solution-entraid/contents/$entity",
  "@odata.type": "#microsoft.graph.security.contentManagement.contentItem",
  "id": "EntraIDSuspiciousConsentGrant",
  "contentProductId": "azuresentinel.analyticsrule.entraidsuspiciousconsentgrant",
  "packageId": "azuresentinel.azure-sentinel-solution-entraid-sl",
  "kind": "AnalyticsRule",
  "displayName": "Suspicious OAuth consent grant",
  "version": "2.0.1",
  "packageVersion": "3.1.0",
  "isDeprecated": false,
  "dependencies": {
    "@odata.type": "#microsoft.graph.Json",
    "operator": "and",
    "criteria": []
  },
  "mainTemplate": {
    "@odata.type": "#microsoft.graph.Json",
    "kind": "Scheduled",
    "query": "AuditLogs | where OperationName == 'Consent to application'"
  }
}
```