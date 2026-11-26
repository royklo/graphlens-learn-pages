---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Update plannerTaskConfiguration - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [plannerTaskConfiguration](resources/plannertaskconfiguration) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BusinessScenarioConfig.ReadWrite.OwnedBy | BusinessScenarioConfig.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | BusinessScenarioConfig.ReadWrite.OwnedBy | Not available. |

## HTTP request

```http
PATCH /solutions/businessScenarios/{businessScenarioId}/planner/taskConfiguration
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |
| If-Match | Last known `@odata-etag` value for the **plannerTaskConfiguration** to be updated. Required. Learn more about [etags](/en-us/graph/api/resources/planner-overview?view=graph-rest-1.0#planner-resource-versioning). |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| editPolicy | [plannerTaskPolicy](resources/plannertaskpolicy) | Policy configuration for tasks created for a [businessScenario](resources/businessscenario) when they are being changed outside of the scenario. Optional. |

## Response

If successful, this method returns a `200 OK` response code and an updated [plannerTaskConfiguration](resources/plannertaskconfiguration) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/solutions/businessScenarios/c5d514e6c6864911ac46c720affb6e4d/planner/taskConfiguration
Content-Type: application/json
If-Match: W/"JzEtVGFzayAgQEBAQEBAQEBAQEBAQEBAWCc="

{
    "editPolicy": {
        "rules": [
            {
                "userType": {
                    "@odata.type": "#microsoft.graph.plannerRelationshipBasedUserType",
                    "selectionKind": "relationship",
                    "role": "defaultRules"
                },
                "defaultRule": "block",
                "propertyRule": {
                    "ruleKind": "taskRule",
                    "references": {
                        "defaultRules": [ "allow" ],
                        "overrides": []
                    },
                    "checkLists": {
                        "defaultRules": [ "allow" ],
                        "overrides": []
                    },
                    "assignments": {
                        "defaultRules": [ "allow" ],
                        "overrides": [
                            {
                                "name": "userCreated",
                                "rules": [ "allow" ]
                            },
                            {
                                "name": "applicationCreated",
                                "rules": [ "allow" ]
                            }
                        ]
                    },
                    "appliedCategories": {
                        "defaultRules": [ "allow" ],
                        "overrides": []
                    }
                }
            }
        ]
    }
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```