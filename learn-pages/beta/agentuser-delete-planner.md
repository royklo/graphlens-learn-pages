---
ms.date: 2024-05-23T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# plannerUser resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Provides access to Planner resources for a [user](user).

## Methods

| Method | Return Type | Description |
| --- | --- | --- |
| [List user's assigned tasks](../planneruser-list-tasks) | [plannerTask](plannertask) collection | Get the [plannerTasks](plannertask) assigned to the user. |
| [List user's My Day tasks](../planneruser-list-mydaytasks) | [plannerTask](plannertask) collection | Get the [plannerTasks](plannertask) to be shown in the user's MyDay view. |
| [List user's favorite plans](../planneruser-list-favoriteplans) | [plannerPlan](plannerplan) collection | Get the [plannerPlans](plannerplan) marked as favorite by the user. |
| [List user's recent plans](../planneruser-list-recentplans) | [plannerPlan](plannerplan) collection | Get the [plannerPlans](plannerplan) recently viewed by the user. |
| [List user's plans in rosters](../planneruser-list-rosterplans) | [plannerPlan](plannerplan) collection | Get the [plannerPlans](plannerplan) contained by the [plannerRosters](plannerroster) that the user is a member. |
| [Update user's settings](../planneruser-update) | [plannerUser](planneruser) | Update a **plannerUser** object. |
| [List plans (Planner Unified plans Graph API)](../planneruser-list-plans_v2) | [plan](plan) collection | Get a list of the [plan](plan) objects associated with the user. |
| [List tasks (Planner Unified plans Graph API)](../planneruser-list-tasks_v2) | [task](task) collection | Get a list of the [task](task) objects assigned to the user. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| favoritePlanReferences | [plannerFavoritePlanReferenceCollection](plannerfavoriteplanreferencecollection) | A collection that contains the references to the plans that the user marked as favorites. |
| id | String | Read-only. Unique identifier for the **plannerUser** object. |
| recentPlanReferences | [plannerRecentPlanReferenceCollection](plannerrecentplanreferencecollection) | A collection that contains references to the plans that the user recently viewed in apps that support recent plans. |

## Relationships

| Relationship | Type | Description |
| --- | --- | --- |
| favoritePlans | [plannerPlan](plannerplan) collection | Read-only. Nullable. Returns the [plannerPlans](plannerplan) that the user marked as favorites. |
| myDayTasks | [plannerTask](plannertask) collection | Read-only. Nullable. Returns the [plannerTasks](plannertask) to be shown in the My Day view of the user. |
| plans\_v2 | [plan](plan) collection | Read-only. Nullable. The collection of plans in the Planner Unified plans Graph API associated with the user. |
| recentPlans | [plannerPlan](plannerplan) collection | Read-only. Nullable. Returns the [plannerPlans](plannerplan) that the user recently viewed in apps that support recent plans. |
| rosterPlans | [plannerPlan](plannerplan) collection | Read-only. Nullable. Returns the [plannerPlans](plannerplan) contained by the [plannerRosters](plannerroster) the user is a member. |
| tasks | [plannerTask](plannertask) collection | Read-only. Nullable. Returns the [plannerTasks](plannertask) assigned to the user. |
| tasks\_v2 | [task](task) collection | Read-only. Nullable. The collection of tasks in the Planner Unified plans Graph API assigned to the user. |

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "id": "String (identifier)",
  "favoritePlanReferences": {"@odata.type": "microsoft.graph.plannerFavoritePlanReferenceCollection"},
  "recentPlanReferences": {"@odata.type": "microsoft.graph.plannerRecentPlanReferenceCollection"}
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/resources/planneruser?view=graph-rest-1.0&accept=text/markdown)
