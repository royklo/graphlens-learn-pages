---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# checklistItemV4 resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

A checklist item on a [task](task), consisting of a title and a checked/unchecked state. `isChecked` is the only default beyond the universal `displayName`.

Inherits from [plannerDelta](plannerdelta).

## Methods

To create checklist items with a task, use a [deep insert](../planner-post-tasks_v2). This resource doesn't expose a standalone create or update operation.

| Method | Return type | Description |
| --- | --- | --- |
| [List](../task-list-checklist) | [checklistItemV4](checklistitemv4) collection | Get a list of the checklistItemV4 objects and their properties. |
| [Get](../checklistitemv4-get) | [checklistItemV4](checklistitemv4) | Read the properties and relationships of [checklistItemV4](checklistitemv4) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| capabilities | [checklistCapability](checklistcapability) | Server-computed, read-only capability flags indicating which optional features are enabled for the entity. |
| completedBy | [identitySet](identityset) | Identity of the user who checked the checklist item. |
| completedDateTime | DateTimeOffset | Date and time the checklist item was checked. |
| createdBy | [identitySet](identityset) | Identity of the user (or application) who created the entity. Read-only. |
| displayName | String | Title of the checklist item. |
| extensions | [extensionFieldCollection](extensionfieldcollection) | Custom extension field values set on the entity. Supports $select. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| isChecked | Boolean | Indicates whether the checklist item is checked (completed). |
| lastModifiedBy | [identitySet](identityset) | Identity of the user (or application) who last modified the entity. Read-only. |
| lastModifiedDateTime | DateTimeOffset | Date and time the entity was last modified. The value is represented in ISO 8601 format and is always in UTC time. Read-only. |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.checklistItemV4",
  "id": "String (identifier)",
  "displayName": "String",
  "isChecked": "Boolean",
  "createdBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "lastModifiedBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "lastModifiedDateTime": "String (timestamp)",
  "completedBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "completedDateTime": "String (timestamp)",
  "capabilities": {
    "@odata.type": "microsoft.graph.checklistCapability"
  },
  "extensions": {
    "@odata.type": "microsoft.graph.extensionFieldCollection"
  }
}
```