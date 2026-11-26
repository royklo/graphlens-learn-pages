---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-09-04T23:33:00.0000000Z
git_commit_id: 92c5ee5cc87d8a1814a37a5bbbc58752f4255067
---

# servicePrincipal: addKey - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Adds a key credential to a [servicePrincipal](resources/serviceprincipal). This method along with [removeKey](serviceprincipal-removekey) can be used by a servicePrincipal to automate rolling its expiring keys.

Note

[Create servicePrincipal](serviceprincipal-post-serviceprincipals) and [Update servicePrincipal](serviceprincipal-update) operations can continue to be used to add and update key credentials for any servicePrincipal with or without a user's context.

As part of the request validation for this method, a proof of possession of an existing key is verified before the action can be performed.

ServicePrincipals that don't have any existing valid certificates (i.e.: no certificates have been added yet, or all certificates have expired), won't be able to use this service action. [Update servicePrincipal](serviceprincipal-update) can be used to perform an update instead.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Application.ReadWrite.All | Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Application.ReadWrite.OwnedBy | Application.ReadWrite.All, Directory.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- A non-admin member user with default user permissions - for applications they own
- Application Developer - for applications they own
- Cloud Application Administrator
- Application Administrator

## HTTP request

You can address the service principal using either its **id** or **appId**. **id** and **appId** are referred to as the **Object ID** and **Application (Client) ID**, respectively, in app registrations in the Microsoft Entra admin center.

```http
POST /serviceprincipals/{id}/addKey
POST /servicePrincipals(appId='{appId}')/addKey
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, provide the following required properties.

| Property | Type | Description |
| --- | --- | --- |
| keyCredential | [keyCredential](resources/keycredential) | The new servicePrincipal key credential to add. The **type**, **usage** and **key** are required properties for this usage. Supported key types are:<br>- `AsymmetricX509Cert`: The usage must be `Verify`.<br>- `X509CertAndPassword`: The usage must be `Sign` |
| passwordCredential | [passwordCredential](resources/passwordcredential) | Only **secretText** is required to be set which should contain the password for the key. This property is required only for keys of type `X509CertAndPassword`. Set it to `null` otherwise. |
| proof | String | A self-signed JWT token used as a proof of possession of the existing keys. This JWT token must be signed with a private key that corresponds to one of the existing valid certificates associated with the **servicePrincipal**. The token should contain the following claims:<br>- **aud**: Audience needs to be `00000002-0000-0000-c000-000000000000`.<br>- **iss**: Issuer needs to be the ID of the **servicePrincipal** that initiates the request.<br>- **nbf**: Not before time.<br>- **exp**: Expiration time should be the value of **nbf** + 10 minutes.<br><br>For steps to generate this proof of possession token, see [Generating proof of possession tokens for rolling keys](/en-us/graph/application-rollkey-prooftoken). |

## Response

If successful, this method returns a `200 OK` response code and a new [keyCredential](resources/keycredential) object in the response body.

## Examples

### Example 1: Adding a new key credential to a servicePrincipal

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/servicePrincipals/{id}/addKey
Content-type: application/json

{
    "keyCredential": {
        "type": "AsymmetricX509Cert",
        "usage": "Verify",
        "key": "MIIDYDCCAki..."
    },
    "passwordCredential": null,
    "proof":"eyJ0eXAiOiJ..."
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#microsoft.graph.keyCredential"
}
```

### Example 2: Adding a key credential and an associated password for the key

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/servicePrincipals/{id}/addKey
Content-type: application/json

{
    "keyCredential": {
        "type": "X509CertAndPassword",
        "usage": "Sign",
        "key": "MIIDYDCCAki..."
    },
    "passwordCredential": {
        "secretText": "MKTr0w1..."
    },
    "proof":"eyJ0eXAiOiJ..."
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#microsoft.graph.keyCredential"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/serviceprincipal-addkey?view=graph-rest-beta&accept=text/markdown)
