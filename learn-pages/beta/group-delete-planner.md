---
ms.date: 2024-05-23T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# plannerGroup resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

The **plannerGroup** resource provides access to Planner resources for a [group](group). It doesn't contain any usable properties.

## Methods

| Method | Return Type | Description |
| --- | --- | --- |
| [List group's plans](../plannergroup-list-plans) | [plannerPlan](plannerplan) collection | Get a **plannerPlan** object collection. |
| [List plans (Planner Unified plans Graph API)](../plannergroup-list-plans_v2) | [plan](plan) collection | Get a list of the [plan](plan) objects owned by the group. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| id | String | Read-only. Identifier of the **plannerGroup** |

## Relationships

| Relationship | Type | Description |
| --- | --- | --- |
| plans | [plannerPlan](plannerplan) collection | Read-only. Nullable. Returns the [plannerPlans](plannerplan) owned by the group. |
| plans\_v2 | [plan](plan) collection | Read-only. Nullable. The collection of plans in the Planner Unified plans Graph API owned by the group. |

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "id": "String (identifier)"
}

```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/resources/plannergroup?view=graph-rest-1.0&accept=text/markdown)
