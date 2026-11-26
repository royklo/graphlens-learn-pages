---
ms.date: 2024-11-06T00:00:00.0000000Z
updated_at: 2026-11-24T00:41:00.0000000Z
git_commit_id: 3e48eca285b4a8e96078483ffe33c8bb567a4fff
---

# Get accessPackageAssignmentRequest - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

In [Microsoft Entra entitlement management](resources/entitlementmanagement-overview), retrieve the properties and relationships of an [accessPackageAssignmentRequest](resources/accesspackageassignmentrequest) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementManagement.Read.All | EntitlementManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EntitlementManagement.Read.All | EntitlementManagement.ReadWrite.All |

Tip

For delegated access using work or school accounts, the signed-in user must be assigned an administrator role with supported role permissions through one of the following options:

- A [role in the Entitlement Management system](/en-us/entra/id-governance/entitlement-management-delegate)where the least privileged roles are:
    - *Catalog reader*. **This is the least privileged option**
    - *Catalog creator*
    - *Access package manager*
- More privileged [Microsoft Entra roles](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json)supported for this operation:
    - Security Reader
    - Global Reader
    - Compliance Administrator
    - Security Administrator
    - Identity Governance Administrator

In app-only scenarios, the calling app can be assigned one of the preceding supported roles instead of the `EntitlementManagement.Read.All` application permission. The *Catalog reader* role is less privileged than the `EntitlementManagement.Read.All` application permission.

For more information, see [Delegation and roles in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate) and [how to delegate access governance to access package managers in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate-managers).

For separation of duties (SoD) findings, use the delegated **EntitlementManagement.Read.All** permission or the higher-privileged **EntitlementManagement.ReadWrite.All** permission. Application permission to read the parent request doesn't establish access to detailed SoD findings. In addition to the permissions and applicable licensing, the tenant must have the feature enabled, and the signed-in user's object ID must match the requestor recorded on the request. An administrator or approver role alone doesn't enable **resourceRoleRiskAnalysisResults** on this item read.

## HTTP request

Note

The `/accessPackageAssignmentRequests` path will be retired soon. Use the `/assignmentRequests` path instead.

```http
GET /identityGovernance/entitlementManagement/assignmentRequests/{accessPackageAssignmentRequestId}
GET /identityGovernance/entitlementManagement/accessPackageAssignmentRequests/{id}
```

## Optional query parameters

This method supports the `$expand` OData query parameter to expand the relationships, to retrieve the `accessPackage`, `requestor` and `acccessPackageAssignment`. For example, to retrieve the target of the access package assignment, include `$expand=accessPackageAssignment($expand=target)` in the query. For general information, see [OData query parameters](/en-us/graph/query-parameters).

Use `$expand=resourceRoleRiskAnalysisResults/resourceRole` to retrieve the evaluated resource role when the caller is eligible to receive SoD findings. Expansion doesn't grant access to otherwise excluded findings.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and the requested [accessPackageAssignmentRequest](resources/accesspackageassignmentrequest) object in the response body.

## Examples

### Example 1: Get an assignment request

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackageAssignmentRequests/{id}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "id": "c0cfd117-f90e-4f48-8226-e282a2ae752c",
    "requestType": "UserAdd",
    "requestState": "delivered",
    "requestStatus": "Delivered",
    "createdDateTime": "2022-01-07T00:51:12.817Z",
    "completedDate": "2022-01-07T00:53:15.127Z",
    "schedule": {
        "startDateTime": null,
        "recurrence": null,
        "expiration": {
            "endDateTime": null,
            "duration": null,
            "type": "notSpecified"
        }
    },
    "customExtensionCalloutInstances": [
        {
            "status": "callbackReceived",
            "externalCorrelationId": "08585600902100964604743022906CU13",
            "customExtensionId": "e59ef33d-7bc4-4b15-8d3c-01153de8a498",
            "id": "3C49CE50-E02C-4254-81E6-834328DF72DC",
            "detail": "Request has been allowed"
        }
    ]
}
```

### Example 2: Get SoD findings as the recorded requestor

This example shows a shortened response when the feature is enabled, analysis has completed, and the signed-in user is the requestor recorded on the request. Findings are read-only. An empty or unavailable collection alone doesn't mean no conflicts exist; request history can record completion and a known or unknown conflict count independently.

#### Request

```http
GET https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/assignmentRequests/11111111-2222-4333-8444-555555555555
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "11111111-2222-4333-8444-555555555555",
  "resourceRoleRiskAnalysisResults": [
    {
      "riskAnalysisResults": [
        {
          "externalReferenceUrl": "https://risk.example.com/reports/analysis-123",
          "violations": [
            {
              "description": "Conflicting purchasing and payment permissions.",
              "level": "High"
            }
          ]
        }
      ]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/accesspackageassignmentrequest-get?view=graph-rest-1.0&accept=text/markdown)
