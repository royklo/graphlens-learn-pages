---
ms.date: 2025-10-06T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# List fraudProtectionProviders - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [fraudProtectionProvider](resources/fraudprotectionprovider) object and their properties. The following derived types are supported:

- [arkoseFraudProtectionProvider](resources/arkosefraudprotectionprovider)
- [humanSecurityFraudProtectionProvider](resources/humansecurityfraudprotectionprovider)

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | RiskPreventionProviders.Read.All | RiskPreventionProviders.ReadWrite.All |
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
GET /identity/riskPrevention/fraudProtectionProviders
```

## Optional query parameters

This method supports the `$select` OData query parameter to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [fraudProtectionProvider](resources/fraudprotectionprovider) objects in the response body. The **@odata.type** property in the response object indicates the type of the **fraudProtectionProvider** object.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identity/riskprevention/fraudprotectionproviders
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/riskPrevention/fraudProtectionProviders",
    "value": [
        {
            "@odata.type": "#microsoft.graph.arkoseFraudProtectionProvider",
            "id": "0bb2618b-51f7-4e83-bcb8-84e70f7cf84d",
            "displayName": "Arkose Sign-Up Protection",
            "publicKey": "A1EE42E0-C88B-47FE-A176-5E9FB8F116FB",
            "clientSubDomain": "client-api",
            "verifySubDomain": "verify-api"
        }
     ]
}

```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/riskpreventioncontainer-list-fraudprotectionproviders?view=graph-rest-1.0&accept=text/markdown)
