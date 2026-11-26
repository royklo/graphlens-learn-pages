---
ms.date: 2026-06-05T00:00:00.0000000Z
updated_at: 2026-11-07T00:45:00.0000000Z
git_commit_id: 7eb60306b94458891e068686b8e2d77e172e8b1d
---

# Get deleted item (directory object) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the properties of a recently deleted directory object from [deleted items](resources/directory). The following types are supported:

- [administrativeUnit](resources/administrativeunit)
- [application](resources/application)
- [agentIdentityBlueprint](resources/agentidentityblueprint)
- [agentIdentity](resources/agentidentity)
- [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal)
- [agentUser](resources/agentuser)
- [certificateBasedAuthPki](resources/certificatebasedauthpki)
- [certificateAuthorityDetail](resources/certificateauthoritydetail)
- [device](resources/device)
- [externalUserProfile](resources/externaluserprofile)
- [group](resources/group)
- [pendingExternalUserProfile](resources/pendingexternaluserprofile)
- [servicePrincipal](resources/serviceprincipal)
- [user](resources/user)

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

The following table shows the least privileged permission or permissions required to call this API on each supported resource type. Follow [best practices](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions) to request least privileged permissions. For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| [administrativeUnit](resources/administrativeunit) | AdministrativeUnit.Read.All | Not supported. | AdministrativeUnit.Read.All |
| [application](resources/application) | Application.Read.All | Not supported. | Application.Read.All |
| [agentIdentity](resources/agentidentity) | AgentIdentity.Read.All | Not supported. | AgentIdentity.Read.All |
| [agentIdentityBlueprint](resources/agentidentityblueprint) | AgentIdentityBlueprint.Read.All | Not supported. | AgentIdentityBlueprint.Read.All |
| [agentIdentityBlueprintPrincipal](resources/agentidentityblueprintprincipal) | AgentIdentityBlueprintPrincipal.Read.All | Not supported. | AgentIdentityBlueprintPrincipal.Read.All |
| [agentUser](resources/agentuser) | User.ReadBasic.All | Not supported. | User.ReadBasic.All |
| [device](resources/device) | Device.Read.All | Not supported. | Device.Read.All |
| [externalUserProfile](resources/externaluserprofile) | ExternalUserProfile.Read.All | Not supported | ExternalUserProfile.Read.All |
| [group](resources/group) | Group.Read.All | Not supported. | Group.Read.All |
| [pendingExternalUserProfile](resources/pendingexternaluserprofile) | PendingExternalUserProfile.Read.All | Not supported | PendingExternalUserProfile.Read.All |
| [servicePrincipal](resources/serviceprincipal) | Application.Read.All | Not supported. | Application.Read.All |
| [user](resources/user) | User.Read.All | Not supported. | User.Read.All |
| [certificateBasedAuthPki](resources/certificatebasedauthpki) | PublicKeyInfrastructure.Read.All | Not supported. | PublicKeyInfrastructure.Read.All |
| [certificateAuthorityDetail](resources/certificateauthoritydetail) | PublicKeyInfrastructure.Read.All | Not supported. | PublicKeyInfrastructure.Read.All |

## HTTP request

```http
GET /directory/deletedItems/{object-id}
```

Important

For soft deleted security groups, the **securityEnabled** property returns `false` instead of `true` due to a known limitation.

To identify the group type, use the **groupTypes** property:

- `["Unified"]`indicates a Microsoft 365 group.
- An empty array (`[]`) indicates a security group.

## Optional query parameters

This method supports the [OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [directoryObject](resources/directoryobject) object in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/directory/deletedItems/46cc6179-19d0-473e-97ad-6ff84347bbbb
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context":"https://graph.microsoft.com/beta/$metadata#directoryObjects/$entity",
  "id":"46cc6179-19d0-473e-97ad-6ff84347bbbb",
  "displayName":"SampleGroup",
  "groupTypes":["Unified"],
  "mail":"example@contoso.com",
  "mailEnabled":true,
  "mailNickname":"Example",
  "securityEnabled":false,
  "visibility":"Public"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/directory-deleteditems-get?view=graph-rest-1.0&accept=text/markdown)
