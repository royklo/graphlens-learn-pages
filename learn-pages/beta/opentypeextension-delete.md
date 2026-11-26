---
ms.date: 2024-04-17T00:00:00.0000000Z
updated_at: 2026-04-28T10:37:00.0000000Z
git_commit_id: 13555d0990f463ef70c008f4f75f14611dc959f0
---

# Delete openTypeExtension - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Caution

Existing apps that use this feature with [baseTask](/en-us/graph/api/resources/basetask?view=graph-rest-beta&amp;preserve-view=true) or [baseTaskList](/en-us/graph/api/resources/basetasklist?view=graph-rest-beta&amp;preserve-view=true) should be updated, as the to-do API set built on these resources is deprecated as of May 31, 2022. That API set will stop returning data on August 31, 2022. Please use the API set built on [todoTask](/en-us/graph/api/resources/todotask?view=graph-rest-beta&amp;preserve-view=true).

Delete an open extension ([openTypeExtension](resources/opentypeextension) object) from the specified instance of a resource.

For the list of resources that support open extensions, see the table in the Permissions section.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Depending on the resource you're deleting the extension from and the permission type (delegated or application) requested, the permission specified in the following table is the least privileged required to call this API. To learn more, including [taking caution](/en-us/graph/auth/auth-concepts#best-practices-for-requesting-permissions) before choosing more privileged permissions, search for the following permissions in [Permissions](/en-us/graph/permissions-reference).

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| [device](resources/device) | Directory.AccessAsUser.All | Not supported. | Device.ReadWrite.All |
| [driveItem](resources/driveitem) | Files.ReadWrite | Files.ReadWrite | Not supported. |
| [event](resources/event) | Calendars.ReadWrite | Calendars.ReadWrite | Calendars.ReadWrite |
| [group](resources/group) | Group.ReadWrite.All | Not supported. | Group.ReadWrite.All |
| [group event](resources/event) | Group.ReadWrite.All | Not supported. | Not supported |
| [group post](resources/post) | Group.ReadWrite.All | Not supported. | Group.ReadWrite.All |
| [message](resources/message) | Mail.ReadWrite | Mail.ReadWrite | Mail.ReadWrite |
| [note](resources/note) | ShortNotes.ReadWrite | ShortNotes.ReadWrite | ShortNotes.ReadWrite.All |
| [organization](resources/organization) | Organization.ReadWrite.All | Not supported. | Organization.ReadWrite.All |
| [personal contact](resources/contact) | Contacts.ReadWrite | Contacts.ReadWrite | Contacts.ReadWrite |
| [site](resources/site) | Sites.ReadWrite.All | Not supported. | Not supported. |
| [todoTask](resources/todotask) | Tasks.ReadWrite | Tasks.ReadWrite | Tasks.ReadWrite.All |
| [todoTasklist](resources/todotasklist) | Tasks.ReadWrite | Tasks.ReadWrite | Tasks.ReadWrite.All |
| [user](resources/user) | User.ReadWrite | Not supported. | User.ReadWrite.All |
| [baseTask](resources/basetask) (deprecated) | Tasks.ReadWrite | Tasks.ReadWrite | Tasks.ReadWrite.All |
| [baseTasklist](resources/basetasklist) (deprecated) | Tasks.ReadWrite | Tasks.ReadWrite | Tasks.ReadWrite.All |

## HTTP request

In the request, identify the resource instance, use the **extensions** navigation property of that instance to identify the extension, and do a `DELETE` on that extension instance.

```http
DELETE /administrativeUnits/{administrativeUnitId}/extensions/{extensionId}
DELETE /devices/{deviceId}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/events/{eventId}/extensions/{extensionId}
DELETE /groups/{groupId}/extensions/{extensionId}
DELETE /groups/{groupId}/events/{eventId}/extensions/{extensionId}
DELETE /groups/{groupId}/threads/{threadIid}/posts/{postId}/extensions/{extensionId}
DELETE /users/{userIid|userPrincipalName}/messages/{messageId}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/notes/{noteId}/extensions/{extensionId}
DELETE /organization/{organizationId}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/contacts/{contactId}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/todo/lists/{listId}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/todo/lists/{listId}/tasks/{taskId}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/tasks/lists/{listId}/extensions/{extensionId}
DELETE /users/{userId|userPrincipalName}/tasks/lists/{listId}/tasks/{taskId}/extensions/{extensionId}
DELETE /drive/items/{itemId}/extensions/{extensionId}
DELETE /sites/{site-id}/extensions/{extensionId}
```

> 
> **Note:** The previous syntax shows some common ways to identify a resource instance, in order to delete an extension from it. All other syntax that allows you to identify these resource instances supports deleting open extensions from them in a similar way.

## Request headers

| Name | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return anything in the response body.

## Example

### Request 1

The first example references an extension by its name and deletes the extension in the specified message.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/me/messages/AAMkAGE1M2IyNGNmLTI5MTktNDUyZi1iOTVl===/extensions/Com.Contoso.Referral/
```

---

### Response 1

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Request 2

The second example deletes an extension in the specified group event.

```http
DELETE https://graph.microsoft.com/beta/groups/f5480dfd-7d77-4d0b-ba2e-3391953cc74a/events/AAMkADVlN17IsAAA=/extensions/Com.Contoso.Referral
```

### Response 2

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Request 3

The following example shows how to delete an extension by its name from the specified **driveItem**.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/drive/items/01FWCEC553UUOHTOAGBVE2IXBQTIZY3JZQ/extensions/Com.Contoso.Referral
```

---

### Response 3

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

### Request 4

The following example shows how to delete an extension by its name from the specified **site**.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/sites/8f52f9ad-4f4f-4739-b682-7c0283207937/extensions/Com.Contoso.Referral
```

---

### Response 4

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/opentypeextension-delete?view=graph-rest-1.0&accept=text/markdown)
