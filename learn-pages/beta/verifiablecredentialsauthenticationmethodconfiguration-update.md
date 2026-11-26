---
ms.date: 2025-10-10T00:00:00.0000000Z
updated_at: 2026-10-30T00:40:00.0000000Z
git_commit_id: ac5e3408b1733b2eed6cd414cf0cc9176d226d90
---

# Update verifiableCredentialsAuthenticationMethodConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [verifiableCredentialsAuthenticationMethodConfiguration](resources/verifiablecredentialsauthenticationmethodconfiguration) object.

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
PATCH /policies/authenticationMethodsPolicy/authenticationMethodConfigurations/verifiableCredentials
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| excludeTargets | [excludeTarget](resources/excludetarget) collection | Groups of users that are excluded from the policy. Inherited from [authenticationMethodConfiguration](resources/authenticationmethodconfiguration). Optional. |
| identityVerificationEventsConfiguration | [identityVerificationEventsConfiguration](resources/identityverificationeventsconfiguration) | The tenant-level configuration that controls whether identity verification events and credential provenance information are collected and exposed for Verified ID verification. Optional. |
| state | authenticationMethodState | Inherited from [authenticationMethodConfiguration](resources/authenticationmethodconfiguration). The possible values are: `enabled`, `disabled`. Optional. |

Omitting **identityVerificationEventsConfiguration** from a PATCH request leaves its existing value unchanged. If no configuration is stored, the setting defaults to disabled. When the stored configuration is `null` or has **isEnabled** set to `false`, no new identity verification events or credential provenance information are collected and requests to access retained events return `403 Forbidden` with the inner error code `IdentityVerificationEventsExposureDisabled`. Disabling the setting doesn't delete retained events. Retained events become readable again after the setting is re-enabled, subject to the retention policy.

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

```http
PATCH https://graph.microsoft.com/beta/policies/authenticationMethodsPolicy/authenticationMethodConfigurations/verifiableCredentials
Content-Type: application/json

{
  "identityVerificationEventsConfiguration": {
    "isEnabled": true
  }
}
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/verifiablecredentialsauthenticationmethodconfiguration-update?view=graph-rest-1.0&accept=text/markdown)
