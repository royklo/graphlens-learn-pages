---
ms.date: 2024-09-23T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# List filteringRules - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [filteringRule](resources/networkaccess-filteringrule) objects and their properties. The following derived types are supported:

- [fqdnFilteringRule](resources/networkaccess-fqdnfilteringrule)
- [webCategoryFilteringRule](resources/networkaccess-webcategoryfilteringrule)

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccessPolicy.Read.All | NetworkAccessPolicy.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkaccess/filteringPolicies/{filteringPolicyId}?$expand=policyRules
```

## Optional query parameters

This method doesn't support OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.networkaccess.filteringRule](resources/networkaccess-filteringrule) objects in the response body. The **@odata.type** property in the response object indicates the type of the **filteringRule** object.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkaccess/filteringPolicies/d0187e08-04cc-41b4-9a47-dd640e804280?$expand=policyRules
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
            "@odata.context": "https://graph.microsoft.com/beta/$metadata#networkAccess/filteringPolicies(policyRules())/$entity",
            "id": "d0187e08-04cc-41b4-9a47-dd640e804280",
            "name": "Block Social",
            "description": "Block Social",
            "version": "1.0.0",
            "lastModifiedDateTime": "2023-10-29T11:33:55Z",
            "createdDateTime": "2023-10-29T11:33:55Z",
            "action": "block",
            "policyRules@odata.context": "https://graph.microsoft.com/beta/$metadata#networkAccess/filteringPolicies('d0187e08-04cc-41b4-9a47-dd640e804280')/policyRules",
            "policyRules": [
                {
                    "@odata.type": "#microsoft.graph.networkaccess.webCategoryFilteringRule",
                    "id": "36ce876d-16aa-4059-83db-9deab5adeb68",
                    "name": "Block Social",
                    "ruleType": "webCategory",
                    "destinations": [
                        {
                            "@odata.type": "#microsoft.graph.networkaccess.webCategory",
                            "name": "SocialNetworking",
                            "displayName": "Social Networks in General + Facebook + Facebook: Posting + Facebook: Commenting + Facebook: Friends + Facebook: Photo Upload + Facebook: Events + Facebook: Apps + Facebook: Chat + Facebook: Questions + Facebook: Video Upload + Facebook: Groups + Facebook: Games + Twitter + Twitter: Posting + Twitter: Mail + Twitter: Follow + Youtube + Youtube: Commenting + Youtube: Video Upload + Youtube: Sharing + Instagram + Instagram: Upload + Instagram: Commenting + Instagram: Private Message + Tumblr + Tumblr: Posting + Tumblr: Commenting + Tumblr: Photo or Video Upload + Google+ + Google+: Posting + Google+: Commenting + Google+: Photo Upload + Google+: Video Upload + Google+: Video Chat + Pinterest + Pinterest: Pin + Pinterest: Commenting + Ask.fm + Ask.fm: Ask + Ask.fm: Answer + Wordpress + Wordpress: Posting + Wordpress: Upload + TikTok",
                            "group": "Productivity"
                        }
                    ]
                }
            ]
        }
    ]
}

```