---
ms.date: 2024-11-05T00:00:00.0000000Z
updated_at: 2026-05-06T00:32:00.0000000Z
git_commit_id: 58d3bab42fdabf6c7e611b7e26f4ed2f872cb5c8
---

# Update authenticationEventListener - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of an [authenticationEventListener](resources/authenticationeventlistener) object. You must specify the **@odata.type** property and the value of the [authenticationEventListener](resources/authenticationeventlistener) object type to update. The following derived types are currently supported.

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
| authenticationEventsFlowId | String | The identifier of the authentication events flow. Optional. |
| conditions | [authenticationConditions](resources/authenticationconditions) | The conditions on which this authenticationEventListener should trigger. Optional. |
| displayName | String | The display name of the authentication event listener policy. Optional. |
| handler | [onAttributeCollectionHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be updated for the **onAttributeCollectionListener** listener type. |
| handler | [onAuthenticationMethodLoadStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be updated for the **onAuthenticationMethodLoadStartListener** listener type. |
| handler | [onInteractiveAuthFlowStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be updated for the **onInteractiveAuthFlowStartListener** listener type. |
| handler | [onTokenIssuanceStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be updated for the **onTokenIssuanceStartListener** listener type. |
| handler | [onUserCreateStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be updated for the **onUserCreateStartListener** listener type. |
| handler | [onAttributeCollectionStartHandler](resources/onattributecollectionstarthandler) | The handler to invoke when conditions are met. Can be updated for the **onAttributeCollectionStartListener** listener type. |
| handler | [onAttributeCollectionSubmitHandler](resources/onattributecollectionsubmithandler) | The handler to invoke when conditions are met. Can be updated for the **onAttributeCollectionSubmitListener** listener type. |
| handler | [onPhoneMethodLoadStartHandler](resources/onphonemethodloadstarthandler) | The handler to invoke when conditions are met. Can be updated for the **onPhoneMethodStartListener** type. |
| handler | [onPasswordSubmitHandler](resources/onpasswordsubmithandler) | The handler to invoke when conditions are met. Can be updated for the **onPasswordSubmitListener** type. |
| handler | [onFraudProtectionLoadStartHandler](resources/onfraudprotectionloadstarthandler) | The handler to invoke when conditions are met. Can be updated for the **onFraudProtectionLoadStartListener** type. |
| handler | [onVerifiedIdClaimValidationCustomExtensionHandler](resources/onverifiedidclaimvalidationcustomextensionhandler) | The handler to invoke when conditions are met. Can be updated for the **onVerifiedIdClaimValidationListener** type. |
| priority | Int32 | The priority of this handler. Between 0 (lower priority) and 1000 (higher priority). Required. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Example 1: Update an authentication event listener's trigger conditions or priority

#### Request

The following example shows a request to update an authentication event listener's trigger conditions or priority.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/authenticationEventListeners/990d94e5-cc8f-4c4b-97b4-27e2678aac28
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.onTokenIssuanceStartListener",
    "conditions": {
        "applications": {
            "includeAllApplications": false
        }
    },
    "priority": 500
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
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners/0313cc37-d421-421d-857b-87804d61e33e/conditions/applications/includeApplications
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners('0313cc37-d421-421d-857b-87804d61e33e')/conditions/applications/includeApplications/$entity",
    "appId": "63856651-13d9-4784-9abf-20758d509e19"
}
```

### Example 3: Update an onVerifiedIdClaimValidationListener object

#### Request

The following example shows a request to update an onVerifiedIdClaimValidationListener object.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/authenticationEventListeners/6a7455ef-0906-bbc3-f902-0f9ab8903082
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.onVerifiedIdClaimValidationListener",
    "displayName": "Verified ID Claim Validation Listener (updated)",
    "handler": {
        "@odata.type": "#microsoft.graph.onVerifiedIdClaimValidationCustomExtensionHandler",
        "configuration": {
            "@odata.type": "#microsoft.graph.customExtensionOverwriteConfiguration",
            "clientConfiguration": {
                "@odata.type": "#microsoft.graph.customExtensionClientConfiguration",
                "maximumRetries": 1,
                "timeoutInMilliseconds": 2000
            },
            "behaviorOnError": {
                "@odata.type": "#microsoft.graph.customExtensionBehaviorOnError"
            }
        }
    }
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/authenticationeventlistener-update?view=graph-rest-1.0&accept=text/markdown)
