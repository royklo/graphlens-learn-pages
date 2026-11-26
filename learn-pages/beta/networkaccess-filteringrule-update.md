---
ms.date: 2024-09-20T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# Update filteringRule - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [filteringRule](resources/networkaccess-filteringrule) object. The following derived types are supported:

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
| Delegated (work or school account) | NetworkAccess.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
PATCH /networkaccess/filteringPolicies/{filteringPolicyId}/policyRules/{filteringRuleId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

You must specify the **@odata.type** property and the value of the **filteringRule** object type to update. For example, `"@odata.type": "#microsoft.graph.networkaccess.webCategoryFilteringRule"`.

| Property | Type | Description |
| --- | --- | --- |
| name | String | The display name. Inherited from [microsoft.graph.networkaccess.policyRule](resources/networkaccess-policyrule). Required. |
| ruleType | microsoft.graph.networkaccess.networkDestinationType | The destination rule type. The possible values are `fqdn` and `webCategory`. Required. |
| destinations | [microsoft.graph.networkaccess.ruleDestination](resources/networkaccess-ruledestination) collection | A collection of destinations to update. Optional. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/networkaccess/filteringPolicies/bb1d249e-0691-477c-aae4-adfca179746a/policyRules/4619a550-7466-41ac-bdd9-b118bb6e004a
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.networkaccess.webCategoryFilteringRule",
  "name": "Gambling and Storage cateogries",
  "destinations": [
    {
      "@odata.type": "#microsoft.graph.networkaccess.webCategory",
      "name": "Gambling"
    },
    {
      "@odata.type": "#microsoft.graph.networkaccess.webCategory",
      "name": "WebRepositoryAndStorage"
    }
  ]
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```