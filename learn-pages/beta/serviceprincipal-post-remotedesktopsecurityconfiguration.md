---
ms.date: 2026-01-02T00:00:00.0000000Z
updated_at: 2026-04-17T00:35:00.0000000Z
git_commit_id: 1446a8529bfea4c0a4297cca0bdfc115e9beba53
---

# Create remoteDesktopSecurityConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new remoteDesktopSecurityConfiguration object on the servicePrincipal. Use this configuration to enable the Microsoft Entra ID [Remote Desktop Services (RDS) authentication protocol](/en-us/openspecs/windows_protocols/ms-rdpbcgr/dc43f040-d75d-49a9-90c6-0c9999281136) to authenticate a user to [Microsoft Entra joined](/en-us/azure/active-directory/devices/concept-directory-join) or [Microsoft Entra hybrid joined](/en-us/azure/active-directory/devices/concept-hybrid-join) devices.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Application-RemoteDesktopConfig.ReadWrite.All | Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Application-RemoteDesktopConfig.ReadWrite.All | Directory.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be an owner or member of the group or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Application Administrator
- Cloud Application Administrator

## HTTP request

You can address the service principal using either its **id** or **appId**. **id** and **appId** are referred to as the **Object ID** and **Application (Client) ID**, respectively, in app registrations in the Microsoft Entra admin center.

```http
POST /servicePrincipals/{id}/remoteDesktopSecurityConfiguration
POST /servicePrincipals(appId='{appId}')/remoteDesktopSecurityConfiguration
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [remoteDesktopSecurityConfiguration](resources/remotedesktopsecurityconfiguration) object.

You can specify the following properties when creating a **remoteDesktopSecurityConfiguration**.

| Property | Type | Description |
| --- | --- | --- |
| isRemoteDesktopProtocolEnabled | Boolean | Whether new Microsoft Entra ID [Remote Desktop Services (RDS) authentication protocol](/en-us/openspecs/windows_protocols/ms-rdpbcgr/dc43f040-d75d-49a9-90c6-0c9999281136) to authenticate a user to [Microsoft Entra joined](/en-us/azure/active-directory/devices/concept-directory-join) or [Microsoft Entra hybrid joined](/en-us/azure/active-directory/devices/concept-hybrid-join) devices over RDP is enabled or not. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [remoteDesktopSecurityConfiguration](resources/remotedesktopsecurityconfiguration) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/servicePrincipals/00af5dfb-85da-4b41-a677-0c6b86dd34f8/remoteDesktopSecurityConfiguration
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.remoteDesktopSecurityConfiguration",
  "isRemoteDesktopProtocolEnabled": true
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.remoteDesktopSecurityConfiguration",
  "id": "ca738153-c98a-f822-a7d1-5a6e1058462b",
  "isRemoteDesktopProtocolEnabled": true
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/serviceprincipal-post-remotedesktopsecurityconfiguration?view=graph-rest-1.0&accept=text/markdown)
