---
ms.date: 2025-10-23T00:00:00.0000000Z
updated_at: 2026-05-01T00:34:00.0000000Z
git_commit_id: cc269ec1b01bc00c00c2a0949aa0cdda6a9838ed
---

# Update authenticationEventListener - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of an [authenticationEventListener](resources/authenticationeventlistener) object. You must specify the **@odata.type** property and the value of the [authenticationEventListener](resources/authenticationeventlistener) object type to update. The following derived types are currently supported.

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
| Delegated (work or school account) | EventListener.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EventListener.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Authentication Extensibility Administrator
- Application Administrator

## HTTP request

```http
PATCH /identity/authenticationEventListeners/{authenticationEventListenerId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

You must specify the **@odata.type** property and the value of the [authenticationEventListener](resources/authenticationeventlistener) object type to update. For example, `"@odata.type": "#microsoft.graph.onTokenIssuanceStartListener"`.

| Property | Type | Description |
| --- | --- | --- |
| conditions | [authenticationConditions](resources/authenticationconditions) | The conditions on which this authenticationEventListener should trigger. Optional. |
| displayName | String | The display name of the authentication event listener policy. Optional. |
| handler | [onTokenIssuanceStartHandler](resources/ontokenissuancestarthandler) or [onFraudProtectionLoadStartHandler](resources/onfraudprotectionloadstarthandler) or [onPasswordSubmitHandler](resources/onpasswordsubmithandler) | The handler to invoke when conditions are met. For **onTokenIssuanceStartListener**, set to [onTokenIssuanceStartHandler](resources/ontokenissuancestarthandler). For **onFraudProtectionLoadStartListener**, set to [onFraudProtectionLoadStartHandler](resources/onfraudprotectionloadstarthandler). For **onPasswordSubmitListener**, set to [onPasswordSubmitHandler](resources/onpasswordsubmithandler). |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Example 1: Update an authentication event listener's trigger conditions

#### Request

The following example shows a request to update an authentication event listener's trigger conditions.

# [HTTP](#tab/http)
```msgraph
PATCH https://graph.microsoft.com/v1.0/identity/authenticationEventListeners/990d94e5-cc8f-4c4b-97b4-27e2678aac28
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.onTokenIssuanceStartListener",
    "conditions": {
        "applications": {
            "includeApplications": [
                {
                    "appId": "a13d0fc1-04ab-4ede-b215-63de0174cbb4"
                }
            ]
        }
    },
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Add an application to an authentication event listener's trigger conditions

#### Request

The following example shows a request to add an application to an authentication event listener's trigger conditions.

# [HTTP](#tab/http)
```msgraph
POST https://graph.microsoft.com/v1.0/identity/authenticationEventListeners/0313cc37-d421-421d-857b-87804d61e33e/conditions/applications/includeApplications
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.authenticationConditionApplication",
    "appId": "63856651-13d9-4784-9abf-20758d509e19"
}
```

---

#### Response

The following example shows the response to a request to add an application to an authentication event listener's trigger conditions:

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#identity/authenticationEventListeners('0313cc37-d421-421d-857b-87804d61e33e')/conditions/applications/includeApplications/$entity",
    "appId": "63856651-13d9-4784-9abf-20758d509e19"
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/authenticationeventlistener-update?view=graph-rest-beta&accept=text/markdown)
