---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# categoryDefinition resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

A named category that can be applied to [tasks](task) in a [plan](plan). It has no defaults beyond the universal property set.

Inherits from [plannerDelta](plannerdelta).

## Methods

| Method | Return type | Description |
| --- | --- | --- |
| [Read plan categories](../planview-list-categories) | [plan](plan) | Read a plan with its category definitions expanded. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| capabilities | [categoryDefinitionCapability](categorydefinitioncapability) | Server-computed, read-only capability flags indicating which optional features are enabled for the entity. |
| displayName | String | Name of the category. |
| extensions | [extensionFieldCollection](extensionfieldcollection) | Custom extension field values set on the entity. Supports $select. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.categoryDefinition",
  "id": "String (identifier)",
  "displayName": "String",
  "capabilities": {
    "@odata.type": "microsoft.graph.categoryDefinitionCapability"
  },
  "extensions": {
    "@odata.type": "microsoft.graph.extensionFieldCollection"
  }
}
```