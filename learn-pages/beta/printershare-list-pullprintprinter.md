---
ms.date: 2026-08-05T00:00:00.0000000Z
updated_at: 2026-11-24T00:41:00.0000000Z
git_commit_id: c1767d726b9b68c43ca280c570bb50c6ddd12060
---

# Get pullPrintPrinter for printerShare - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the [pullPrintPrinter](resources/pullprintprinter) that is associated with a [printerShare](resources/printershare).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PullPrintPrinter.Read.All and PrinterShare.ReadBasic.All | PullPrintPrinter.ReadWrite.All, PullPrintPrinter.FullControl.All, PrinterShare.Read.All, PrinterShare.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must have a tenant-wide assignment to a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json). *Printer Administrator* is the least privileged role supported for this operation.

Note

Delegated calls require both a pull print printer permission and a printer share permission. Choose one permission from each of the following sets:

- `PullPrintPrinter.Read.All`, `PullPrintPrinter.ReadWrite.All`, or `PullPrintPrinter.FullControl.All`.
- `PrinterShare.ReadBasic.All`, `PrinterShare.Read.All`, or `PrinterShare.ReadWrite.All`.

## HTTP request

```http
GET /print/shares/{printerShareId}/pullPrintPrinter
```

## Optional query parameters

This method supports the `$select`[OData query parameter](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [pullPrintPrinter](resources/pullprintprinter) object in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/print/shares/b1c2d3e4-5555-6666-7777-888899990000/pullPrintPrinter
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.pullPrintPrinter",
  "id": "15037699-acf2-2dbb-b20c-897053051345",
  "displayName": "Contoso Pull Print - Building 5",
  "isAcceptingJobs": true,
  "registeredDateTime": "2026-08-03T18:00:05Z",
  "includeAllPrinters": false
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/printershare-list-pullprintprinter?view=graph-rest-1.0&accept=text/markdown)
