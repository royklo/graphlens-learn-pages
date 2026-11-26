---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# historyItem resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

An audit or activity record for a change made to a [plan](plan) or its child entities. `entityId`, `entityType`, `eventType`, and `occurredDateTime` (the primary sort key) are returned by default; the acting identity and before/after state are opt-in via $select.

Inherits from [plannerDelta](plannerdelta).

## Methods

History items are service-generated audit records. The API doesn't expose standalone create, update, or delete operations for these records.

| Method | Return type | Description |
| --- | --- | --- |
| [List](../plan-list-historyitems) | [historyItem](historyitem) collection | Get a list of the historyItem objects and their properties. |
| [Get](../historyitem-get) | [historyItem](historyitem) | Read the properties and relationships of [historyItem](historyitem) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| actor | [identitySet](identityset) | Identity of the user (or application) that performed the change. |
| entityId | String | ID of the entity the history item describes. |
| entityType | historyEntityType | Type of the entity the history item describes. The possible values are: `task`, `unknownFutureValue`. |
| eventType | historyEventType | Type of the change event that occurred. The possible values are: `created`, `updated`, `deleted`, `undeleted`, `moved`, `unknownFutureValue`. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| newData | String | Serialized representation of the entity state after the change. |
| occurredDateTime | DateTimeOffset | Date and time the change occurred. Read-only. |
| oldData | String | Serialized representation of the entity state before the change. |
| planId | String | ID of the plan the change occurred in. |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.historyItem",
  "id": "String (identifier)",
  "planId": "String",
  "entityId": "String",
  "entityType": "String",
  "eventType": "String",
  "occurredDateTime": "String (timestamp)",
  "actor": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "oldData": "String",
  "newData": "String"
}
```