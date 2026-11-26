---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# customChoiceOption resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

A selectable option for a single-choice or multiple-choice [customFieldDefinition](customfielddefinition), contained under its `choiceOptions` collection.

Inherits from [plannerDelta](plannerdelta).

## Methods

| Method | Return type | Description |
| --- | --- | --- |
| [List](../customfielddefinition-list-choiceoptions) | [customChoiceOption](customchoiceoption) collection | Get a list of the customChoiceOption objects and their properties. |
| [Get](../customchoiceoption-get) | [customChoiceOption](customchoiceoption) | Read the properties and relationships of [customChoiceOption](customchoiceoption) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | Display text of the choice option. |
| extensions | [extensionFieldCollection](extensionfieldcollection) | Custom extension field values set on the entity. Supports $select. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.customChoiceOption",
  "id": "String (identifier)",
  "displayName": "String",
  "extensions": {
    "@odata.type": "microsoft.graph.extensionFieldCollection"
  }
}
```