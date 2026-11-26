---
ms.date: 2024-07-22T00:00:00.0000000Z
updated_at: 2026-04-28T10:37:00.0000000Z
git_commit_id: 13555d0990f463ef70c008f4f75f14611dc959f0
---

# Update openTypeExtension - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Caution

Existing apps that use this feature with [baseTask](/en-us/graph/api/resources/basetask?view=graph-rest-beta&amp;preserve-view=true) or [baseTaskList](/en-us/graph/api/resources/basetasklist?view=graph-rest-beta&amp;preserve-view=true) should be updated, as the to-do API set built on these resources is deprecated as of May 31, 2022. That API set will stop returning data on August 31, 2022. Please use the API set built on [todoTask](/en-us/graph/api/resources/todotask?view=graph-rest-beta&amp;preserve-view=true).

Update an open extension ([openTypeExtension](resources/opentypeextension) object) on a supported resource type.

- If a property in the request body matches the name of an existing property in the extension, the data in the extension is updated.
- Otherwise, that property and its data are added to the extension.

The data in an extension can be primitive types or arrays of primitive types. The operation behaves differently for resources that are directory objects vs other resources.

For the list of resources that support open extensions, see the table in the Permissions section.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Depending on the resource that the extension was created in and the permission type (delegated or application) requested, the permission specified in the following table is the least privileged required to call this API. To learn more, including [taking caution](/en-us/graph/auth/auth-concepts#best-practices-for-requesting-permissions) before choosing more privileged permissions, search for the following permissions in [Permissions](/en-us/graph/permissions-reference).

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| [device](resources/device) | Directory.AccessAsUser.All | Not supported. | Device.ReadWrite.All |
| [driveItem](resources/driveitem) | Files.ReadWrite | Files.ReadWrite | Not supported. |
| [event](resources/event) | Calendars.ReadWrite | Calendars.ReadWrite | Calendars.ReadWrite |
| [group](resources/group) | Group.ReadWrite.All | Not supported. | Group.ReadWrite.All |
| [group event](resources/event) | Group.ReadWrite.All | Not supported. | Not supported. |
| [group post](resources/post) | Group.ReadWrite.All | Not supported. | Group.ReadWrite.All |
| [message](resources/message) | Mail.ReadWrite | Mail.ReadWrite | Mail.ReadWrite |
| [note](resources/note) | ShortNotes.ReadWrite | ShortNotes.ReadWrite | ShortNotes.ReadWrite.All |
| [organization](resources/organization) | Organization.ReadWrite.All | Not supported. | Organization.ReadWrite.All |
| [personal contact](resources/contact) | Contacts.ReadWrite | Contacts.ReadWrite | Contacts.ReadWrite |
| [site](resources/site) | Sites.ReadWrite.All | Not supported. | Not supported. |
| [todoTask](resources/todotask) | Tasks.ReadWrite | Tasks.ReadWrite | Not supported. |
| [todoTasklist](resources/todotasklist) | Tasks.ReadWrite | Tasks.ReadWrite | Not supported. |
| [user](resources/user) | User.ReadWrite | Not supported. | User.ReadWrite.All |
| [baseTask](resources/basetask) (deprecated) | Tasks.ReadWrite | Tasks.ReadWrite | Not supported. |
| [baseTasklist](resources/basetasklist) (deprecated) | Tasks.ReadWrite | Tasks.ReadWrite | Not supported. |

## HTTP request

In the request, identify the resource instance, use the **extensions** navigation property of that instance to identify the extension, and do a `PATCH` on that extension instance.

```http
PATCH /administrativeUnits/{administrativeUnitId}/extensions/{extensionId}
PATCH /devices/{deviceId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/events/{eventId}/extensions/{extensionId}
PATCH /groups/{groupId}/extensions/{extensionId}
PATCH /groups/{groupId}/events/{eventId}/extensions/{extensionId}
PATCH /groups/{groupId}/threads/{threadId}/posts/{postId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/messages/{messageId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/notes/{noteId}/extensions/{extensionId}
PATCH /organization/{organizationId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/contacts/{contactId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/todo/lists/{listId}/tasks/{taskId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/todo/lists/{listId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/tasks/lists/{listId}/tasks/{taskId}/extensions/{extensionId}
PATCH /users/{userId|userPrincipalName}/tasks/lists/{listId}/extensions/{extensionId}
PATCH /drive/items/{itemId}/extensions/{extensionId}
PATCH /sites/{siteId}/extensions/{extensionId}
```

> 
> **Note:** The above syntax shows some common ways to identify a resource instance, in order to update an extension in it. All other syntax that allows you to identify these resource instances supports updating open extensions in them in a similar way.

See the Request body section about including in the request body any custom data to change or add to that extension.

## Request headers

| Name | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

Provide a JSON body of an [openTypeExtension](resources/opentypeextension) object, with the following required name-value pairs, and any custom data to change or add to that extension.

| Property | Type | Description |
| --- | --- | --- |
| @odata.type | String | Must be `#microsoft.graph.openTypeExtension`. Required. |
| extensionName | String | Required if **id** isn't supplied. Updatable. |
| id | String | Required if **id** isn't supplied. Read-only. |

For resources that are directory (Microsoft Entra ID) objects:

- To update any property in the open extension object, you must specify *all* properties in the request body; otherwise, Microsoft Graph deletes the unspecified properties.
- To delete data from a property in the open extension object but keep the property, set its value to `null`.
- To delete a property from the open extension object, don't pass it in the PATCH request body, and Microsoft Graph deletes it.
- To delete data from all properties in the open extension object but keep the open extension object, update the values of all the properties to `null`.

For Microsoft 365 resources like messages:

- You can specify a subset of the properties in the request body to update them. The omitted properties and their values are retained.
- `null` values aren't allowed.

## Response

If successful, this method returns a `204 No Content` response code for directory objects or a `200 OK` response code and an updated [openTypeExtension](resources/opentypeextension) object for other resources.

## Example

#### Request 1

The first example shows how to update an extension in a message. The extension is initially represented by the following JSON payload:

```http
{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#Me/messages('AAMkAGE1M2IyNGNmLTI5MTktNDUyZi1iOTVl===')/extensions/$entity",
    "@odata.type": "#microsoft.graph.openTypeExtension",
    "@odata.id": "https://graph.microsoft.com/beta/users('ddfc984d-b826-40d7-b48b-57002df85e00@1717f226-49d1-4d0c-9d74-709fad6677b4')/messages('AAMkAGE1M2IyNGNmLTI5MTktNDUyZi1iOTVl===')/extensions
('Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Referral')",
    "extensionName": "Com.Contoso.Referral",
    "id": "Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Referral",
    "companyName": "Wingtip Toys",
    "dealValue": 500050,
    "expirationDate": "2015-12-03T10:00:00Z"
}
```

You can reference the extension by its name:

```http
PATCH https://graph.microsoft.com/beta/me/messages/AAMkAGE1M2IyNGNmLTI5MTktNDUyZi1iOTVl===/extensions/Com.Contoso.Referral
```

Or you can reference the extension by its fully qualified name:

```http
PATCH https://graph.microsoft.com/beta/me/messages/AAMkAGE1M2IyNGNmLTI5MTktNDUyZi1iOTVl===/extensions/Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Referral
```

You can use either example request and the following request body to update the above extension by:

- Changing `companyName` from `Wingtip Toys` to `Wingtip Toys (USA)`
- Changing `dealValue` from `500050` to `500100`
- Adding new data as the custom property `updated`

```http
{
    "@odata.type": "microsoft.graph.openTypeExtension",
    "extensionName": "Com.Contoso.Referral",
    "companyName": "Wingtip Toys (USA)",
    "dealValue": "500100",
    "expirationDate": "2015-12-03T10:00:00.000Z",
    "updated": "2015-10-29T11:00:00.000Z"
} 
```

#### Response 1

Here is the response which is the same regardless of the way used to reference the extension.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#Me/messages('AAMkAGE1M2IyNGNmLTI5MTktNDUyZi1iOTVl===')/extensions/$entity",
    "@odata.type": "#microsoft.graph.openTypeExtension",
    "@odata.id": "https://graph.microsoft.com/beta/users('ddfc984d-b826-40d7-b48b-57002df85e00@1717f226-49d1-4d0c-9d74-709fad6677b4')/messages('AAMkAGE1M2IyNGNmLTI5MTktNDUyZi1iOTVl===')/extensions
('Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Referral')",
    "id": "Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Referral",
    "extensionName": "Com.Contoso.Referral",
    "companyName": "Wingtip Toys (USA)",
    "dealValue": 500100,
    "expirationDate": "2015-12-03T10:00:00Z",
    "updated": "2015-10-29T11:00:00.000Z"
}
```

#### Request 2

The second example shows how to update an extension in a group post. The extension is initially represented by the following JSON payload, with an `expirationDate` value of `2015-07-03T13:04:00Z`:

```http
{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups('37df2ff0-0de0-4c33-8aee-75289364aef6')/threads('AAQkADJizZJpEWwqDHsEpV_KA%3D%3D')/posts('AAMkADJiUg96QZUkA-ICwMubAADDEd7UAAA%3D')/extensions/$entity",
    "@odata.type": "#microsoft.graph.openTypeExtension",
    "id": "Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Estimate",
    "extensionName": "Com.Contoso.Estimate",
    "companyName": "Contoso",
    "expirationDate": "2015-07-03T13:04:00Z",
    "DealValue": 1010100,
    "Strings@odata.type": "#Collection(String)",
    "topPicks": [
        "Employees only",
        "Add spouse or guest",
        "Add family"
    ]
}
```

The following is the request and request body to change the `expirationDate` to `2016-07-30T11:00:00Z`:

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/groups/37df2ff0-0de0-4c33-8aee-75289364aef6/threads/AAQkADJizZJpEWwqDHsEpV_KA==/posts/AAMkADJiUg96QZUkA-ICwMubAADDEd7UAAA=/extensions/Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Estimate
Content-type: application/json

{
   "@odata.type": "#microsoft.outlookServices.openTypeExtension",
   "extensionName": "Com.Contoso.Estimate",
   "companyName": "Contoso",
   "expirationDate": "2016-07-30T11:00:00.000Z",
   "DealValue": 1010100,
   "topPicks": [
       "Employees only",
       "Add spouse or guest",
       "Add family"
    ]
}
```

---

#### Response 2

Here is the response of the second example which shows the updated `expirationDate` in the extension.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#groups('37df2ff0-0de0-4c33-8aee-75289364aef6')/threads('AAQkADJizZJpEWwqDHsEpV_KA%3D%3D')/posts('AAMkADJiUg96QZUkA-ICwMubAADDEd7UAAA%3D')/extensions/$entity",
    "@odata.type": "#microsoft.graph.openTypeExtension",
    "id": "Microsoft.OutlookServices.OpenTypeExtension.Com.Contoso.Estimate",
    "extensionName": "Com.Contoso.Estimate",
    "companyName": "Contoso",
    "expirationDate": "2016-07-30T11:00:00Z",
    "DealValue": 1010100,
    "Strings@odata.type": "#Collection(String)",
    "topPicks": [
        "Employees only",
        "Add spouse or guest",
        "Add family"
    ]
}
```

#### Request 3

The following example shows how to update an open extension on a **driveItem**.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/drive/items/01FWCEC553UUOHTOAGBVE2IXBQTIZY3JZQ/extensions/Com.Contoso.Estimate
Content-type: application/json

{
  "extensionName": "newExtensionName",
  "myCustomString": "Contoso data",
  "myCustomBool": false
}
```

---

#### Response 3

The following example shows the response that includes the updated **extensionName** in the extension.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "id": "extensionId",
  "extensionName": "newExtensionName",
  "myCustomString": "Contoso data",
  "myCustomBool": false
}
```

#### Request 4

The following example shows how to update an open extension on a **site**.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/sites/8f52f9ad-4f4f-4739-b682-7c0283207937/extensions/Com.Contoso.Estimate
Content-type: application/json

{
  "extensionName": "newExtensionName",
  "myCustomString": "Contoso data",
  "myCustomBool": false
}
```

---

#### Response 4

The following example shows the response that includes the updated **extensionName** in the extension.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "id": "extensionId",
  "extensionName": "newExtensionName",
  "myCustomString": "Contoso data",
  "myCustomBool": false
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/opentypeextension-update?view=graph-rest-1.0&accept=text/markdown)
