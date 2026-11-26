---
ms.date: 2024-05-23T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# planner resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

The **planner** resource is the entry point for the Planner object model. It returns a singleton **planner** resource. It doesn't contain any usable properties.

## Methods

| Method | Return Type | Description |
| --- | --- | --- |
| [Create bucket](../planner-post-buckets) | [plannerBucket](plannerbucket) | Create a new **plannerBucket** by posting to the buckets collection. |
| [Create plan](../planner-post-plans) | [plannerPlan](plannerplan) | Create a new **plannerPlan** by posting to the plans collection. |
| [Create roster](../planner-post-rosters) | [plannerRoster](plannerroster) | Create a new **plannerRoster** by posting to rosters collection. |
| [Create task](../planner-post-tasks) | [plannerTask](plannertask) | Create a new **plannerTask** by posting to the tasks collection. |
| [List plans (Planner Unified plans Graph API)](../planner-list-plans_v2) | [plan](plan) collection | Get a list of the [plan](plan) objects and their properties. |
| [Create plan (Planner Unified plans Graph API)](../planner-post-plans_v2) | [plan](plan) | Create a new [plan](plan) object. |
| [List tasks (Planner Unified plans Graph API)](../planner-list-tasks_v2) | [task](task) collection | Get a list of the [task](task) objects and their properties. |
| [Create task (Planner Unified plans Graph API)](../planner-post-tasks_v2) | [task](task) | Create a new [task](task) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| id | String | Read-only. Identifier of the **planner** resource. |

## Relationships

| Relationship | Type | Description |
| --- | --- | --- |
| buckets | [plannerBucket](plannerbucket) collection | Read-only. Nullable. Returns a collection of the specified buckets |
| goals | [plannerGoal](plannergoal) collection | Read-only. Nullable. Returns a collection of the specified goals |
| plans | [plannerPlan](plannerplan) collection | Read-only. Nullable. Returns a collection of the specified plans |
| plans\_v2 | [plan](plan) collection | Read-only. Nullable. The collection of plans in the Planner Unified plans Graph API. |
| rosters | [plannerRoster](plannerroster) collection | Read-only. Nullable. Returns a collection of the specified rosters |
| tasks | [plannerTask](plannertask) collection | Read-only. Nullable. Returns a collection of the specified tasks |
| tasks\_v2 | [task](task) collection | Read-only. Nullable. The collection of tasks in the Planner Unified plans Graph API. |

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "id": "String (identifier)"
}

```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/resources/planner?view=graph-rest-1.0&accept=text/markdown)
