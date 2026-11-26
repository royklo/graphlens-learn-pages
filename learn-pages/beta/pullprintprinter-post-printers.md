---
ms.date: 2026-09-15T00:00:00.0000000Z
updated_at: 2026-11-20T00:41:00.0000000Z
git_commit_id: fb4bbe1cad7c29e6a20ceaf54212d74d470135db
---

# Add printer - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Add an existing [printer](resources/printer) to the **printers** relationship of a [pullPrintPrinter](resources/pullprintprinter).

To manage an explicit set of member printers, [set](pullprintprinter-update) the **includeAllPrinters** property of the pull print printer to `false`.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PullPrintPrinter.FullControl.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must have a tenant-wide assignment to a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json). *Printer Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
POST /print/pullPrintPrinters/{pullPrintPrinterId}/printers/$ref
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply the following property.

| Property | Type | Description |
| --- | --- | --- |
| @odata.id | String | The full URL of the [printer](resources/printer) to add as a member. Required. |

## Response

If successful, this method returns a `204 No Content` response code and no response body.

## Examples

### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/print/pullPrintPrinters/15037699-acf2-2dbb-b20c-897053051345/printers/$ref
Content-Type: application/json

{
  "@odata.id": "https://graph.microsoft.com/beta/print/printers/d5f2a1b0-1111-2222-3333-444455556666"
}
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/pullprintprinter-post-printers?view=graph-rest-1.0&accept=text/markdown)
