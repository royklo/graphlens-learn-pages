---
ms.date: 2025-05-23T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# List policyRules for TLS Inspection - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [tlsInspectionRule](resources/networkaccess-tlsinspectionrule) objects in a [tlsInspectionPolicy](resources/networkaccess-tlsinspectionpolicy).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccess.Read.All | NetworkAccess.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess.Read.All | NetworkAccess.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccess/tlsInspectionPolicies/{tlsInspectionPolicyId}/policyRules
```

## Optional query parameters

This method supports the `$top`, `$count`, `$skip`, `$expand`, `$filter` and `$select`[OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [tlsInspectionRule](resources/networkaccess-tlsinspectionrule) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/tlsInspectionPolicies/b712c469-e7cd-e7cb-738f-94b199570b0d/policyRules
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#networkAccess/tlsInspectionPolicies('b712c469-e7cd-e7cb-738f-94b199570b0d')/policyRules",
  "value": [
    {
      "@odata.type": "#microsoft.graph.networkaccess.tlsInspectionRule",
      "id": "ecf99dcc-6575-4d01-83dc-3fa5a940c76b",
      "name": "Contoso TLS Rule 1",
      "priority": 100,
      "description": "My TLS rule",
      "action": "inspect",
      "settings": {
        "status": "enabled"
      },
      "matchingConditions": {
        "destinations": [
          {
            "@odata.type": "#microsoft.graph.networkaccess.tlsInspectionFqdnDestination",
            "values": [
              "www.contoso.com",
              "*.contoso.org"
            ]
          },
          {
            "@odata.type": "#microsoft.graph.networkaccess.tlsInspectionWebCategoriesDestination",
            "values": [
              "Entertainment"
            ]
          }
        ]
      }
    },
  ]
}
```