---
ms.date: 2025-05-23T00:00:00.0000000Z
updated_at: 2026-11-14T00:48:00.0000000Z
git_commit_id: 1557b13c7f9a12676c8d3f4d8db8787d07033009
---

# Update application - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of an [application](resources/application) object. This API can also update an [agentIdentityBlueprint](resources/agentidentityblueprint) object when the **@odata.type** property is set to `#microsoft.graph.agentIdentityBlueprint`.

Important

Using PATCH to set [**passwordCredential**](resources/passwordcredential) is not supported. Use the [addPassword](application-addpassword) and [removePassword](application-removepassword) methods to update the password or secret for an application.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Application.ReadWrite.All | HardDeletionSetting.ReadWrite.Enable |
| Delegated (personal Microsoft account) | Application.ReadWrite.All | Not available. |
| Application | Application.ReadWrite.OwnedBy | Application.ReadWrite.All, HardDeletionSetting.ReadWrite.Enable |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- A non-admin member or guest who has default user permissions, unless [the tenant admin restricted access](/en-us/entra/fundamentals/users-default-permissions#restrict-member-users-default-permissions).
- Application Developer. This role can create apps even when the admin restricted access to members and guests. The principal with this role is assigned ownership of the app they create.
- Directory Writers. This role can update extension properties.
- Hybrid Identity Administrator. This role can update only basic properties.
- Security Administrator
- Cloud Application Administrator
- Application Administrator

In delegated scenarios using work or school accounts, the following privileges are supported for managing agent identity blueprints:

- The signed-in user is the owner, or
- The signed-in user is assigned the *Agent ID Administrator* role.

### Permissions for specific scenarios

To set **isHardDeleteProtectionEnabled** to `true`, the app requires the *HardDeletionSetting.ReadWrite.Enable* delegated or application permission. The caller must also have the *Microsoft Entra Backup Administrator* role. The standard application-management roles alone don't grant permission to enable hard deletion protection.

## HTTP request

You can address the application using either its **id** or **appId**. **id** and **appId** are referred to as the **Object ID** and **Application (Client) ID**, respectively, in app registrations in the Microsoft Entra admin center. Replace `{applicationObjectId}` with the **id** for the application object.

```http
PATCH /applications/{applicationObjectId}
PATCH /applications(appId='{appId}')
```

To update the logo, use the PUT method as follows.

```http
PUT /applications/{applicationObjectId}/logo
PUT /applications(appId='{appId}')/logo
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

The **isSingleInstance** property is immutable after creation. You can't change a blueprint between the single-instance and multi-instance topologies. An attempt to change this value returns `400 Bad Request` with the error code `Request_BadRequest`. In the request body, supply the values for relevant fields that should be updated. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values. For best performance, don't include unchanged values.

| Property | Type | Description |
| --- | --- | --- |
| api | [apiApplication](resources/apiapplication) | Specifies settings for an application that implements a web API. |
| appRoles | [appRole](resources/approle) collection | The collection of roles defined for the application. These roles can be assigned to users, groups, or service principals. Not nullable. |
| displayName | String | The display name for the application. |
| groupMembershipClaims | String | Configures the **groups** claim issued in a user or OAuth 2.0 access token that the application expects. To set this attribute, use one of the following valid string values:<br>- `None`<br>- `SecurityGroup`: For security groups and Microsoft Entra roles<br>- `All`: For security groups, distribution groups, and Microsoft Entra directory roles that the signed-in user is a member of |
| identifierUris | String collection | The URIs that identify the application within its Microsoft Entra tenant, or within a verified custom domain if the application is multitenant. For more information, see [Application Objects and Service Principal Objects](/en-us/azure/active-directory/develop/app-objects-and-service-principals). Not nullable. |
| info | [informationalUrl](resources/informationalurl) | Basic profile information of the application such as app's marketing, support, terms of service, and privacy statement URLs. The terms of service and privacy statement are surfaced to users through the user consent experience. For more information, see [Add Terms of service and privacy statement for registered Microsoft Entra apps](/en-us/azure/active-directory/develop/howto-add-terms-of-service-privacy-statement). |
| isDisabled | Boolean | Specifies whether the service principal of the app in a tenant or across tenants for multi-tenant apps can obtain new access tokens or access protected resources. When set to `true`, existing tokens remain valid until they expire based on their configured lifetimes, and the app stays visible in the Enterprise apps list but users cannot sign in.`true` if the application is deactivated (disabled); otherwise `false`. |
| isFallbackPublicClient | Boolean | Specifies the fallback application type as public client, such as an installed application running on a mobile device. The default value is `false`, which means the fallback application type is confidential client such as web app. There are certain scenarios where Microsoft Entra ID cannot determine the client application type (for example, [ROPC](https://tools.ietf.org/html/rfc6749#section-4.3) flow where it is configured without specifying a redirect URI). In those cases, Microsoft Entra ID will interpret the application type based on the value of this property. |
| isHardDeleteProtectionEnabled | Boolean | Set to `true` to enable hard deletion protection on an existing application. Once enabled, it can't be set to `false` or `null`. Protection blocks permanent deletion for seven days after soft deletion; it doesn't prevent soft deletion or restoration. |
| keyCredentials | [keyCredential](resources/keycredential) collection | The collection of key credentials associated with the application. Not nullable. |
| logo | Stream | The main logo for the application. Not nullable. Use the PUT method to update the logo. |
| nativeAuthenticationApisEnabled | String | Specifies whether the native authentication APIs are enabled so that the application can use them to provide native authentication. The possible values are: `none`, `all`, and `unknownFutureValue`. For more information, see [Native Authentication](/en-us/entra/external-id/customers/concept-native-authentication). |
| onPremisesPublishing | [onPremisesPublishing](resources/onpremisespublishing) | Represents the set of properties for configuring [Microsoft Entra application proxy](/en-us/entra/identity/app-proxy/overview-what-is-app-proxy) for an on-premises application. This property can only be set after the application has been created and cannot be updated in the same request as other application properties. |
| optionalClaims | optionalClaims | Application developers can configure optional claims in their Microsoft Entra apps to specify which claims they want in tokens sent to their application by the Microsoft security token service. For more information, see [optional claims](/en-us/azure/active-directory/develop/active-directory-optional-claims). |
| parentalControlSettings | [parentalControlSettings](resources/parentalcontrolsettings) | Specifies parental control settings for an application. |
| publicClient | [publicClientApplication](resources/publicclientapplication) | Specifies settings for installed clients such as desktop or mobile devices. |
| requiredResourceAccess | [requiredResourceAccess](resources/requiredresourceaccess) collection | Specifies the resources that the application needs to access. This property also specifies the set of delegated permissions and application roles that it needs for each of those resources. This configuration of access to the required resources drives the consent experience. No more than 50 resource services (APIs) can be configured. Beginning mid-October 2021, the total number of required permissions must not exceed 400. Not nullable. |
| samlMetadataUrl | String | The URL where the service exposes SAML metadata for federation. This property is valid only for single-tenant applications. |
| signInAudience | String | Specifies the supported account types for the application. Supported values are:<br>- `AzureADMyOrg`: Users with a Microsoft work or school account in my organization's Microsoft Entra tenant (that is, single tenant)<br>- `AzureADMultipleOrgs`: Users with a Microsoft work or school account in any organization's Microsoft Entra tenant (that is, multitenant)<br>- `AzureADandPersonalMicrosoftAccount`: Users with a personal Microsoft account, or a work or school account in any organization's Microsoft Entra tenant<br><br>The value for this property has implications on other app object properties. As a result, if you change this property, you may need to change other properties first. For more information, see [Validation differences for signInAudience](/en-us/azure/active-directory/develop/supported-accounts-validation?context=graph/context). |
| signInAudienceRestrictions | [signInAudienceRestrictionsBase](resources/signinaudiencerestrictionsbase) | Specifies restrictions on the supported account types specified in **signInAudience**. The value type determines the restrictions that can be applied:<br>- [unrestrictedAudience](resources/unrestrictedaudience): There are no additional restrictions on the supported account types allowed by **signInAudience**.<br>- [allowedTenantsAudience](resources/allowedtenantsaudience): The application can only be used in the specified Entra tenants. Only supported when **signInAudience** is `AzureADMultipleOrgs`.<br><br> Default is a value of type [unrestrictedAudience](resources/unrestrictedaudience). |
| spa | [spaApplication](resources/spaapplication) | Specifies settings for a single-page application, including sign out URLs and redirect URIs for authorization codes and access tokens. |
| tags | String collection | Custom strings that can be used to categorize and identify the application. Not nullable. |
| tokenEncryptionKeyId | String | Specifies the keyId of a public key from the keyCredentials collection. When configured, Microsoft Entra ID encrypts all the tokens it emits by using the key this property points to. The application code that receives the encrypted token must use the matching private key to decrypt the token before it can be used for the signed-in user. |
| uniqueName | String | The unique identifier that can be assigned to an application and used as an alternate key. Can be updated only if `null` and is immutable once set. |
| web | [webApplication](resources/webapplication) | Specifies settings for a web application. |
| spa | [spaApplication](resources/spaapplication) | Specifies settings for a single-page application, including sign out URLs and redirect URIs for authorization codes and access tokens. |
| windows | [windowsApplication](resources/windowsapplication) | Specifies settings for apps running Microsoft Windows and published in the Microsoft Store or Xbox games store. Includes package SID and redirect URIs for authorization codes and access tokens. |

Enabling **isHardDeleteProtectionEnabled** during application creation isn't supported. Create the application first, then enable protection with a separate PATCH request.

## Response

If successful, this method returns a `204 No Content` response code and doesn't return anything in the response body.

## Examples

### Example 1: Update the displayName for an application

#### Request

The following request shows an example.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/applications/{id}
Content-type: application/json

{
  "displayName": "New display name"
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Update the appRoles for an application

The following example updates the **appRoles** collection for an application. To keep any existing app roles, include them in the request. Any existing objects in the collection that aren't included in the request are replaced with the new objects. This object is synchronized with the corresponding property of the service principal in the tenant.

#### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/applications/fda284b5-f0ad-4763-8289-31a273fca865
Content-type: application/json

{
    "appRoles": [
        {
            "allowedMemberTypes": [
                "User",
                "Application"
            ],
            "description": "Survey.Read",
            "displayName": "Survey.Read",
            "id": "ebb7c86c-fb47-4e3f-8191-420ff1b9de4a",
            "isEnabled": false,
            "origin": "Application",
            "value": "Survey.Read"
        }
    ]
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 3: Convert a single-tenant application to limited multitenant

#### Request

The following request shows an example updating an application's **signInAudience** from single-tenant (`AzureADMyOrg`) to multitenant (`AzureADMultipleOrgs`) and at the same time setting **signInAudienceRestrictions** so that the app can only be used in two allowed tenants (and the tenant where the app is registered).

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/applications/{id}
Content-type: application/json

{
  "signInAudience": "AzureADMultipleOrgs",
  "signInAudienceRestrictions": {
    "@odata.type": "#microsoft.graph.allowedTenantsAudience",
    "isHomeTenantAllowed": true,
    "allowedTenantIds": [
      "818ce016-78c2-457c-91d7-c02c2faaa5fe",
      "c62670b0-53a1-4a38-b26c-4093cbaa510a"
    ]
  }
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 4: Convert a restricted multitenant application to be single-tenant

#### Request

The following request shows an example updating an application's **signInAudience** to single-tenant (`AzureADMyOrg`) and at the same time removing **signInAudienceRestrictions**. It's recommended to do this at the same time to avoid any period of time where the application is multitenant and is *not* limited, which the organization's policies may require.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/applications/{id}
Content-type: application/json

{
  "signInAudience": "AzureADMyOrg",
  "signInAudienceRestrictions": {
    "@odata.type": "#microsoft.graph.unrestrictedAudience"
  }
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 5: Enable hard deletion protection for an application

Once enabled, hard deletion protection can't be disabled. Use an existing application and the permissions and role described in Permissions for specific scenarios.

#### Request

```http
PATCH https://graph.microsoft.com/beta/applications/7bec5fd1-a25f-474c-a6ca-5492082c6a9b
Content-Type: application/json

{
  "isHardDeleteProtectionEnabled": true
}
```

#### Response

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/application-update?view=graph-rest-1.0&accept=text/markdown)
