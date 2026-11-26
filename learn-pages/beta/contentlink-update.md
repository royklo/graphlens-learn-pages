---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# contentLink resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

A URL with a display label, attached to a [plan](plan) or [task](task). `displayName` is the label and `webUrl` is the destination URL, both returned by default; preview, icon, and content-type metadata are opt-in.

Inherits from [plannerDelta](plannerdelta).

## Methods

To create links with their parent, use a deep insert in [Create plan](../planner-post-plans_v2) or [Create task](../planner-post-tasks_v2). This doesn't imply standalone create or update support.

| Method | Return type | Description |
| --- | --- | --- |
| [List](../task-list-links) | [contentLink](contentlink) collection | Get a list of the contentLink objects and their properties. |
| [Get](../contentlink-get) | [contentLink](contentlink) | Read the properties and relationships of [contentLink](contentlink) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| capabilities | [contentLinkCapability](contentlinkcapability) | Server-computed, read-only capability flags indicating which optional features are enabled for the entity. |
| createdBy | [identitySet](identityset) | Identity of the user (or application) who created the entity. Read-only. |
| displayName | String | Display label for the link. |
| extensions | [extensionFieldCollection](extensionfieldcollection) | Custom extension field values set at creation. Can't be changed afterward. Supports $select. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| lastModifiedBy | [identitySet](identityset) | Identity of the user (or application) who last modified the entity. Read-only. |
| lastModifiedDateTime | DateTimeOffset | Date and time the entity was last modified. The value is represented in ISO 8601 format and is always in UTC time. Read-only. |
| linkType | contentLinkType | Type of content the link points to. Required at creation and immutable afterward. The possible values are: `documentReference`, `webReference`, `unknownFutureValue`. |
| webUrl | String | URL the link points to. Required at creation and immutable afterward. |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.contentLink",
  "id": "String (identifier)",
  "displayName": "String",
  "linkType": "String",
  "webUrl": "String",
  "createdBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "lastModifiedBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "lastModifiedDateTime": "String (timestamp)",
  "capabilities": {
    "@odata.type": "microsoft.graph.contentLinkCapability"
  },
  "extensions": {
    "@odata.type": "microsoft.graph.extensionFieldCollection"
  }
}
```