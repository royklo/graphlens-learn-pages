---
ms.date: 2026-01-27T00:00:00.0000000Z
updated_at: 2026-03-21T00:39:00.0000000Z
git_commit_id: ac8623553c5627e7bdf1daa25d1173d60fd64d81
---

# Update qrCodePinAuthenticationMethodConfiguration - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of a [qrCodePinAuthenticationMethodConfiguration](resources/qrcodepinauthenticationmethodconfiguration) object, which represents the QR code PIN authentication method policy for the Microsoft Entra tenant.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.ReadWrite.AuthenticationMethod | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.ReadWrite.AuthenticationMethod | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Authentication Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /policies/authenticationMethodsPolicy/authenticationMethodConfigurations/qrCodePin
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [qrCodePinAuthenticationMethodConfiguration](resources/qrcodepinauthenticationmethodconfiguration) object with the values of properties that should be updated.

| Property | Type | Description |
| --- | --- | --- |
| excludeTargets | [excludeTarget](resources/excludetarget) collection | Groups of users that are excluded from the policy. |
| pinLength | Int32 | The required length of the PIN. The minimum is 8 digits and maximum is 20 digits. |
| standardQRCodeLifetimeInDays | Int32 | The default lifetime of standard QR codes in days. The minimum is 1 day and maximum is 395 days. The default is 365 days. |
| state | authenticationMethodState | The state of the policy. The possible values are: `enabled`, `disabled`. |

> 
> **Note:** The `@odata.type` property with a value of `#microsoft.graph.qrCodePinAuthenticationMethodConfiguration` must be included in the body.

## Response

If successful, this method returns a `200 OK` response code and an updated [qrCodePinAuthenticationMethodConfiguration](resources/qrcodepinauthenticationmethodconfiguration) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authenticationMethodsPolicy/authenticationMethodConfigurations/qrCodePin
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.qrCodePinAuthenticationMethodConfiguration",
  "state": "enabled",
  "standardQRCodeLifetimeInDays": 180,
  "pinLength": 10
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.qrCodePinAuthenticationMethodConfiguration",
  "id": "qrCodePin",
  "state": "enabled",
  "standardQRCodeLifetimeInDays": 180,
  "pinLength": 10,
  "excludeTargets": []
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/qrcodepinauthenticationmethodconfiguration-update?view=graph-rest-beta&accept=text/markdown)
