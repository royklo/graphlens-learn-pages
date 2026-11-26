---
ms.date: 2025-10-10T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# List webApplicationFirewallVerificationModel objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [webApplicationFirewallVerificationModel](resources/webapplicationfirewallverificationmodel) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | RiskPreventionProviders.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- External ID User Flow Administrator
- Application Administrator
- Directory Reader
- Security Reader
- Security Administrator

## HTTP request

```http
GET /identity/riskPrevention/webApplicationFirewallVerifications
```

## Optional query parameters

This method supports some of the OData query parameters, including `$expand` to include related resources. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [webApplicationFirewallVerificationModel](resources/webapplicationfirewallverificationmodel) objects in the response body.

## Examples

### Example 1: Retrieve all webApplicationFirewallVerifications.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/identity/riskPrevention/webApplicationFirewallVerifications
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/riskPrevention/webApplicationFirewallVerifications(provider())",
    "value": [
        {
            "id": "00000000-0000-0000-0000-000000000000",
            "verifiedHost": "www.contoso.com",
            "providerType": "cloudflare",
            "verificationResult": {
                "status": "success",
                "verifiedOnDateTime": "2025-10-04T00:50:26.4909654Z",
                "errors": [],
                "warnings": []
            },
            "verifiedDetails": {
                "@odata.type": "#microsoft.graph.cloudFlareVerifiedDetailsModel",
                "zoneId": "11111111111111111111111111111111",
                "dnsConfiguration": {
                    "name": "www.contoso.com",
                    "isProxied": true,
                    "recordType": "cname",
                    "value": "contoso.azurefd.net",
                    "isDomainVerified": true
                },
                "enabledRecommendedRulesets": [
                    {
                        "rulesetId": "22222222222222222222222222222222",
                        "name": "CloudFlare Managed Ruleset",
                        "phaseName": "http_request_firewall_managed"
                    }
                ],
                "enabledCustomRules": [
                    {
                        "ruleId": "33333333333333333333333333333333",
                        "name": "Block SQL Injection",
                        "action": "block"
                    },
                    {
                        "ruleId": "44444444444444444444444444444444",
                        "name": "Block XSS",
                        "action": "block"
                    }
                ]
            },
        }
    ]
}
```

### Example 2: Retrieve all webApplicationFirewallVerifications along with the details of their associated provider.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/identity/riskPrevention/webApplicationFirewallVerifications?$expand=provider
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/riskPrevention/webApplicationFirewallVerifications(provider())",
    "value": [
        {
            "id": "00000000-0000-0000-0000-000000000000",
            "verifiedHost": "www.contoso.com",
            "providerType": "cloudflare",
            "verificationResult": {
                "status": "success",
                "verifiedOnDateTime": "2025-10-04T00:50:26.4909654Z",
                "errors": [],
                "warnings": []
            },
            "verifiedDetails": {
                "@odata.type": "#microsoft.graph.cloudFlareVerifiedDetailsModel",
                "zoneId": "11111111111111111111111111111111",
                "dnsConfiguration": {
                    "name": "www.contoso.com",
                    "isProxied": true,
                    "recordType": "cname",
                    "value": "contoso.azurefd.net",
                    "isDomainVerified": true
                },
                "enabledRecommendedRulesets": [
                    {
                        "rulesetId": "22222222222222222222222222222222",
                        "name": "CloudFlare Managed Ruleset",
                        "phaseName": "http_request_firewall_managed"
                    }
                ],
                "enabledCustomRules": [
                    {
                        "ruleId": "33333333333333333333333333333333",
                        "name": "Block SQL Injection",
                        "action": "block"
                    },
                    {
                        "ruleId": "44444444444444444444444444444444",
                        "name": "Block XSS",
                        "action": "block"
                    }
                ]
            },
            "provider@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/riskPrevention/webApplicationFirewallVerifications('00000000-0000-0000-0000-000000000000')/webApplicationFirewallProviders",
            "provider": {
                "@odata.type": "#microsoft.graph.cloudFlareWebApplicationFirewallProvider",
                "id": "55555555-5555-5555-5555-555555555555",
                "displayName": "CloudFlare Provider Example",
                "zoneId": "11111111111111111111111111111111"
            }
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/riskpreventioncontainer-list-webapplicationfirewallverifications?view=graph-rest-1.0&accept=text/markdown)
