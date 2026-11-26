---
ms.date: 2024-10-25T00:00:00.0000000Z
updated_at: 2026-05-19T00:43:00.0000000Z
git_commit_id: f9adaa163d2a616d8ce45266eda1b098ed1eabc9
---

# Create registeredOwner - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Add a user as a registered owner of the device.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Directory.AccessAsUser.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Intune Administrator
- Windows 365 Administrator

## HTTP request

You can address the device using either its **id** or **deviceId**.

```http
POST /devices/{id}/registeredOwners/$ref
POST /devices(deviceId='{deviceId}')/registeredOwners/$ref
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply a JSON representation of [directoryObject](resources/directoryobject) object.

## Response

If successful, this method returns a `204 No Content` response code.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/devices/{id}/registeredOwners/$ref
Content-type: application/json

{
  "@odata.id": "https://graph.microsoft.com/v1.0/directoryObjects/{id}"
}
```

---

In the request body, supply a JSON representation of [directoryObject](resources/directoryobject) object.

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 204 No content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/device-post-registeredowners?view=graph-rest-beta&accept=text/markdown)
