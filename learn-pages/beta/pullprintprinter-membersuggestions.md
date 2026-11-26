---
ms.date: 2026-08-05T00:00:00.0000000Z
updated_at: 2026-11-24T00:41:00.0000000Z
git_commit_id: c1767d726b9b68c43ca280c570bb50c6ddd12060
---

# pullPrintPrinter: memberSuggestions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [printer](resources/printer) objects that are eligible candidates to become member printers of a [pullPrintPrinter](resources/pullprintprinter).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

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
GET /print/pullPrintPrinters/{pullPrintPrinterId}/memberSuggestions
```

## Optional query parameters

This method supports the `$filter`, `$orderby`, `$select`, and `$top`[OData query parameters](/en-us/graph/query-parameters) to help customize the response. If more results are available, the response includes a **@odata.nextLink** URL.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a collection of [printer](resources/printer) objects in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/print/pullPrintPrinters/15037699-acf2-2dbb-b20c-897053051345/memberSuggestions
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.printer",
      "id": "d5f2a1b0-1111-2222-3333-444455556666",
      "displayName": "Contoso Printer - Building 5, Floor 2",
      "manufacturer": "Contoso",
      "model": "C9000",
      "printerProvidedReleaseSupport": {
        "isPullPrintEnabled": true,
        "jobReleaseMethods": "badge,biometrics"
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/pullprintprinter-membersuggestions?view=graph-rest-1.0&accept=text/markdown)
