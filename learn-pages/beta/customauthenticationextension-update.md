---
ms.date: 2024-12-10T00:00:00.0000000Z
updated_at: 2026-05-06T00:32:00.0000000Z
git_commit_id: 58d3bab42fdabf6c7e611b7e26f4ed2f872cb5c8
---

# Update customAuthenticationExtension - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [customAuthenticationExtension](resources/customauthenticationextension) object. The following derived types are currently supported.

- [onTokenIssuanceStartCustomExtension](resources/ontokenissuancestartcustomextension) resource type.
- [onAttributeCollectionStartCustomExtension](resources/onattributecollectionstartcustomextension) resource type.
- [onAttributeCollectionSubmitCustomExtension](resources/onattributecollectionsubmitcustomextension) resource type.
- [onOtpSendCustomExtension](resources/onotpsendcustomextension) resource type.
- [onPasswordSubmitCustomExtension](resources/onpasswordsubmitcustomextension) resource type.
- [onVerifiedIdClaimValidationCustomExtension](resources/onverifiedidclaimvalidationcustomextension) resource type.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CustomAuthenticationExtension.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CustomAuthenticationExtension.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Authentication Extensibility Administrator
- Application Administrator

## HTTP request

```http
PATCH /identity/customAuthenticationExtensions/{customAuthenticationExtensionId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

You must specify the `@odata.type` property when updating a [customAuthenticationExtension](resources/customauthenticationextension) object. For example, to update an [onTokenIssuanceStartCustomExtension](resources/ontokenissuancestartcustomextension) object type, set the `@odata.type` property to `#microsoft.graph.onTokenIssuanceStartCustomExtension`.

| Property | Type | Description |
| --- | --- | --- |
| authenticationConfiguration | [customExtensionAuthenticationConfiguration](resources/customextensionauthenticationconfiguration) | The authentication configuration for this custom extension. Inherited from [customCalloutExtension](resources/customcalloutextension). Optional. |
| description | String | Description for the custom extension. Inherited from [customCalloutExtension](resources/customcalloutextension). Optional. |
| displayName | String | Display name for the custom extension. Inherited from [customCalloutExtension](resources/customcalloutextension). Optional. |
| handler | [onAttributeCollectionStartCustomExtensionHandler](resources/onattributecollectionstartcustomextensionhandler) | The handler to invoke when conditions are met. Can be updated for the **onAttributeCollectionStartCustomExtensionListener** listener type. |
| handler | [onAttributeCollectionSubmitCustomExtensionHandler](resources/onattributecollectionsubmitcustomextensionhandler) | The handler to invoke when conditions are met. Can be updated for the **onAttributeCollectionSubmitCustomExtensionListener** listener type. |
| handler | [onOtpSendCustomExtensionHandler](resources/onotpsendcustomextensionhandler) | The handler to invoke when conditions are met. Can be updated for the **onOtpSendCustomExtensionListener** listener type. |
| handler | [onTokenIssuanceStartCustomExtensionHandler](resources/ontokenissuancestartcustomextensionhandler) | The handler to invoke when conditions are met. Can be updated for the **onTokenIssuanceStartCustomExtensionListener** listener type. |
| endpointConfiguration | [customExtensionEndpointConfiguration](resources/customextensionendpointconfiguration) | Configuration for the API endpoint that the custom extension will call. Inherited from [customCalloutExtension](resources/customcalloutextension). Optional. |
| behaviorOnError | [customExtensionBehaviorOnError](resources/customextensionbehavioronerror) | Let to configure behavior if the call to custom authentication extension returns error. Optional. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Example 1: Update an onTokenIssuanceStartCustomExtension object

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH hhttps://graph.microsoft.com/beta/identity/customAuthenticationExtensions/6fc5012e-7665-43d6-9708-4370863f4e6e
Content-Type: application/json
Content-length: 468

{
    "@odata.type": "#microsoft.graph.onTokenIssuanceStartCustomExtension",
    "displayName": "onTokenIssuanceStartCustomExtension",
    "description": "Fetch additional claims from custom user store",
    "endpointConfiguration": {
        "@odata.type": "#microsoft.graph.httpRequestEndpoint",
        "targetUrl": "https://authenticationeventsAPI.contoso.com"
    },
    "authenticationConfiguration": {
        "@odata.type": "#microsoft.graph.azureAdTokenAuthentication",
        "resourceId": "api://authenticationeventsAPI.contoso.com/a13d0fc1-04ab-4ede-b215-63de0174cbb4"
    },
    "claimsForTokenConfiguration": [
        {
            "claimIdInApiResponse": "DateOfBirth"
        },
        {
            "claimIdInApiResponse": "CustomRoles"
        }
    ]
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Update an onVerifiedIdClaimValidationCustomExtension object

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/customAuthenticationExtensions/6a0a3429-be77-0aed-951e-1c8aed62bf8a
Content-Type: application/json

{
    "@odata.type": "#microsoft.graph.onVerifiedIdClaimValidationCustomExtension",
    "displayName": "Verified ID Claim Validation (updated)",
    "description": "Updated description for Verified ID claim validation"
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

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/customauthenticationextension-update?view=graph-rest-1.0&accept=text/markdown)
