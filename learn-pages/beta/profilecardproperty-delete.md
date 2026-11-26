---
ms.date: 2024-09-19T00:00:00.0000000Z
updated_at: 2025-07-28T19:25:00.0000000Z
git_commit_id: a7f3f2d7848a379c55f4e287aa0c276874cd39e5
---

# Delete profileCardProperty - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete the [profileCardProperty](resources/profilecardproperty) object specified by its **directoryPropertyName** from the organization's profile card, and remove any localized customizations for that property.

Note

Profile card properties correspond to attributes in Microsoft Entra ID. Adding an attribute as a **profileCardProperty** to the **profileCardProperties** collection for an organization configures profile cards to display the attribute value. Deleting the **profileCardProperty** from the collection *doesn’t delete the attribute from Microsoft Entra ID*; it deletes the configuration so that profile cards no longer display the attribute value.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PeopleSettings.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json). *People Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
DELETE /admin/people/profileCardProperties/{id}
```

> 
> **Note:** The `/organization/{organizationId}/settings` path is deprecated. Going forward, use the `/admin/people` path.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code. It doesn't return anything in the response body.

## Examples

### Request

The following example shows how to delete the attribute named `Fax` from the profile card for the organization.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/beta/admin/people/profileCardProperties/fax
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/profilecardproperty-delete?view=graph-rest-1.0&accept=text/markdown)
