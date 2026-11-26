---
ms.date: 2025-10-23T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# Get authenticationEventListener - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Read the properties and relationships of an [authenticationEventListener](resources/authenticationeventlistener) object. The **@odata.type** property in the response object indicates the type of the authenticationEventListener object. The following derived types are currently supported.

- [onTokenIssuanceStartListener resource type](resources/ontokenissuancestartlistener) resource type
- [onInteractiveAuthFlowStartListener resource type](resources/oninteractiveauthflowstartlistener) resource type
- [onAuthenticationMethodLoadStartListener resource type](resources/onauthenticationmethodloadstartlistener) resource type
- [onAttributeCollectionListener resource type](resources/onattributecollectionlistener) resource type
- [onUserCreateStartListener resource type](resources/onusercreatestartlistener) resource type
- [onAttributeCollectionStartListener](resources/onattributecollectionstartlistener) resource type
- [onAttributeCollectionSubmitListener](resources/onattributecollectionsubmitlistener) resource type
- [onEmailOtpSendListener](resources/onemailotpsendlistener) resource type
- [onFraudProtectionLoadStartListener](resources/onfraudprotectionloadstartlistener) resource type
- [onPasswordSubmitListener](resources/onpasswordsubmitlistener) resource type
- [onVerifiedIdClaimValidationListener](resources/onverifiedidclaimvalidationlistener) resource type

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EventListener.Read.All | EventListener.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EventListener.Read.All | EventListener.ReadWrite.All |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Authentication Extensibility Administrator
- Application Administrator

## HTTP request

```http
GET /identity/authenticationEventListeners/{authenticationEventListenerId}
```

## Optional query parameters

This method doesn't support OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and an [authenticationEventListener](resources/authenticationeventlistener) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/v1.0/identity/authenticationEventListeners/6fc5012e-7665-43d6-9708-4370863f4e6e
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
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#identity/authenticationEventListeners/$entity",
    "@odata.type": "#microsoft.graph.onTokenIssuanceStartListener",
    "id": "6fc5012e-7665-43d6-9708-4370863f4e6e",
    "displayName": "Token Issuance listener policy",
    "conditions": {
        "applications": {
            "includeApplications@odata.context": "https://graph.microsoft.com/v1.0/$metadata#identity/authenticationEventListeners('6fc5012e-7665-43d6-9708-4370863f4e6e')/microsoft.graph.onTokenIssuanceStartListener/conditions/applications/includeApplications",
            "includeApplications": [
                {
                    "appId": "77552a27-2fbf-4fb0-873e-af165ec071d5"
                }
            ]
        }
    }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/authenticationeventlistener-get?view=graph-rest-beta&accept=text/markdown)
