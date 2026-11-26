---
ms.date: 2024-11-26T00:00:00.0000000Z
updated_at: 2025-12-02T00:35:00.0000000Z
git_commit_id: 4277d94d01854f7e6b48492c711fbaa8f647c557
---

# List certificateAuthorityDetail objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [certificateAuthorityDetail](resources/certificateauthoritydetail) objects and their properties.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PublicKeyInfrastructure.Read.All | PublicKeyInfrastructure.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PublicKeyInfrastructure.Read.All | PublicKeyInfrastructure.ReadWrite.All |

Important

For delegated access using work or school accounts where the signed-in user is acting on another user, they must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Privileged Authentication Administrator
- Authentication Administrator

## HTTP request

```http
GET /directory/publicKeyInfrastructure/certificateBasedAuthConfigurations/{certificateBasedAuthPkiId}/certificateAuthorities
```

## Optional query parameters

This method supports the `$filter` (`eq`, `startswith`), `$top`, `$orderby`, and `$count` OData query parameters to help customize the response. For `$top`, the default page size is 100 and max is 999. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [certificateAuthorityDetail](resources/certificateauthoritydetail) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/directory/publicKeyInfrastructure/certificateBasedAuthConfigurations/{certificateBasedAuthPkiId}/certificateAuthorities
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
      "@odata.type": "#microsoft.graph.certificateAuthorityDetail",
      "id": "90777c92-2eb3-4a68-931d-4a3e1e1c741f",
      "deletedDateTime": null,
      "certificateAuthorityType": "root",
      "certificate": "Binary",
      "displayName": "Contoso2 CA1",
      "issuer": "Contoso2",
      "issuerSubjectKeyIdentifier": "C0E9....711A",
      "createdDateTime": "2024-10-25T18:05:28Z",
      "expirationDateTime": "2027-08-29T02:05:57Z",
      "thumbprint": "C6FA....4E9CF2",
      "certificateRevocationListUrl": null,
      "deltacertificateRevocationListUrl": null,
      "isIssuerHintEnabled": true
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/certificatebasedauthpki-list-certificateauthorities?view=graph-rest-1.0&accept=text/markdown)
