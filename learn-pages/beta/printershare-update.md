---
ms.date: 2024-06-07T00:00:00.0000000Z
updated_at: 2026-11-20T00:41:00.0000000Z
git_commit_id: fb4bbe1cad7c29e6a20ceaf54212d74d470135db
---

# Update printershare - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a printer share. This method can be used to swap [printers](resources/printer).

For example, if a physical printer device breaks, an administrator can register a new [printer](resources/printer) device and update this [printerShare](resources/printershare) to point to the new printer without requiring users to take any action.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PrinterShare.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
PATCH /print/shares/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-type | application/json. Required. |

## Request body

In the request body, supply the values for relevant [printerShare](resources/printershare) fields to be updated. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values. For best performance, don't include existing values that haven't changed.

The following table lists the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| allowAllUsers | Boolean | If `true`, all users and groups are granted access to this printer share. This property supersedes the allow lists defined by the **allowedUsers** and **allowedGroups** navigation properties. |
| displayName | String | The name of the printer share that print clients should display. |
| holdJobsForSecureRelease | Boolean | Indicates whether print jobs sent to this printer share are held in the cloud until a user releases them at the printer. Set to `true` to enable secure release. Optional. |
| printer | microsoft.graph.printer | The printer that this printer share is related to. Use the `printer@odata.bind` syntax as shown in the following example to update which printer this printer share is associated with. |

Note

If the **printer** property is updated, other properties can't be updated in the same request.

## Response

If successful, this method returns a `200 OK` response code and an updated [printerShare](resources/printershare) object in the response body.

## Examples

### Example 1: Update the printer associated with a share

The following example shows how to update the printer associated with a share.

#### Request

The following example shows a request.

```http
PATCH https://graph.microsoft.com/beta/print/shares/d837c17b-3296-4384-a053-828d56e10f50
Content-type: application/json

{
  "printer@odata.bind": "https://graph.microsoft.com/beta/print/printers/d5f2a1b0-1111-2222-3333-444455556666"
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#print/shares/$entity",
  "id": "d837c17b-3296-4384-a053-828d56e10f50",
  "displayName": "ShareName",
  "createdDateTime": "2020-02-04T00:00:00.0000000Z",
  "isAcceptingJobs": true,
  "allowAllUsers": true,
  "status": {
    "state": "stopped",
    "details": ["disconnected"],
    "description": ""
  }
}
```

### Example 2: Enable secure release

The following example enables secure release for a printer share.

#### Request

The following example shows a request.

```http
PATCH https://graph.microsoft.com/beta/print/shares/b1c2d3e4-5555-6666-7777-888899990000
Content-Type: application/json

{
  "holdJobsForSecureRelease": true
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "b1c2d3e4-5555-6666-7777-888899990000",
  "displayName": "Contoso Printer - Building 5, Floor 2",
  "holdJobsForSecureRelease": true
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/printershare-update?view=graph-rest-1.0&accept=text/markdown)
