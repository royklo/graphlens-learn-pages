---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# Get resourcePolicyConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Read the tenant-wide [resourcePolicyConfiguration](resources/resourcepolicyconfiguration) singleton.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyConfiguration.Read.All | ResourcePolicyConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyConfiguration.Read.All | ResourcePolicyConfiguration.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Reader* is the least privileged role supported for this operation.

## HTTP request

```http
GET /admin/resourcePolicy/configuration
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body.

## Response

If successful, this method returns `200 OK` and a [resourcePolicyConfiguration](resources/resourcepolicyconfiguration) object in the response body.

## Examples

### Request

```http
GET https://graph.microsoft.com/beta/admin/resourcePolicy/configuration
```

### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.resourcePolicyConfiguration",
  "@odata.etag": "\"81c7c027-5530-4cd8-a915-110813a315ed\"",
  "privilegedReadSetting": {
    "appId": "47f68495-2543-41f3-85cd-bfa4da6c615a"
  },
  "lastModifiedDateTime": "2026-10-22T12:10:00Z"
}
```