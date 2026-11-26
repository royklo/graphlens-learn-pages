---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# userAssignment resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Represents the assignment of a user to a [task](task). The assignee identity (`user`) is returned by default; `assignedBy` and `assignedDateTime` require $select.

To assign users when creating a task, supply **userAssignments** in the [Create task](../planner-post-tasks_v2) request. The service supplies the assignment audit fields.

Inherits from [plannerDelta](plannerdelta).

## Methods

| Method | Return type | Description |
| --- | --- | --- |
| [List](../task-list-userassignments) | [userAssignment](userassignment) collection | Get a list of the userAssignment objects and their properties. |
| [Get](../userassignment-get) | [userAssignment](userassignment) | Read the properties and relationships of [userAssignment](userassignment) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| assignedBy | [identitySet](identityset) | Identity of the user (or application) that made the assignment. Read-only. |
| assignedDateTime | DateTimeOffset | Date and time the assignment was made. Read-only. |
| capabilities | [userAssignmentCapability](userassignmentcapability) | Server-computed, read-only capability flags indicating which optional features are enabled for the entity. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| user | [identity](identity) | Identity of the user assigned to the task. |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.userAssignment",
  "id": "String (identifier)",
  "user": {
    "@odata.type": "microsoft.graph.identity"
  },
  "assignedBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "assignedDateTime": "String (timestamp)",
  "capabilities": {
    "@odata.type": "microsoft.graph.userAssignmentCapability"
  }
}
```