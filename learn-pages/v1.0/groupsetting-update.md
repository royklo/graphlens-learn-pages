---
ms.date: 2024-03-06T00:00:00.0000000Z
updated_at: 2026-07-15T00:40:00.0000000Z
git_commit_id: 7d874a6415281b01babcf6c5cb965b2fd7e70376
---

# Update groupSetting - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of a [groupSetting](resources/groupsetting) object for tenant-wide [group](resources/group) settings or a specific group setting.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

The following tables show the least privileged permission or permissions required to call this API on each supported resource type. Follow [best practices](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions) to request least privileged permissions. For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

### For all settings *except* the Consent Policy Settings object

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | GroupSettings.ReadWrite.All | Directory.ReadWrite.All, Policy.ReadWrite.Authorization |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | GroupSettings.ReadWrite.All | Directory.ReadWrite.All, Policy.ReadWrite.Authorization |

### For the Consent Policy Settings object

The following permissions are required to update the "Consent Policy Settings" **directorySetting** object.

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | GroupSettings.ReadWrite.All | Directory.ReadWrite.All, Policy.ReadWrite.Authorization |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | GroupSettings.ReadWrite.All | Directory.ReadWrite.All, Policy.ReadWrite.Authorization |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Read basic properties on setting templates and settings - *Microsoft Entra Joined Device Local Administrator*, *Directory Readers*, *Global Reader*
- Manage all group/directory settings - *Directory Writers*
- Manage global and local settings for groups; manage `Group.Unified.Guest` and `Group.Unified` settings - *Groups Administrator*
- Update `Password Rule Settings` - *Authentication Policy Administrator*
- Update settings, Read basic properties on setting templates and settings - *User Administrator*

When an app is granted delegated *Directory.Read.All* or *Directory.ReadWrite.All* permissions, the signed-in user only needs the default member role. No additional Microsoft Entra role is required. The Microsoft Entra roles listed above are required only when the calling app is granted a more limited delegated permission, such as *GroupSettings.Read.All*. In that case, the signed-in user must hold one of the listed roles.

## HTTP request

Update a tenant-wide setting.

```http
PATCH /groupSettings/{groupSettingId}
```

Update a group-specific setting.

```http
PATCH /groups/{groupId}/settings/{groupSettingId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | {token}. Required. |
| Content-Type | application/json |

## Request body

In the request body, supply the values for relevant fields that should be updated.

| Property | Type | Description |
| --- | --- | --- |
| values | [settingValue](resources/settingvalue) collection | The updated set of values. You must include the entire collection set. You cannot update a single set of values. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Example 1: Update a tenant-wide group setting

In this example, `84af2ca5-c274-41bf-86e4-6e374ec4def6` is the identifier of the tenant-wide **groupSetting** object.

#### Request

# [HTTP](#tab/http)
```msgraph
PATCH https://graph.microsoft.com/v1.0/groupSettings/84af2ca5-c274-41bf-86e4-6e374ec4def6
Content-type: application/json

{
    "values": [
        {
            "name": "AllowToAddGuests",
            "value": "false"
        }
    ]
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Update a specific group setting

In this example, `0167b5af-f3d1-4910-82d2-398747fa381c` is the identifier of the group, and `fa6df613-159b-4f94-add2-7093f961900b` is the identifier of the groupSetting object.

#### Request

# [HTTP](#tab/http)
```msgraph
PATCH https://graph.microsoft.com/v1.0/groups/0167b5af-f3d1-4910-82d2-398747fa381c/settings/fa6df613-159b-4f94-add2-7093f961900b
Content-type: application/json

{
  "values": [
    {
      "name": "AllowToAddGuests",
      "value": "true"
    }
  ]
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

Use the `Group.Security` template (`d209f6fa-3839-4d70-b83f-60b1c64d0e8f`) to enable MIP sensitivity labels for all cloud security groups and keep the preexisting setting for `AllowToAddGuests`. You must have already [created a **groupSetting** object](group-post-settings) from this template; replace the identifier in the URL with the ID of the existing **groupSetting** object.

Note

This feature requires a Microsoft Entra ID P1 license.

#### Request

# [HTTP](#tab/http)
```msgraph
PATCH https://graph.microsoft.com/v1.0/groupSettings/{groupSettingId}
Content-type: application/json

{
    "values": [
        {
            "name": "EnableMIPLabels",
            "value": "true"
        }
    ]
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```