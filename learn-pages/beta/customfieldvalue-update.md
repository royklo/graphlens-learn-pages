---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# customFieldValue resource type (planner) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

The value of a [customFieldDefinition](customfielddefinition) set on a [task](task). `customFieldDefinitionId` references the owning plan's custom field definition.

Inherits from [plannerDelta](plannerdelta).

## Methods

| Method | Return type | Description |
| --- | --- | --- |
| [List](../task-list-customfieldvalues) | [customFieldValue](customfieldvalue) collection | Get a list of the customFieldValue objects and their properties. |
| [Get](../customfieldvalue-get) | [customFieldValue](customfieldvalue) | Read the properties and relationships of [customFieldValue](customfieldvalue) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| customFieldDefinitionId | String | ID of the customFieldDefinition this value is for. Immutable after creation. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| value | String | The value of the custom field, formatted according to the field's valueType. |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.customFieldValue",
  "id": "String (identifier)",
  "customFieldDefinitionId": "String",
  "value": "String"
}
```