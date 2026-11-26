---
ms.date: 2024-12-06T00:00:00.0000000Z
updated_at: 2026-10-08T00:36:00.0000000Z
git_commit_id: debac01cf179dbf02b55e7647610319e880f47cf
---

# Get mailboxFolder - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the properties and relationships of a [mailboxFolder](resources/mailboxfolder) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | MailboxFolder.Read | MailboxFolder.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | MailboxFolder.Read.All | MailboxFolder.ReadWrite.All |

## HTTP request

```http
GET /admin/exchange/mailboxes/{mailboxId}/folders/{mailboxFolderId}
GET /admin/exchange/mailboxes/{mailboxId}/folders/{mailboxFolderId}/childFolders/{mailboxFolderId}
```

## Optional query parameters

This method supports the `$select` and `$expand` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [mailboxFolder](resources/mailboxfolder) object in the response body.

Note

This API might return a redirect when the requested folder is in an autoexpanded archive mailbox. For more information, see [Handle archive mailbox redirects](/en-us/graph/handle-archive-mailbox-redirects).

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/admin/exchange/mailboxes/MBX:e0643f21@a7809c93/folders/NJWt2LeVEAAAIBDAAAAA==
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#admin/exchange/mailboxes/MBX:e0643f21@a7809c93/folders$entity",
    "@odata.type": "#microsoft.graph.mailboxFolder",
    "id": "NJWt2LeVEAAAIBDAAAAA==",
    "displayName": "Inbox",
    "isHidden": false,
    "parentFolderId": "NJWt2LeVEAAAIBCAAAAA==",
    "parentMailboxUrl": "https://graph.microsoft.com/beta/admin/exchange/mailboxes/MBX:e0643f21@a7809c93",
    "childFolderCount": 3,
    "totalItemCount": 58,
    "wellKnownName": "inbox",
    "type": "IPF.Note"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/mailboxfolder-get?view=graph-rest-1.0&accept=text/markdown)
