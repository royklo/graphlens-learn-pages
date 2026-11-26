---
ms.date: 2024-12-06T00:00:00.0000000Z
updated_at: 2026-05-07T00:18:00.0000000Z
git_commit_id: 0f95a73d1f4d770b57aeceff929b632a41794afa
---

# mailboxItem: delta - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a set of [mailboxItem](resources/mailboxitem) objects that were added, deleted, or updated in a specified [mailboxFolder](resources/mailboxfolder).

A **delta** function call for items in a folder is similar to a GET request, except that by appropriately applying [state tokens](/en-us/graph/delta-query-overview) in one or more of these calls, you can [query for incremental changes in the items in that folder](/en-us/graph/delta-query-messages). This approach allows you to maintain and synchronize a local store of a user's mailbox items without having to fetch the entire set of items from the server every time.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | MailboxItem.Read | MailboxItem.ReadWrite |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | MailboxItem.Read.All | MailboxItem.ReadWrite.All |

## HTTP request

```http
GET /admin/exchange/mailboxes/{mailboxId}/folders/{mailboxFolderId}/items/delta
```

## Query parameters

Tracking changes in items incurs a round of one or more **delta** function calls. If you use any query parameter (other than `$deltaToken` and `$skipToken`), you must specify it in the initial **delta** request. Microsoft Graph automatically encodes any specified parameters into the token portion of the `nextLink` or `deltaLink` URL provided in the response. You only need to specify any desired query parameters once upfront. In subsequent requests, simply copy and apply the `nextLink` or `deltaLink` URL from the previous response, as that URL already includes the encoded, desired parameters.

| Query parameter | Description |
| --- | --- |
| $deltaToken | A [state token](/en-us/graph/delta-query-overview) returned in the `deltaLink` URL of the previous **delta** function call for the same item collection, which indicates the completion of that round of change tracking. Save and apply the entire `deltaLink` URL including this token in the first request of the next round of change tracking for that collection. |
| $skipToken | A [state token](/en-us/graph/delta-query-overview) returned in the `nextLink` URL of the previous **delta** function call, indicating further changes are available to be tracked in the same item collection. |

### OData query parameters

- You can use the `$select` query parameter to specify only the properties you need for best performance. The **id** property is always returned.
- This delta query supports the `$select` and `$top` query parameters for items.
- Limited support exists for `$filter` and `$orderby`:
    - The only supported `$filter` expresssions are `$filter=receivedDateTime+ge+{value}` and `$filter=receivedDateTime+gt+{value}`.
    - The only supported `$orderby` expression is `$orderby=receivedDateTime+desc`. If you don't include an `$orderby` expression, the return order isn't guaranteed.
- The `$search` query parameter isn't supported.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Prefer | odata.maxpagesize={x}. Optional. Controls page size. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a collection of [mailboxItem](resources/mailboxitem) objects in the response body.

Note

*Archive mailboxes with autoexpanded folders:* When the target folder or items physically reside in an auxiliary (autoexpanded) archive mailbox, this API might return a redirect response that points to the correct mailbox endpoint. For details, see [Handle archive mailbox redirects](/en-us/graph/handle-archive-mailbox-redirects).

## Examples

### Request

The following example shows how to make a single **delta** function call and limit the maximum number of items in the response body to two.

To track changes in the items in a folder, you make one or more **delta** function calls to get the set of incremental changes since the last delta query.

For an example that shows a round of delta query calls, see [Get incremental changes to items in a folder](/en-us/graph/delta-query-messages).

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/admin/exchange/mailboxes/MBX:e0643f21@a7809c93/folders/AAMkAGUwNjQ4ZyTAAA=/items/delta
Prefer: odata.maxpagesize=2
```

---

### Response

If the request is successful, the response includes a state token that is either a `$skipToken` (in an **@odata.nextLink** response header) or a `$deltaToken` (in an **@odata.deltaLink** response header). Respectively, they indicate whether you should continue with the round or you completed getting all the changes for that round.

The following example shows a `$skipToken` in an **@odata.nextLink** response header.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-length: 337

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#Collection(mailboxItem)",
    "@odata.nextLink": "https://graph.microsoft.com/beta/admin/exchange/mailboxes/MBX:e0643f21@a7809c93/folders/AAMkAGUwNjQ4ZyTAAA=/items/delta?$skiptoken={_skipToken_}",
    "value": [
        {
            "@odata.type": "#microsoft.graph.mailboxItem",
            "@odata.etag": "W/\"CQAAABYAAACQ2fKdhq8oSKEDSVrdi3lRAAFR+6ZT\"",
            "createdDateTime": "2021-10-19T06:30:30Z",
            "lastModifiedDateTime": "2021-10-19T07:17:06Z",
            "changeKey": "CQAAABYAAACQ2fKdhq8oSKEDSVrdi3lRAAFR+6ZT",
            "categories": [],
            "type": "IPM.Note",
            "size": 75329,
            "id": "AAMkAGUwNjQ4ZyTAACQ2fKdhq8oSKEDSVrdi3lRAAFSX03WAAA="
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/mailboxitem-delta?view=graph-rest-1.0&accept=text/markdown)
