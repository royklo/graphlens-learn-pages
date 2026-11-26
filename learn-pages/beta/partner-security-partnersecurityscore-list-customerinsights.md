---
ms.date: 2024-09-18T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# List customerInsights - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.partner.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [customerInsight](resources/partner-security-customerinsight) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PartnerSecurity.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PartnerSecurity.Read.All | Not available. |

## HTTP request

```http
GET /security/partner/securityScore/customerInsights
```

## Optional query parameters

This method supports OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

Server-side pagination is supported by following the `nextLink` provided in the API response when you use the `$skipToken` OData query parameter. Using client-side pagination with `$skip` and `$top` isn't supported.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.partner.security.customerInsight](resources/partner-security-customerinsight) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/partner/securityScore/customerInsights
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
      "@odata.type": "#microsoft.graph.partner.security.customerInsight",
      "tenantId": "d90cb160-123d-0608-3fd6-c53551dcc20c",
      "mfa": {
        "@odata.type": "microsoft.graph.partner.security.customerMfaInsight",
        "compliantAdminsCount": 1,
        "compliantNonAdminsCount": 2,
        "totalUsersCount": 5,
        "securityDefaultsStatus": "enabled",
        "mfaConditionalAccessPolicyStatus": "disabled",
        "legacyPerUserMfaStatus": "disabled"
      }
    }
  ]
}
```