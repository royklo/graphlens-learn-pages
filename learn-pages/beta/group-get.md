---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2026-11-07T00:45:00.0000000Z
git_commit_id: 97ce424521daf030cd5c2d42432c3601ac1d350e
---

# Get group - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the properties and relationships of a [group](resources/group) object.

This operation returns by default only a subset of all the available properties, as noted in the [Properties](resources/group#properties) section. To get properties that aren't\_ returned by default, specify them in a `$select` OData query option. The **hasMembersWithLicenseErrors** and **isArchived** properties are an exception and aren't returned in the `$select` query. Because the **group** resource supports [extensions](/en-us/graph/extensibility-overview), you can also use the `GET` operation to get custom properties and extension data in a **group** instance.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Group-NestingSupport.ReadWrite.All | Directory.Read.All, Directory.ReadWrite.All, Group-PreferredDataLocation.ReadWrite.All, Group-XTenantIdentitySync.Read.All, Group.ManageProtection.All, Group.Read.All, Group.ReadBasic.All, Group.ReadWrite.All, GroupMember.Read.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Group-NestingSupport.ReadWrite.All | Directory.Read.All, Directory.ReadWrite.All, Group-PreferredDataLocation.ReadWrite.All, Group-XTenantIdentitySync.Read.All, Group.ManageProtection.All, Group.Read.All, Group.ReadBasic.All, Group.ReadWrite.All, GroupMember.Read.All |

## HTTP request

```http
GET /groups/{id}
```

## Optional query parameters

You can use `$select` to get specific group properties, including properties that aren't returned by default. Extension properties also support query parameters as follows:

| Extension type | Comments |
| --- | --- |
| Schema extensions | Returned only with `$select`. |
| Open extensions | Returned through the [Get open extension](opentypeextension-get) operation. |
| Directory extensions | Returned by default. |

For more information on OData query options, see [OData Query Parameters](/en-us/graph/query-parameters).

The **isHardDeleteProtectionEnabled** property is returned only when explicitly requested with `$select`.

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and [group](resources/group) object in the response body. It returns the default properties unless you use `$select` to specify specific properties.

## Example

### Example 1: Return all default properties

#### Request

The following example shows a GET request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/groups/45b7d2e7-b882-4a80-ba97-10b7a63b8fa4
```

---

#### Response

The following example shows the response. It includes only the default properties.

> 
> **Note:** The response object shown here might be shortened for readability. All the default properties are returned in an actual call.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups/$entity",
    "@odata.id": "https://graph.microsoft.com/v2/45b7d2e7-b882-4a80-ba97-10b7a63b8fa4/directoryObjects/4de51a22-3289-4ea5-bbdb-8503ea644f1b/Microsoft.DirectoryServices.Group",
    "id": "4de51a22-3289-4ea5-bbdb-8503ea644f1b",
    "deletedDateTime": null,
    "classification": null,
    "createdDateTime": "2021-09-13T10:07:01Z",
    "createdByAppId": "de8bc8b5-d9f9-48b1-a8ad-b748da725064",
    "organizationId": "45b7d2e7-b882-4a80-ba97-10b7a63b8fa4",
    "description": "Self help community for library",
    "displayName": "Library Assist",
    "expirationDateTime": "2022-01-11T10:07:01Z",
    "groupTypes": [
        "Unified"
    ],
    "infoCatalogs": [],
    "isAssignableToRole": null,
    "isManagementRestricted": null,
    "mail": "library@contoso.com",
    "mailEnabled": true,
    "mailNickname": "library",
    "membershipRule": null,
    "membershipRuleProcessingState": null,
    "onPremisesDomainName": null,
    "onPremisesLastSyncDateTime": null,
    "onPremisesNetBiosName": null,
    "onPremisesSamAccountName": null,
    "onPremisesSecurityIdentifier": null,
    "onPremisesSyncEnabled": null,
    "preferredDataLocation": "EU",
    "preferredLanguage": null,
    "proxyAddresses": [
        "SPO:SPO_0dbffe23-f6fb-4478-adcd-880daf88bb12@SPO_45b7d2e7-b882-4a80-ba97-10b7a63b8fa4",
        "SMTP:library@contoso.com"
    ],
    "renewedDateTime": "2021-09-13T10:07:01Z",
    "resourceBehaviorOptions": [],
    "resourceProvisioningOptions": [],
    "securityEnabled": false,
    "securityIdentifier": "S-1-12-1-1306860066-1319449225-59104187-458188010",
    "serviceProvisioningErrors": [],
    "theme": null,
    "visibility": "Public",
    "writebackConfiguration": {
        "isEnabled": null,
        "onPremisesGroupType": null
    },
    "onPremisesProvisioningErrors": []
}
```

### Example 2: Return properties by using $select

#### Request

The following example shows a GET request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/groups/b320ee12-b1cd-4cca-b648-a437be61c5cd?$select=accessType,allowExternalSenders,autoSubscribeNewMembers,isSubscribedByMail,unseenConversationsCount,unseenCount,unseenMessagesCount
```

---

#### Response

The following example shows the response that includes the requested nondefault properties.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups(accessType,allowExternalSenders,autoSubscribeNewMembers,isSubscribedByMail,unseenConversationsCount,unseenCount,unseenMessagesCount)/$entity",
    "id": "b320ee12-b1cd-4cca-b648-a437be61c5cd",
    "accessType": "private",
    "allowExternalSenders": false,
    "autoSubscribeNewMembers": false,
    "isSubscribedByMail": false,
    "unseenConversationsCount": 0,
    "unseenCount": 0,
    "unseenMessagesCount": 0
}
```

### Example 3: Read a specific dynamic group

#### Request

The following example shows a request.

```msgraph
GET https://graph.microsoft.com/beta/groups/1cdf9c18-a7dc-46b1-b47f-094d5656376d?$select=id,membershipRule,membershipRuleProcessingState,membershipRuleProcessingStatus
```

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups(id,membershipRule,membershipRuleProcessingState,membershipRuleProcessingStatus)/$entity",
  "id": "1cdf9c18-a7dc-46b1-b47f-094d5656376d",
  "membershipRule": "accountEnabled eq true",
  "membershipRuleProcessingState": "On",
  "membershipRuleProcessingStatus": {
    "status" : "NotStarted",
    "lastMembershipUpdated"  : null,
    "errorMessage" : null
  }
}
```

### Example 4: Check if the management of a group is restricted

The following example shows how to check whether the management of a group is restricted.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/groups/aed0b780-965f-4149-85c5-a8c73e58brt6?$select=isManagementRestricted
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "isManagementRestricted": true
}
```

### Example 5: Get the hard deletion protection status of a group

#### Request

Use `$select` to retrieve **isHardDeleteProtectionEnabled**, which isn't returned by default.

```http
GET https://graph.microsoft.com/beta/groups/0d09007d-45b2-458c-b180-880dde3a302e?$select=id,displayName,isHardDeleteProtectionEnabled
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups(id,displayName,isHardDeleteProtectionEnabled)/$entity",
  "id": "0d09007d-45b2-458c-b180-880dde3a302e",
  "displayName": "Contoso Finance",
  "isHardDeleteProtectionEnabled": true
}
```

### Example 6: Retrieve the mailbox ID for a group

The following example shows how to retrieve the identifier of the Exchange mailbox associated with a Microsoft 365 group. The **mailboxId** property isn't returned by default and must be explicitly requested by using `$select`. If the group mailbox isn't provisioned, the property returns `00000000-0000-0000-0000-000000000000`.

#### Request

The following example shows a request.

```msgraph
GET https://graph.microsoft.com/beta/groups/a77e0851-c9c3-412a-b1e2-931157befef2?$select=mailboxId
```

#### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups(mailboxId)/$entity",
  "id": "a77e0851-c9c3-412a-b1e2-931157befef2",
  "mailboxId": "a99e0851-c9c3-412a-b1e2-931157befef9"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/group-get?view=graph-rest-1.0&accept=text/markdown)
