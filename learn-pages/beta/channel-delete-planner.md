---
ms.date: 2025-01-15T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# teamsChannelPlanner resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Provides access to Planner resources for a Teams shared [channel](channel). This resource doesn't contain any usable properties.

Inherits from [entity](entity).

## Methods

| Method | Return Type | Description |
| --- | --- | --- |
| [List plans](../teamschannelplanner-list-plans) | [plannerPlan](plannerplan) collection | Get a list of [plannerPlan](plannerplan) objects owned by a shared [channel](channel) in Teams. |
| [List plans (Planner Unified plans Graph API)](../teamschannelplanner-list-plans_v2) | [plan](plan) collection | Get a list of the [plan](plan) objects owned by the Teams channel. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| id | String | The unique identifier for the **teamsChannelPlanner** object. Read-only. Inherited from [entity](entity). |

## Relationships

| Relationship | Type | Description |
| --- | --- | --- |
| plans | [plannerPlan](plannerplan) collection | A collection of [plannerPlan](plannerplan) objects owned by the Teams channel. Currently, only shared channels are supported. Read-only. Nullable. |
| plans\_v2 | [plan](plan) collection | Read-only. Nullable. The collection of plans in the Planner Unified plans Graph API owned by the Teams channel. Currently, only shared channels are supported. |

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "id": "String (identifier)"
}
```