---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Update authorizationPolicy - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of an [authorizationPolicy](resources/authorizationpolicy) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.ReadWrite.Authorization | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.ReadWrite.Authorization | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Privileged Role Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /policies/authorizationPolicy
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| allowEmailVerifiedUsersToJoinOrganization | Boolean | Indicates whether a user can join the tenant by email validation. |
| allowInvitesFrom | allowInvitesFrom | Indicates who can invite external users to the organization. The possible values are: `none`, `adminsAndGuestInviters`, `adminsGuestInvitersAndAllMembers`, `everyone`. `everyone` is the default setting for all cloud environments except US Government. For more information, see [allowInvitesFrom values](resources/authorizationpolicy#allowinvitesfrom-values). |
| allowUserConsentForRiskyApps | Boolean | Indicates whether [user consent for risky apps](/en-us/azure/active-directory/manage-apps/configure-risk-based-step-up-consent) is allowed. Default value is `false`. We recommend that you keep the value set to `false`. |
| allowedToSignUpEmailBasedSubscriptions | Boolean | Indicates whether users can sign up for email-based subscriptions. |
| allowedToUseSSPR | Boolean | Indicates whether administrators of the tenant can use the Self-Service Password Reset (SSPR). For more information, see [Self-service password reset for administrators](/en-us/entra/identity/authentication/concept-sspr-policy#administrator-reset-policy-differences). |
| blockMsolPowerShell | Boolean | To disable the use of MSOL PowerShell, set this property to `true`. This also disables user-based access to the legacy service endpoint used by MSOL PowerShell. This doesn't affect Microsoft Entra Connect or Microsoft Graph. |
| defaultUserRolePermissions | [defaultUserRolePermissions](resources/defaultuserrolepermissions) | Specifies certain customizable permissions for default user role. |
| description | String | Description of this policy. |
| displayName | String | Display name for this policy. |
| guestUserRoleId | Guid | Represents role templateId for the role that should be granted to guest user. Currently following roles are supported: User (`a0b1b346-4d3e-4e8b-98f8-753987be4970`), Guest User (`10dae51f-b6af-4016-8d66-8c2a99b929b3`), and Restricted Guest User (`2af84b1e-32c8-42b7-82bc-daa82404023b`). |

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Example 1: Update or set Guest user access level for the tenant

#### Request

The following example shows a request. In this example, guest access level is modified to Restricted Guest User.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authorizationPolicy

{
  "allowEmailVerifiedUsersToJoinOrganization":false
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 2: Block MSOL PowerShell in tenant

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authorizationPolicy

{
   "blockMsolPowerShell":true
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 3: Disable default user role's permission to create applications

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authorizationPolicy

{
   "defaultUserRolePermissions":{
      "allowedToCreateApps":false
   }
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 4: Enable administrators to use the self-serve password reset feature

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authorizationPolicy

{
   "allowedToUseSSPR":true
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 5: Disable user consent to apps for default user role

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authorizationPolicy

{
   "defaultUserRolePermissions": {
      "permissionGrantPoliciesAssigned": []
   }
}
```

---

#### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Example 6: Enable user consent to apps, subject to app consent policy

#### Request

Here's example of the request that allows user consent to apps, subject to the built-in [app consent policy](/en-us/azure/active-directory/manage-apps/manage-app-consent-policies)`microsoft-user-default-low`, which allows delegated permissions classified "low", for client apps from verified publishers or registered in the same tenant.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/policies/authorizationPolicy

{
   "defaultUserRolePermissions": {
      "permissionGrantPoliciesAssigned": [
         "managePermissionGrantsForSelf.microsoft-user-default-low"
      ]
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

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/authorizationpolicy-update?view=graph-rest-beta&accept=text/markdown)
