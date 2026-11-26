---
ms.date: 2024-10-16T00:00:00.0000000Z
updated_at: 2026-05-01T00:34:00.0000000Z
git_commit_id: cc269ec1b01bc00c00c2a0949aa0cdda6a9838ed
---

# Delete authenticationEventListener - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete an [authenticationEventListener](resources/authenticationeventlistener) object. The following derived types are currently supported.

- [onTokenIssuanceStartListener resource type](resources/ontokenissuancestartlistener) resource type
- [onInteractiveAuthFlowStartListener resource type](resources/oninteractiveauthflowstartlistener) resource type
- [onAuthenticationMethodLoadStartListener resource type](resources/onauthenticationmethodloadstartlistener) resource type
- [onAttributeCollectionListener resource type](resources/onattributecollectionlistener) resource type
- [onUserCreateStartListener resource type](resources/onusercreatestartlistener) resource type
- [onAttributeCollectionStartListener](resources/onattributecollectionstartlistener) resource type
- [onAttributeCollectionSubmitListener](resources/onattributecollectionsubmitlistener) resource type
- [onPhoneMethodLoadStartListener](resources/onphonemethodloadstartlistener) resource type
- [onEmailOtpSendListener](resources/onemailotpsendlistener) resource type
- [onPasswordSubmitListener](resources/onpasswordsubmitlistener) resource type
- [onFraudProtectionLoadStartListener](resources/onfraudprotectionloadstartlistener) resource type
- [onVerifiedIdClaimValidationListener](resources/onverifiedidclaimvalidationlistener) resource type

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EventListener.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EventListener.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Authentication Extensibility Administrator
- Application Administrator

## HTTP request

```http
DELETE /identity/authenticationEventListeners/{authenticationEventListenerId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/identity/authenticationEventListeners/c7a1f2c5-3d36-4b3f-b75c-143af30a5246
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/authenticationeventlistener-delete?view=graph-rest-1.0&accept=text/markdown)
