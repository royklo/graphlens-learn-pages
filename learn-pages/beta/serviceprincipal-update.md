---
ms.date: 2024-10-01T00:00:00.0000000Z
updated_at: 2026-11-07T00:45:00.0000000Z
git_commit_id: 97ce424521daf030cd5c2d42432c3601ac1d350e
---

# Update serviceprincipal - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of [servicePrincipal](resources/serviceprincipal) object. This API can also update an [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) object when the **@odata.type** property is set to `#microsoft.graph.agentIdentityBlueprintPrincipal`, or an [agentIdentity](resources/agentidentity) object when the **@odata.type** property is set to `#microsoft.graph.agentIdentity`.

Important

- Using PATCH to set [**passwordCredential**](resources/passwordcredential) is not supported. Use the [addPassword](serviceprincipal-addpassword) and [removePassword](serviceprincipal-removepassword) methods to update the password or secret for a servicePrincipal.
- Service principals inherit specific properties from their associated app registrations. These properties are synchronized from the app registration, but the synchronization isn't immediate or continuous. Sometimes, updating a service principal may prompt the directory to refresh properties from the app registration, causing updates that weren't part of the original request.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Application.ReadWrite.All | AgentIdentity.ReadWrite.All, Directory.ReadWrite.All, HardDeletionSetting.ReadWrite.Enable |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Application.ReadWrite.OwnedBy | AgentIdentity.ReadWrite.All, Application.ReadWrite.All, Directory.ReadWrite.All, HardDeletionSetting.ReadWrite.Enable |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- For multitenant apps:
    - Application Administrator
    - Cloud Application Administrator
- For single-tenant apps where the calling user is a nonadmin user but is the owner of the backing application, the user must have the *Application Developer* role.

In delegated scenarios using work or school accounts, the following privileges are supported for managing agent identities and agent identity blueprint principals:

- The signed-in user is the owner, or
- The signed-in user is assigned the *Agent ID Administrator* role.

### Permissions for specific scenarios

- To set **isHardDeleteProtectionEnabled** to `true`, the app requires the *HardDeletionSetting.ReadWrite.Enable* delegated or application permission. The caller must also have the *Microsoft Entra Backup Administrator* role. The standard application-management roles alone don't grant permission to enable hard deletion protection.
- To update the **customSecurityAttributes**property:
    - In delegated scenarios, the admin must be assigned the *Attribute Assignment Administrator* role and the app granted the *CustomSecAttributeAssignment.ReadWrite.All* delegated permission.
    - In app-only scenarios using Microsoft Graph permissions, the app must be granted the *CustomSecAttributeAssignment.ReadWrite.All* application permission.

## HTTP request

You can address the service principal using either its **id** or **appId**. **id** and **appId** are referred to as the **Object ID** and **Application (Client) ID**, respectively, in app registrations in the Microsoft Entra admin center.

```http
PATCH /servicePrincipals/{id}
PATCH /servicePrincipals(appId='{appId}')
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply the values for relevant fields that should be updated. Existing properties that aren't included in the request body maintains their previous values or be recalculated based on changes to other property values. For best performance you shouldn't include existing values that haven't changed.

| Property | Type | Description |
| --- | --- | --- |
| accountEnabled | Boolean | **true** if the service principal account is enabled; otherwise, **false**. |
| addIns | [addIn](resources/addin) | Defines custom behavior that a consuming service can use to call an app in specific contexts. For example, applications that can render file streams [may set the addIns property](/en-us/onedrive/developer/file-handlers/) for its "FileHandler" functionality. This lets services like Microsoft 365 call the application in the context of a document the user is working on. |
| alternativeNames | String collection | Used to retrieve service principals by subscription, identify resource group and full resource ids for [managed identities](/en-us/azure/active-directory/managed-identities-azure-resources/overview). |
| appRoleAssignmentRequired | Boolean | Specifies whether an **appRoleAssignment** to a user or group is required before Microsoft Entra ID will issue a user or access token to the application. Not nullable. |
| appRoles | [appRole](resources/approle) collection | The application roles exposed by the associated application. For more information, see the **appRoles** property definition on the [application](resources/application) resource. Not nullable. |
| customSecurityAttributes | [customSecurityAttributeValue](resources/customsecurityattributevalue) | An open complex type that holds the value of a custom security attribute that is assigned to a directory object.- To update this property in delegated scenarios, the calling principal must be assigned the Attribute Assignment Administrator role and the app granted the *CustomSecAttributeAssignment.ReadWrite.All* delegated permission.<br>- To update this property in app-only scenarios with Microsoft Graph permissions, the app must be granted the *CustomSecAttributeAssignment.ReadWrite.All* application permission. |
| displayName | String | The display name for the service principal. |
| homepage | String | Home page or landing page of the application. |
| isDisabled | Boolean | Specifies whether the service principal of the app in a tenant or across tenants for multi-tenant apps can obtain new access tokens or access protected resources. When set to `true`, existing tokens remain valid until they expire based on their configured lifetimes, and the app stays visible in the Enterprise apps list but users cannot sign in.`true` if the application is deactivated (disabled); otherwise `false`. |
| isHardDeleteProtectionEnabled | Boolean | Set to `true` to enable hard deletion protection on an existing service principal. Once enabled, it can't be set to `false` or `null`. Protection blocks permanent deletion for seven days after soft deletion; it doesn't prevent soft deletion or restoration. |
| keyCredentials | [keyCredential](resources/keycredential) collection | The collection of key credentials associated with the service principal. Not nullable. |
| loginUrl | String | Specifies the URL where the service provider redirects the user to Microsoft Entra ID to authenticate. Microsoft Entra ID uses the URL to launch the application from Microsoft 365 or the Microsoft Entra My Apps. When blank, Microsoft Entra ID performs IdP-initiated sign-on for applications configured with [SAML-based single sign-on](/en-us/azure/active-directory/manage-apps/what-is-single-sign-on#saml-sso). The user launches the application from Microsoft 365, the Microsoft Entra My Apps, or the Microsoft Entra SSO URL. |
| logoutUrl | String | Specifies the URL that will be used by Microsoft's authorization service to log out a user using [front-channel](https://openid.net/specs/openid-connect-frontchannel-1_0.html), [back-channel](https://openid.net/specs/openid-connect-backchannel-1_0.html) or SAML logout protocols. |
| notificationEmailAddresses | String collection | Specifies the list of email addresses where Microsoft Entra ID sends a notification when the active certificate is near the expiration date. This is only for the certificates used to sign the SAML token issued for Microsoft Entra Gallery applications. |
| publishedPermissionScopes | [permissionScope](resources/permissionscope) collection | The OAuth 2.0 permissions exposed by the associated application. For more information, see the **oauth2PermissionScopes** property definition on the [application](resources/application) resource. Not nullable. |
| preferredSingleSignOnMode | string | Specifies the single sign-on mode configured for this application. Microsoft Entra ID uses the preferred single sign-on mode to launch the application from Microsoft 365 or the Microsoft Entra My Apps. The supported values are password, saml, external, and oidc. |
| preferredTokenSigningKeyEndDateTime | DateTimeOffset | Specifies the expiration date of the keyCredential used for token signing, marked by **preferredTokenSigningKeyThumbprint**. |
| preferredTokenSigningKeyThumbprint | String | Reserved for internal use only. Don't write or otherwise rely on this property. May be removed in future versions. |
| publisherName | String | The display name of the tenant in which the associated application is specified. |
| replyUrls | String collection | The URLs that user tokens are sent to for sign in with the associated application, or the redirect URIs that OAuth 2.0 authorization codes and access tokens are sent to for the associated application. Not nullable. |
| samlSingleSignOnSettings | [samlSingleSignOnSettings](resources/samlsinglesignonsettings) | The collection for settings related to saml single sign-on. |
| servicePrincipalNames | String collection | Contains the list of **identifiersUris**, copied over from the associated [application](resources/application). Additional values can be added to hybrid applications. These values can be used to identify the permissions exposed by this app within Microsoft Entra ID. For example,<br>- Client apps requesting permissions to this resource can use these URIs to specify needed permissions in the **requiredResourceAccess** property of their application manifest, or in the "API permissions" blade on the App registrations experience.<br>- Client apps can specify a resource URI that is based on the values of this property to acquire an access token, which is the URI returned in the "aud" claim.<br><br>The any operator is required for filter expressions on multi-valued properties. Not nullable. |
| tags | String collection | Not nullable. |
| tokenEncryptionKeyId | String | Specifies the keyId of a public key from the keyCredentials collection. When configured, Microsoft Entra ID issues tokens for this application encrypted using the key specified by this property. The application code that receives the encrypted token must use the matching private key to decrypt the token before it can be used for the signed-in user. |

Enabling **isHardDeleteProtectionEnabled** during service principal creation isn't supported. Create the service principal first, then enable protection with a separate PATCH request.

## Response

If successful, this method returns a `204 No Content` response code and updated [servicePrincipal](resources/serviceprincipal) object in the response body.

## Examples

### Example 1: Update properties of the specified service principal

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/servicePrincipals/{id}
Content-type: application/json

{
  "appRoleAssignmentRequired": true
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 204 No Content
```

### Example 2: Assign a custom security attribute with a string value to a service principal

The following example shows how to assign a custom security attribute with a string value to a service principal.

- Attribute set: `Engineering`
- Attribute: `ProjectDate`
- Attribute data type: String
- Attribute value: `"2022-10-01"`

To assign custom security attributes, the calling principal must be assigned the Attribute Assignment Administrator role and must be granted the *CustomSecAttributeAssignment.ReadWrite.All* permission.

For other similar examples for users, see [Examples: Assign, update, list, or remove custom security attribute assignments using the Microsoft Graph API](/en-us/graph/custom-security-attributes-examples).

#### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/servicePrincipals/{id}
Content-type: application/json

{
    "customSecurityAttributes":
    {
        "Engineering":
        {
            "@odata.type":"#Microsoft.DirectoryServices.CustomSecurityAttributeValue",
            "ProjectDate":"2022-10-01"
        }
    }
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 3: Enable hard deletion protection for a service principal

Once enabled, hard deletion protection can't be disabled. Use an existing service principal and the permissions and role described in Permissions for specific scenarios.

#### Request

```http
PATCH https://graph.microsoft.com/beta/servicePrincipals/c4ca17b7-4f3e-4c3a-b884-bfa4100c745d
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

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/serviceprincipal-update?view=graph-rest-1.0&accept=text/markdown)
