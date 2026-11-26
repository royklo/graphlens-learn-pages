---
ms.date: 2025-10-10T00:00:00.0000000Z
updated_at: 2026-10-30T00:40:00.0000000Z
git_commit_id: ac5e3408b1733b2eed6cd414cf0cc9176d226d90
---

# Get verifiableCredentialsAuthenticationMethodConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of the [verifiableCredentialsAuthenticationMethodConfiguration](resources/verifiablecredentialsauthenticationmethodconfiguration) object. The response indicates whether tenant-wide collection and exposure of identity verification events and credential provenance information are enabled.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.Read.AuthenticationMethod | Policy.Read.All, Policy.ReadWrite.AuthenticationMethod |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.Read.AuthenticationMethod | Policy.Read.All, Policy.ReadWrite.AuthenticationMethod |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Authentication Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
GET /policies/authenticationMethodsPolicy/authenticationMethodConfigurations/verifiableCredentials
```

## Optional query parameters

None.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [verifiableCredentialsAuthenticationMethodConfiguration](resources/verifiablecredentialsauthenticationmethodconfiguration) object in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/policies/authenticationMethodsPolicy/authenticationMethodConfigurations/verifiableCredentials
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.verifiableCredentialsAuthenticationMethodConfiguration",
  "id": "VerifiableCredentials",
  "state": "enabled",
  "identityVerificationEventsConfiguration": {
    "isEnabled": false
  },
  "excludeTargets": [],
  "includeTargets": [
    {
      "targetType": "group",
      "id": "4a55b41d-de69-4665-a689-a4721d757266",
      "verifiedIdProfiles": [
        "47c34124-8c18-49d7-b020-cd6ed91b3154"
      ]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/verifiablecredentialsauthenticationmethodconfiguration-get?view=graph-rest-1.0&accept=text/markdown)
