---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2025-11-17T18:04:00.0000000Z
git_commit_id: 2a2ee10de0ed85d36f2d0ed5869e0f84fc322e2a
---

# Upsert servicePrincipal - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [servicePrincipal](resources/serviceprincipal) object if it doesn't exist, or update the properties of an existing [servicePrincipal](resources/serviceprincipal) object.

This API can also create an [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) object from an [agentIdentityBlueprint](resources/agentidentityblueprint) if it doesn't exist, or update properties of an existing [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal), when the **@odata.type** property is set to `#microsoft.graph.agentIdentityBlueprintPrincipal`.

Important

Adding [**passwordCredential**](resources/passwordcredential) when creating servicePrincipals is not supported. Use the [addPassword](serviceprincipal-addpassword) method to add passwords or secrets for a servicePrincipal.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Application.ReadWrite.All | Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Application.ReadWrite.OwnedBy | Application.ReadWrite.All, Directory.ReadWrite.All |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- For multitenant apps:
    - Application Administrator
    - Cloud Application Administrator
- For single-tenant apps where the calling user is a nonadmin user but is the owner of the backing application, the user must have the *Application Developer* role.

In delegated scenarios using work or school accounts, the following privileges are supported for managing agent identities and agent identity blueprint principals:

- The signed-in user is the owner, or
- The signed-in user is assigned the *Agent ID Administrator* role.

## HTTP request

```http
PATCH /servicePrincipals(appId='appId')
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| Prefer | `create-if-missing`. Required for upsert behavior, otherwise the request is treated as an update operation. |

## Request body

In the request body, supply a JSON representation of a [servicePrincipal](resources/serviceprincipal) object.

## Response

If successful, if a servicePrincipal or agentIdentityBlueprintPrincipal with **appId** doesn't exist, this method returns a `201 Created` response code and a new [servicePrincipal](resources/serviceprincipal) or [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) object in the response body.

If a servicePrincipal or agentIdentityBlueprintPrincipal with **appId** already exists, this method updates the [servicePrincipal](resources/serviceprincipal) or [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) object and returns a `204 No Content` response code.

## Examples

### Example 1: Create a new servicePrincipal if it doesn't exist

The following example creates a servicePrincipal because a servicePrincipal with the specified **appId** value doesn't exist.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/servicePrincipals(appId='65415bb1-9267-4313-bbf5-ae259732ee12')
Content-type: application/json
Prefer: create-if-missing

{
  "displayName": "My app instance"
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#servicePrincipals/$entity",
    "id": "59e617e5-e447-4adc-8b88-00af644d7c92",
    "deletedDateTime": null,
    "accountEnabled": true,
    "appDisplayName": "My App",
    "appId": "65415bb1-9267-4313-bbf5-ae259732ee12",
    "applicationTemplateId": null,
    "appOwnerOrganizationId": "1bc1c026-2f7b-48a5-98da-afa2fd8bc7bc",
    "appRoleAssignmentRequired": false,
    "displayName": "My app instance",
    "errorUrl": null,
    "homepage": null,
    "loginUrl": null,
    "logoutUrl": null,
    "notificationEmailAddresses": [],
    "preferredSingleSignOnMode": null,
    "preferredTokenSigningKeyEndDateTime": null,
    "preferredTokenSigningKeyThumbprint": null,
    "publisherName": "Contoso",
    "replyUrls": [],
    "samlMetadataUrl": null,
    "samlSingleSignOnSettings": null,
    "servicePrincipalNames": [
        "f1bd758f-4a1a-4b71-aa20-a248a22a8928"
    ],
    "signInAudience": "AzureADandPersonalMicrosoftAccount",
    "tags": [],
    "addIns": [],
    "api": {
        "resourceSpecificApplicationPermissions": []
    },
    "appRoles": [],
    "info": {
        "termsOfServiceUrl": null,
        "supportUrl": null,
        "privacyStatementUrl": null,
        "marketingUrl": null,
        "logoUrl": null
    },
    "keyCredentials": [],
    "publishedPermissionScopes": [],
    "passwordCredentials": []
}
```

### Example 2: Update an existing servicePrincipal

The following example updates the servicePrincipal because a servicePrincipal with the specified **appId** value exists.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/servicePrincipals(appId='65415bb1-9267-4313-bbf5-ae259732ee12')
Content-type: application/json
Prefer: create-if-missing

{
  "displayName": "My app instance"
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

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/serviceprincipal-upsert?view=graph-rest-1.0&accept=text/markdown)
