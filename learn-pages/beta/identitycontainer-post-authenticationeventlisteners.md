---
ms.date: 2024-10-16T00:00:00.0000000Z
updated_at: 2026-05-06T00:32:00.0000000Z
git_commit_id: 58d3bab42fdabf6c7e611b7e26f4ed2f872cb5c8
---

# Create authenticationEventListener - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [authenticationEventListener](resources/authenticationeventlistener) object. You can create one of the following subtypes that are derived from **authenticationEventListener**.

- [onTokenIssuanceStartListener resource type](resources/ontokenissuancestartlistener)
- [onInteractiveAuthFlowStartListener resource type](resources/oninteractiveauthflowstartlistener)
- [onAuthenticationMethodLoadStartListener resource type](resources/onauthenticationmethodloadstartlistener)
- [onAttributeCollectionListener resource type](resources/onattributecollectionlistener)
- [onUserCreateStartListener resource type](resources/onusercreatestartlistener)
- [onAttributeCollectionStartListener](resources/onattributecollectionstartlistener)
- [onAttributeCollectionSubmitListener](resources/onattributecollectionsubmitlistener)
- [onPhoneMethodLoadStartListener](resources/onphonemethodloadstartlistener)
- [onEmailOtpSendListener](resources/onemailotpsendlistener)
- [onPasswordSubmitListener](resources/onpasswordsubmitlistener)
- [onFraudProtectionLoadStartListener](resources/onfraudprotectionloadstartlistener) resource type
- [onVerifiedIdClaimValidationListener](resources/onverifiedidclaimvalidationlistener) resource type

Note

You can have a maximum of 250 event listeners.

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
POST /identity/authenticationEventListeners
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [authenticationEventListener](resources/authenticationeventlistener) object.

You can specify the following properties when creating an **authenticationEventListener**. You must specify the **@odata.type** property to specify the type of authenticationEventListener to create; for example, `@odata.type": "microsoft.graph.onTokenIssuanceStartListener"`.

| Property | Type | Description |
| --- | --- | --- |
| authenticationEventsFlowId | String | The identifier of the authentication events flow. Optional. |
| conditions | [authenticationConditions](resources/authenticationconditions) | The conditions on which this authenticationEventListener should trigger. Optional. |
| displayName | String | The display name of the authentication event listener policy. Optional. |
| handler | [onAttributeCollectionHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be set for the **onAttributeCollectionListener** listener type. |
| handler | [onAttributeCollectionStartListener](resources/onattributecollectionstartlistener) | The handler to invoke when conditions are met. Can be set for the **onAttributeCollectionStartListener** listener type. |
| handler | [onAttributeCollectionSubmitListener](resources/onattributecollectionsubmitlistener) | The handler to invoke when conditions are met. Can be set for the **onAttributeCollectionSubmitListener** listener type. |
| handler | [onAuthenticationMethodLoadStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be set for the **onAuthenticationMethodLoadStartListener** listener type. |
| handler | [onInteractiveAuthFlowStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be set for the **onInteractiveAuthFlowStartListener** listener type. |
| handler | [onTokenIssuanceStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be set for the **onTokenIssuanceStartListener** listener type. |
| handler | [onUserCreateStartHandler](resources/ontokenissuancestarthandler) | The handler to invoke when conditions are met. Can be set for the **onUserCreateStartListener** listener type. |
| handler | [onPhoneMethodLoadStartHandler](resources/onphonemethodloadstarthandler) | The handler to invoke when conditions are met. Can be set for the **onPhoneMethodLoadStartListener** listener type. |
| handler | [onPasswordSubmitHandler](resources/onpasswordsubmithandler) | The handler to invoke when conditions are met. Can be set for the **onPasswordSubmitListener** listener type. |
| handler | [onFraudProtectionLoadStartHandler](resources/onfraudprotectionloadstarthandler) | The handler to invoke when conditions are met. Can be updated for the **onFraudProtectionLoadStartListener** type. |
| handler | [onVerifiedIdClaimValidationCustomExtensionHandler](resources/onverifiedidclaimvalidationcustomextensionhandler) | The handler to invoke when conditions are met. Can be set for the **onVerifiedIdClaimValidationListener** listener type. |
| priority | Int32 | The priority of this handler. Between 0 (lower priority) and 1000 (higher priority). Required. |

## Response

If successful, this method returns a `201 Created` response code and an [authenticationEventListener](resources/authenticationeventlistener) object in the response body. The **@odata.type** property specifies the type of the created object.

## Examples

### Example 1: Create an onTokenIssuanceStartListener object

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json
Content-length: 312

{
    "@odata.type": "#microsoft.graph.onTokenIssuanceStartListener",
    "conditions": {
        "applications": {
            "includeAllApplications": false,
            "includeApplications": [
                {
                    "appId": "0001111-aaaa-2222-bbbb-3333cccc4444"
                }
            ]
        }
    },
    "priority": 500,
    "handler": {
        "@odata.type": "#microsoft.graph.onTokenIssuanceStartCustomExtensionHandler",
        "customExtension": {
            "id": "6fc5012e-7665-43d6-9708-4370863f4e6e"
        }
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity",
    "@odata.type": "#microsoft.graph.onTokenIssuanceStartListener",
    "id": "990d94e5-cc8f-4c4b-97b4-27e2678aac28",
    "priority": 500,
    "authenticationEventsFlowId": null,
    "conditions": {
        "applications": {
            "includeAllApplications": false,
            "includeApplications": [
                {
                    "appId": "0001111-aaaa-2222-bbbb-3333cccc4444"
                }
            ]
        }
    },
    "handler": {
        "@odata.type": "#microsoft.graph.onTokenIssuanceStartCustomExtensionHandler",
        "customExtension": {
            "id": "6fc5012e-7665-43d6-9708-4370863f4e6e"
        }
    }
}
```

### Example 2: Create an onAttributeCollectionStartListener object

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.onAttributeCollectionStartListener",
    "priority": 500,
    "conditions": {
        "applications": {
            "includeAllApplications": false,
            "includeApplications": [
                {
                    "appId": "0001111-aaaa-2222-bbbb-3333cccc4444"
                }
            ]
        }
    },
    "handler": {
        "@odata.type": "#microsoft.graph.onAttributeCollectionStartCustomExtensionHandler",
        "customExtension": {
            "id": "2d9c3e8d-88a9-444e-8c4c-f0c6c4fe1c02"
        }
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity",
    "@odata.type": "#microsoft.graph.onAttributeCollectionStartListener",
    "id": "1b025b34-6547-4714-b948-43f79b70c429",
    "priority": 500,
    "authenticationEventsFlowId": null,
    "conditions": {
        "applications": {
            "includeAllApplications": false
        }
    },
    "handler": {
        "@odata.type": "#microsoft.graph.onAttributeCollectionStartCustomExtensionHandler",
        "configuration": null
    }
}
```

### Example 3: Create an onAttributeCollectionSubmitListener object

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.onAttributeCollectionSubmitListener",
    "priority": 500,
    "conditions": {
        "applications": {
            "includeAllApplications": false,
            "includeApplications": [
                {
                    "appId": "0001111-aaaa-2222-bbbb-3333cccc4444"
                }
            ]
        }
    },
    "handler": {
        "@odata.type": "#microsoft.graph.onAttributeCollectionSubmitCustomExtensionHandler",
        "customExtension": {
            "id": "66867d1f-7824-4f38-aad1-75da1ad09ee2"
        }
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity",
    "@odata.type": "#microsoft.graph.onAttributeCollectionSubmitListener",
    "id": "2066575e-fc31-4ac7-b07c-81b85f074441",
    "priority": 500,
    "authenticationEventsFlowId": null,
    "conditions": {
        "applications": {
            "includeAllApplications": false
        }
    },
    "handler": {
        "@odata.type": "#microsoft.graph.onAttributeCollectionSubmitCustomExtensionHandler",
        "configuration": null
    }
}
```

### Example 3: Activate telecom for select regions

#### Request

The following example shows a request that activates telecom in region codes 222 and 998.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json

{  
    "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartListener",  
    "conditions": {  
        "applications": {  
            "includeApplications": [  
                "3dfff01b-0afb-4a07-967f-d1ccbd81102a"  
            ]  
        }  
    },  
    "priority": 500,  
    "handler": {  
        "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartExternalUsersAuthHandler", 
        "smsOptions": { 
            "includeAdditionalRegions": [222, 998], 
            "excludeRegions": [] 
        }
    }
} 
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{ 
    "@odata.context": "https://microsoft.graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity", 
    "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartListener", 
    "id": "2be3336b-e3b4-44f3-9128-b6fd9ad39bb8", 
    "conditions": {  
        "applications": { 
            "includeApplications": [  
                "3dfff01b-0afb-4a07-967f-d1ccbd81102a"  
            ] 
        }   
    },   
    "handler": {   
        "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartExternalUsersAuthHandler ",  
        "smsOptions": { 
            "includeAdditionalRegions": [222, 998], 
            "excludeRegions": [] 
        }, 
    }
} 
```

### Example 4: Deactivate telecom in select regions

#### Request

The following example shows a request that deactivates telecom in region codes 1001, 99, and 777.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json
  
{  
    "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartListener",  
    "conditions": {  
        "applications": {  
            "includeApplications": [  
                "3dfff01b-0afb-4a07-967f-d1ccbd81102a"  
            ]  
        }  
    },  
    "priority": 500,  
    "handler": {  
        "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartExternalUsersAuthHandler",
        "smsOptions": { 
            "includeAdditionalRegions": [], 
            "excludeRegions": [1001, 99, 777] 
        }
    } 
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{ 
    "@odata.context": "https://microsoft.graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity", 
    "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartListener", 
    "id": "2be3336b-e3b4-44f3-9128-b6fd9ad39bb8", 
    "conditions": {  
        "applications": { 
            "includeApplications": [  
                "3dfff01b-0afb-4a07-967f-d1ccbd81102a"  
            ] 
        }   
    },   
    "handler": {  
        "@odata.type": "#microsoft.graph.onPhoneMethodLoadStartExternalUsersAuthHandler",
        "smsOptions": { 
            "includeAdditionalRegions": [], 
            "excludeRegions": [1001, 99, 777] 
        }
    }
}
```

### Example 5: Enable Fraud Protection during sign-up with Arkose Labs

#### Request

The following example shows a request that enables fraud protection during sign-up using Arkose Labs.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json

{   
  "@odata.type": "#microsoft.graph.onFraudProtectionLoadStartListener", 
  "conditions": { 
    "applications": { 
      "includeApplications": [ 
        { 
          "appId": "0001111-aaaa-2222-bbbb-3333cccc4444" 
        } 
      ] 
    } 
  }, 
  "handler": { 
    "@odata.type": 
"#microsoft.graph.onFraudProtectionLoadStartExternalUsersAuthHandler", 
    "signUp": { 
      "@odata.type": "#microsoft.graph.fraudProtectionProviderConfiguration", 
      "fraudProtectionProvider": { 
        "@odata.type": "#microsoft.graph.arkoseFraudProtectionProvider", 
        "id": "6fedd01b-0afb-4a07-967f-d1ccbd81102b" 
      } 
    } 
  } 
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity",
  "@odata.type": "#microsoft.graph.onFraudProtectionLoadStartListener",
  "id": "49eb23d9-998b-47df-a462-aa12a20ae5fb",
  "conditions": {
    "applications": {
      "includeApplications": [
        {
          "appId": "0001111-aaaa-2222-bbbb-3333cccc4444"
        }
      ]
    }
  },
  "handler": {
    "@odata.type": "#microsoft.graph.onFraudProtectionLoadStartExternalUsersAuthHandler",
    "signUp": {
      "fraudProtectionProvider": {
        "@odata.type": "#microsoft.graph.arkoseFraudProtectionProvider",
        "id": "fabe5100-cc02-46c1-bd0e-ce885fe367fd"
      }
    }
  }
}
```

### Example 6: Enable Fraud Protection during sign-up with HUMAN Security

#### Request

The following example shows a request that enables fraud protection during sign-up using HUMAN Security.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json

{   
  "@odata.type": "#microsoft.graph.onFraudProtectionLoadStartListener", 
  "conditions": { 
    "applications": { 
      "includeApplications": [ 
        { 
          "appId": "0001111-aaaa-2222-bbbb-3333cccc4444" 
        } 
      ] 
    } 
  }, 
  "handler": { 
    "@odata.type": 
"#microsoft.graph.onFraudProtectionLoadStartExternalUsersAuthHandler", 
    "signUp": { 
      "@odata.type": "#microsoft.graph.fraudProtectionProviderConfiguration", 
      "fraudProtectionProvider": { 
        "@odata.type": "#microsoft.graph.humanSecurityFraudProtectionProvider", 
        "id": "fabe5100-cc02-46c1-bd0e-ce885fe367fd" 
      } 
    } 
  } 
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity",
  "@odata.type": "#microsoft.graph.onFraudProtectionLoadStartListener",
  "id": "49eb23d9-998b-47df-a462-aa12a20ae5fb",
  "conditions": {
    "applications": {
      "includeApplications": [
        {
          "appId": "0001111-aaaa-2222-bbbb-3333cccc4444"
        }
      ]
    }
  },
  "handler": {
    "@odata.type": "#microsoft.graph.onFraudProtectionLoadStartExternalUsersAuthHandler",
    "signUp": {
      "isContinueOnProviderErrorEnabled": false,
      "fraudProtectionProvider": {
        "@odata.type": "#microsoft.graph.humanSecurityFraudProtectionProvider",
        "id": "fabe5100-cc02-46c1-bd0e-ce885fe367fd"
      }
    }
  }
}
```

### Example 7: Create an onVerifiedIdClaimValidationListener object

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/authenticationEventListeners
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.onVerifiedIdClaimValidationListener",
    "displayName": "Verified ID Claim Validation Listener",
    "priority": 500,
    "conditions": {
        "applications": {
            "includeAllApplications": false,
            "includeApplications": [
                {
                    "appId": "63856651-13d9-4784-9abf-20758d509e19"
                }
            ]
        }
    },
    "authenticationEventsFlowId": "5a8e8f57-82b2-4cbf-b145-3e6e0c154897",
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
        },
        "customExtension": {
            "id": "6a0a3429-be77-0aed-951e-1c8aed62bf8a"
        }
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/authenticationEventListeners/$entity",
    "@odata.type": "#microsoft.graph.onVerifiedIdClaimValidationListener",
    "id": "6a7455ef-0906-bbc3-f902-0f9ab8903082",
    "displayName": "Verified ID Claim Validation Listener",
    "priority": 500,
    "conditions": {
        "applications": {
            "includeAllApplications": false,
            "includeApplications": [
                {
                    "appId": "63856651-13d9-4784-9abf-20758d509e19"
                }
            ]
        }
    },
    "authenticationEventsFlowId": "5a8e8f57-82b2-4cbf-b145-3e6e0c154897",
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
        },
        "customExtension": {
            "id": "6a0a3429-be77-0aed-951e-1c8aed62bf8a"
        }
    }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identitycontainer-post-authenticationeventlisteners?view=graph-rest-1.0&accept=text/markdown)
