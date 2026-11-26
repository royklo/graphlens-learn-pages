---
ms.date: 2025-06-23T00:00:00.0000000Z
updated_at: 2025-12-16T23:23:00.0000000Z
git_commit_id: 112c84caccbaafa41d43a678c4335f697d110e02
---

# List certificateBasedAuthPki objects - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get a list of the [certificateBasedAuthPki](resources/certificatebasedauthpki) objects and their properties.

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
GET /directory/publicKeyInfrastructure/certificateBasedAuthConfigurations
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

If successful, this method returns a `200 OK` response code and a collection of [certificateBasedAuthPki](resources/certificatebasedauthpki) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/directory/publicKeyInfrastructure/certificateBasedAuthConfigurations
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
      "@odata.type": "#microsoft.graph.certificateBasedAuthPki",
      "id": "fdd9841c-90c6-4234-a116-d72a5cd2c583",
      "deletedDateTime": null,
      "displayName": "Contoso PKI",
      "status": "succeeded",
      "statusDetails": null,
      "lastModifiedDateTime": "2024-10-16T18:09:56Z"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/publickeyinfrastructureroot-list-certificatebasedauthconfigurations?view=graph-rest-beta&accept=text/markdown)
