---
ms.date: 2024-12-06T00:00:00.0000000Z
updated_at: 2026-10-08T00:36:00.0000000Z
git_commit_id: debac01cf179dbf02b55e7647610319e880f47cf
---

# Create mailboxFolder - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [mailboxFolder](resources/mailboxfolder) or child **mailboxFolder** in a user's mailbox.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | MailboxFolder.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | MailboxFolder.ReadWrite.All | Not available. |

## HTTP request

```http
POST /admin/exchange/mailboxes/{mailboxId}/folders
POST /admin/exchange/mailboxes/{mailboxId}/folders/inbox/childFolders
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [mailboxFolder](resources/mailboxfolder) object.

You can specify the following properties when you create a **mailboxFolder**.

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | The display name of the folder. Required. |
| isHidden | Boolean | Indicates whether the folder is hidden. Optional. The default value is `false`. Set to `true` to create a hidden folder. This property can't be updated after the folder is created. |
| type | String | Describes the folder class type. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [mailboxFolder](resources/mailboxfolder) object in the response body.

## Examples

### Request

The following example shows how to create a new mailbox folder.

```http
POST https://graph.microsoft.com/beta/admin/exchange/mailboxes/MBX:e0648f21@aab09c93/folders

{
  "displayName": "Announcements",
  "isHidden": false,
  "type": "IPF.Note",
  "singleValueExtendedProperties": [
        {
            "id": "String 0x3001",
            "value": "Announcements"
        }
    ]
}
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#admin/exchange/mailboxes('MBX%3A73c326ef%402829ab8a')/folders/$entity",
  "id": "AQMkAGUw==",
  "displayName": "Announcements",
  "isHidden": false,
  "parentFolderId": "AQMkAGUc==",
  "parentMailboxUrl": "https://graph.microsoft.com/beta/admin/exchange/mailboxes/MBX:e0648f21@aab09c93",
  "childFolderCount": 0,
  "totalItemCount": 0,
  "wellKnownName": null,
  "type": "IPF.Note"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/mailbox-post-folders?view=graph-rest-1.0&accept=text/markdown)
