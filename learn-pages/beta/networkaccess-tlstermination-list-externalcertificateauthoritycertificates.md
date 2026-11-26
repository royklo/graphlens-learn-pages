---
ms.date: 2025-05-23T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# List externalCertificateAuthorityCertificates - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Get a list of the [externalCertificateAuthorityCertificate](resources/networkaccess-externalcertificateauthoritycertificate) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccess.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | NetworkAccess.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /networkAccess/tls/externalCertificateAuthorityCertificates
```

## Optional query parameters

This method supports the `$top`, `$count`, `$skip`, `$filter` and `$select`[OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [externalCertificateAuthorityCertificate](resources/networkaccess-externalcertificateauthoritycertificate) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/tls/externalCertificateAuthorityCertificates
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
      "@odata.type": "#microsoft.graph.networkaccess.externalCertificateAuthorityCertificate",
      "id": "365da4f6-6194-401d-b787-b09815be36e3",
      "name": "Contoso Enterprise CA",
      "commonName": "Contoso Enterprise Root CA",
      "organizationName": "Contoso Ltd",
      "validity": {
        "@odata.type": "microsoft.graph.networkaccess.validityDate",
        "startDateTime": "2025-02-10T00:00:00Z",
        "endDateTime": "2026-02-10T00:00:00Z"
      },
      "status": "active"
    }
  ]
}
```