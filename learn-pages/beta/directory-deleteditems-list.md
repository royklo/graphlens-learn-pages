---
ms.date: 2026-06-05T00:00:00.0000000Z
updated_at: 2026-11-07T00:45:00.0000000Z
git_commit_id: 7eb60306b94458891e068686b8e2d77e172e8b1d
---

# List deletedItems (directory objects) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve a list of recently deleted directory objects from [deleted items](resources/directory). The following types are supported:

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

Important

When an application queries a relationship that returns a **directoryObject** type collection, if it doesn't have permission to read a certain resource type, members of that type are returned but with limited information. For example, only the **@odata.type** property for the object type and the **id** is returned, while other properties are indicated as `null`. With this behavior, applications can request the least privileged permissions they need, rather than rely on the set of *Directory.*\* permissions. For details, see [Limited information returned for inaccessible member objects](/en-us/graph/permissions-overview#limited-information-returned-for-inaccessible-member-objects).

## HTTP request

```http
GET /directory/deletedItems/microsoft.graph.application
GET /directory/deletedItems/microsoft.graph.device
GET /directory/deletedItems/microsoft.graph.servicePrincipal
GET /directory/deletedItems/microsoft.graph.group
GET /directory/deletedItems/microsoft.graph.user
GET /directory/deletedItems/microsoft.graph.administrativeUnit
GET /directory/deletedItems/microsoft.graph.externalUserProfile
GET /directory/deletedItems/microsoft.graph.pendingExternalUserProfile
GET /directory/deletedItems/microsoft.graph.certificateBasedAuthPki
GET /directory/deletedItems/microsoft.graph.certificateAuthorityDetail
```

Important

For soft deleted security groups, the **securityEnabled** property returns `false` instead of `true` due to a known limitation.

To identify the group type, use the **groupTypes** property:

- `["Unified"]`indicates a Microsoft 365 group.
- An empty array (`[]`) indicates a security group.

The OData cast type is a required part of the URI and calling `GET /directory/deletedItems` without a type is **not** supported.

## Optional query parameters

This method supports the query parameters that are supported by the resource that is specified by the OData cast. That is, `$count`, `$expand`, `$filter`, `$orderby`, `$search`, `$select`, and `$top` query parameters. This API returns 100 objects by default and supports returning up to 999 objects per page using `$top`.

Some queries are supported only when you use the **ConsistencyLevel** header set to `eventual` and `$count`. For example:

```msgraph
https://graph.microsoft.com/beta/directory/deletedItems/microsoft.graph.group?&$count=true&$orderby=deletedDateTime desc&$select=id,displayName,deletedDateTime
ConsistencyLevel: eventual
```

This example requires the **ConsistencyLevel** header because the `$orderby` and `$count` query parameters are used in the query.

### $orderby OData query parameter examples

The `$orderby` OData query parameter is supported on the **deletedDateTime**, **displayName**, and **userPrincipalName** properties of the deleted object types. On the **deletedDateTime** property, the query requires adding the [advanced query parameters](/en-us/graph/aad-advanced-queries) (**ConsistencyLevel** header set to `eventual` and `$count=true` query string).

| OData cast | Properties supporting $orderby | Example |
| --- | --- | --- |
| microsoft.graph.user | deletedDateTime, displayName, userPrincipalName | /directory/deletedItems/microsoft.graph.user?$orderby=userPrincipalName |
| microsoft.graph.group | deletedDateTime, displayName | /directory/deletedItems/microsoft.graph.group?$orderby=deletedDateTime asc&$count=true |
| microsoft.graph.application | deletedDateTime, displayName | /directory/deletedItems/microsoft.graph.application?$orderby=displayName |
| microsoft.graph.device | deletedDateTime, displayName | /directory/deletedItems/microsoft.graph.device?$orderby=deletedDateTime&$count=true |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and collection of [directoryObject](resources/directoryobject) objects in the response body.

## Examples

### Example 1: Retrieve deleted groups

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/directory/deletedItems/microsoft.graph.group
```

---

#### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context":"https://graph.microsoft.com/beta/$metadata#groups",
  "value": [
    {
      "id":"46cc6179-19d0-473e-97ad-6ff84347bbbb",
      "displayName":"SampleGroup",
      "groupTypes":["Unified"],
      "mail":"example@contoso.com",
      "mailEnabled":true,
      "mailNickname":"Example",
      "securityEnabled":false,
      "visibility":"Public"
    }
  ]
}
```

### Example 2: Retrieve the count of deleted user objects and order the results by the deletedDateTime property

#### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/directory/deletedItems/microsoft.graph.group?$count=true&$orderby=deletedDateTime asc&$select=id,displayName,deletedDateTime
ConsistencyLevel: eventual
```

---

#### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups(id,displayName,deletedDateTime)",
    "@odata.count": 2,
    "value": [
        {
            "id": "c31799b8-0683-4d70-9e91-e032c89d3035",
            "displayName": "Role assignable group",
            "deletedDateTime": "2021-10-26T16:56:36Z"
        },
        {
            "id": "74e45ce0-a52a-4766-976c-7201b0f99370",
            "displayName": "Role assignable group",
            "deletedDateTime": "2021-10-26T16:58:37Z"
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/directory-deleteditems-list?view=graph-rest-1.0&accept=text/markdown)
