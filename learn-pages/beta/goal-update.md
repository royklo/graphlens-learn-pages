---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# goal resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Represents a goal in the Planner Unified plans Graph API within a [plan](plan), including its name, status, dates, priority, and notes. See the **status** property for the supported status values.

Inherits from [plannerDelta](plannerdelta).

## Methods

| Method | Return type | Description |
| --- | --- | --- |
| [List](../plan-list-goals) | [goal](goal) collection | Get a list of the goal objects and their properties. |
| [Get](../goal-get) | [goal](goal) | Read the properties and relationships of [goal](goal) object. |
| [List tasks](../goal-list-tasks) | [task](task) collection | Get a list of the task objects and their properties. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| archivalInfo | [plannerArchivalInfo](plannerarchivalinfo) | Information about whether the entity is archived, and when it was archived. |
| capabilities | [goalCapability](goalcapability) | Server-computed, read-only capability flags indicating which optional features are enabled for the entity. |
| createdBy | [identitySet](identityset) | Identity of the user (or application) who created the entity. Read-only. |
| createdDateTime | DateTimeOffset | Date and time the entity was created. The value is represented in ISO 8601 format and is always in UTC time. Read-only. |
| displayName | String | Title of the goal. |
| extensions | [extensionFieldCollection](extensionfieldcollection) | Custom extension field values set on the entity. Supports $select. |
| finishDate | Date | Date the goal is targeted to finish. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| lastModifiedBy | [identitySet](identityset) | Identity of the user (or application) who last modified the entity. Read-only. |
| lastModifiedDateTime | DateTimeOffset | Date and time the entity was last modified. The value is represented in ISO 8601 format and is always in UTC time. Read-only. |
| notes | [itemBody](itembody) | Additional details or notes about the goal. |
| planId | String | ID of the plan that contains the goal. Immutable after creation. |
| priority | Int32 | Priority of the goal. |
| startDate | Date | Date the goal starts. |
| status | plannerGoalStatus | Progress status of the goal. The possible values are: `notStarted`, `onTrack`, `behind`, `atRisk`, `closed`, `unknownFutureValue`. |

## Relationships

| Relationship | Type | Description |
| --- | --- | --- |
| tasks | [task](task) collection | The collection of tasks associated with the goal. Read-only. Nullable. |

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.goal",
  "id": "String (identifier)",
  "displayName": "String",
  "planId": "String",
  "status": "String",
  "priority": "Int32",
  "startDate": "Date",
  "finishDate": "Date",
  "notes": {
    "@odata.type": "microsoft.graph.itemBody"
  },
  "archivalInfo": {
    "@odata.type": "microsoft.graph.plannerArchivalInfo"
  },
  "createdBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "createdDateTime": "String (timestamp)",
  "lastModifiedBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "lastModifiedDateTime": "String (timestamp)",
  "capabilities": {
    "@odata.type": "microsoft.graph.goalCapability"
  },
  "extensions": {
    "@odata.type": "microsoft.graph.extensionFieldCollection"
  }
}
```