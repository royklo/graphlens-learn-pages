---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# dependency resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Represents a dependency constraint between two items, such as [tasks](task), in a [plan](plan). The **sourceItemId** and **targetItemId** properties identify the dependency endpoints.

Inherits from [plannerDelta](plannerdelta).

## Methods

| Method | Return type | Description |
| --- | --- | --- |
| [List](../plan-list-dependencies) | [dependency](dependency) collection | Get a list of the dependency objects and their properties. |
| [Get](../dependency-get) | [dependency](dependency) | Read the properties and relationships of [dependency](dependency) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| archivalInfo | [plannerArchivalInfo](plannerarchivalinfo) | Information about whether the entity is archived, and when it was archived. |
| constraint | dependencyType | The kind of dependency constraint between the source and target items. The possible values are: `sourceFinishDrivesTargetStart`, `sourceStartDrivesTargetStart`, `sourceFinishDrivesTargetFinish`, `targetStartDrivesSourceFinish`, `unknownFutureValue`. |
| creationInfo | [creationInfo](creationinfo) | Read-only creation metadata for the entity. |
| extensions | [extensionFieldCollection](extensionfieldcollection) | Custom extension field values set on the entity. Supports $select. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| lastModifiedBy | [identitySet](identityset) | Identity of the user (or application) who last modified the entity. Read-only. |
| lastModifiedDateTime | DateTimeOffset | Date and time the entity was last modified. The value is represented in ISO 8601 format and is always in UTC time. Read-only. |
| sourceItemId | String | ID of the source item in the dependency. Immutable after creation. |
| targetItemId | String | ID of the target item in the dependency. Immutable after creation. |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.dependency",
  "id": "String (identifier)",
  "sourceItemId": "String",
  "targetItemId": "String",
  "constraint": "String",
  "creationInfo": {
    "@odata.type": "microsoft.graph.creationInfo"
  },
  "archivalInfo": {
    "@odata.type": "microsoft.graph.plannerArchivalInfo"
  },
  "lastModifiedBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "lastModifiedDateTime": "String (timestamp)",
  "extensions": {
    "@odata.type": "microsoft.graph.extensionFieldCollection"
  }
}
```