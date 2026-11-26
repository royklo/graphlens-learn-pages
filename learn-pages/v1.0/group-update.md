---
ms.date: 2026-07-27T00:00:00.0000000Z
updated_at: 2026-08-01T00:52:00.0000000Z
git_commit_id: 0344c8596a4f690110968f4aafa1539a4a13c6df
---

# Update group - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Update the properties of a [group](resources/group) object.

Note

When you use `members@odata.bind` to add members via `PATCH`, this request might have replication delays for groups that were recently created. It can take a short time for the group object to fully replicate across Microsoft Entra ID directory replicas. During this window, requests to add members to the group might return a `400 Bad Request` error with the message: *"The source resource object or one of the objects being referenced don't exist."*

To mitigate this behavior:

- **Retry after a brief delay** — wait a few seconds and retry the request. The delay is typically brief.

For more information, see [Designing for Eventual Consistency for Microsoft Entra](https://devblogs.microsoft.com/identity/designing-for-eventual-consistency-for-microsoft-entra/).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Group-NestingSupport.ReadWrite.All | Directory.ReadWrite.All, Group-PreferredDataLocation.ReadWrite.All, Group.ManageProtection.All, Group.ReadWrite.All, HardDeletionSetting.ReadWrite.Enable |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Group-NestingSupport.ReadWrite.All | Directory.ReadWrite.All, Group-PreferredDataLocation.ReadWrite.All, Group.ManageProtection.All, Group.ReadWrite.All, HardDeletionSetting.ReadWrite.Enable |

### Permissions for specific scenarios

- *Group-NestingSupport.ReadWrite.All* is the least privileged permission to update the **disableNesting** property.
- *Group.ManageProtection.All* delegated permission is the least privileged permission to update the **assignedLabels** property for cloud security groups. App-only scenarios aren't supported.

## HTTP request

```http
PATCH /groups/{id}
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply *only* the values for properties that should be updated. Existing properties that are not included in the request body will maintain their previous values or be recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| allowExternalSenders | Boolean | Default is `false`. Indicates whether people external to the organization can send messages to the group. |
| assignedLabels | [assignedLabel](resources/assignedlabel) collection | The list of sensitivity label pairs (label ID, label name) associated with a Microsoft 365 group or a cloud security group. Requires a Microsoft Entra ID P1 license. This property can be specified during group creation or update. However, for cloud security groups, it's immutable once set. <br>- For Microsoft 365 groups, this property can be updated only in delegated scenarios where the caller requires both the Microsoft Graph permission and [a supported administrator role](/en-us/purview/get-started-with-sensitivity-labels#permissions-required-to-create-and-manage-sensitivity-labels).<br>- *Group.ManageProtection.All* delegated permission is the least privileged permission to update this property for cloud security groups. App-only scenarios aren't supported.<br>- See [Key differences from Microsoft 365 group labeling](/en-us/entra/identity/users/groups-sensitivity-labels#key-differences-from-microsoft-365-group-labeling) to learn more about managing this property for Microsoft 365 vs. cloud security groups. |
| autoSubscribeNewMembers | Boolean | Default is `false`. Indicates whether new members added to the group will be auto-subscribed to receive email notifications. **autoSubscribeNewMembers** can't be `true` when **subscriptionEnabled** is set to `false` on the group. |
| description | String | An optional description for the group. |
| displayName | String | The display name for the group. This property is required when a group is created and it cannot be cleared during updates. |
| mailNickname | String | The mail alias for the group, unique for Microsoft 365 groups in the organization. Maximum length is 64 characters. This property can contain only characters in the [ASCII character set 0 - 127](/en-us/office/vba/language/reference/user-interface-help/character-set-0127) except the following: ` @ () \ [] " ; : . <> , SPACE`. |
| preferredDataLocation | String | The preferred data location for the Microsoft 365 group. To update this property, the calling user must be assigned at least one of the following Microsoft Entra roles: <br>- User Account Administrator<br>- Directory Writer<br>- Exchange Administrator<br>- SharePoint Administrator<br><br>For more information about this property, see [OneDrive Online Multi-Geo](/en-us/sharepoint/dev/solution-guidance/multigeo-introduction). |
| securityEnabled | Boolean | Specifies whether the group is a security group. |
| uniqueName | String | The unique identifier that can be assigned to a group and used as an alternate key. Can updated only if `null` and is immutable once set. |
| visibility | String | Specifies the visibility of a Microsoft 365 group. The possible values are: **Private**, **Public**, or empty (which is interpreted as **Public**). |

Important

- To update these properties (**accessType**, **allowExternalSenders**, **autoSubscribeNewMembers**, **hideFromAddressLists**, **hideFromOutlookClients**, **isFavorite**, **isSubscribedByMail**, **unseenConversationsCount**, **unseenCount**, **unseenMessagesCount**), you must:
    - Specify them in their own PATCH request without including other properties from the previous table
    - Have the Group.ReadWrite.All permission (*Directory.ReadWrite.All* is not supported for these properties)
- Only a subset of the group API that pertains to core group administration and management supports application and delegated permissions. All other members of the group API, including updating **autoSubscribeNewMembers**, support only delegated permissions.
- The rules for updating mail-enabled security groups in Microsoft Exchange Server can be complex; to learn more, see [Manage mail-enabled security groups in Exchange Server](/en-us/Exchange/recipients/mail-enabled-security-groups).
- Application permissions are not supported when updating assignedLabels. *Group.ManageProtection.All* is the least privileged permission to update **assignedLabels** for cloud security groups.

### Manage extensions and associated data

Use this API to manage the [directory, schema, and open extensions](/en-us/graph/extensibility-overview) and their data for groups, as follows:

- Add, update and store data in the extensions for an existing group.
- For directory and schema extensions, remove any stored data by setting the value of the custom extension property to `null`. For open extensions, use the [Delete open extension](/en-us/graph/api/opentypeextension-delete) API.

## Response

If successful, this method returns a `204 No Content` response code—except a `200 OK` response code when updating the following properties: **accessType**, **allowExternalSenders**, **autoSubscribeNewMembers**, **hideFromAddressLists**, **hideFromOutlookClients**, **isFavorite**, **isSubscribedByMail**, **unseenConversationsCount**, **unseenCount**, **unseenMessagesCount**.

### Errors

| Status code | Error code | Error message | Description |
| --- | --- | --- | --- |
| `400 Bad Request` | `Request_BadRequest` | "The source resource object or one of the objects being referenced don't exist." | The group was recently created and hasn't fully replicated across all directory replicas. This error is specific to link-write operations (adding members via `members@odata.bind`). Retry the request after a brief delay. |

## Example

The following example shows how to update a group.

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/v1.0/groups/0d09007d-45b2-458c-b180-880dde3a302e
Content-type: application/json

{
  "description": "Library Assist - ADC",
  "displayName": "Library Assist - ADC",
  "mailNickname": "library-help-adc"
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/group-update?view=graph-rest-beta&accept=text/markdown)
