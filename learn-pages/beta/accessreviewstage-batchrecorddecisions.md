---
ms.date: 2026-07-10T00:00:00.0000000Z
updated_at: 2026-08-12T02:54:00.0000000Z
git_commit_id: 932d84255622a8d5b3f35ec5830a20db006210db
---

# accessReviewStage: batchRecordDecisions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Record decisions in bulk for all [accessReviewInstanceDecisionItem](resources/accessreviewinstancedecisionitem) objects within a single [accessReviewStage](resources/accessreviewstage) of a multi-stage [accessReviewInstance](resources/accessreviewinstance), by using **principalId**, **resourceId**, or neither.

This action records decisions for a specific stage only, unlike [accessReviewInstance: batchRecordDecisions](accessreviewinstance-batchrecorddecisions), which operates across the entire instance.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AccessReview.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AccessReview.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- To write access reviews of a group or app: *User Administrator*, *Identity Governance Administrator*
- To write access reviews of a Microsoft Entra role: *Identity Governance Administrator*, *Privileged Role Administrator*

## HTTP request

```http
POST /identityGovernance/accessReviews/definitions/{accessReviewScheduleDefinitionId}/instances/{accessReviewInstanceId}/stages/{accessReviewStageId}/batchRecordDecisions
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table shows the parameters that can be used with this action.

| Parameter | Type | Description |
| --- | --- | --- |
| decision | String | Access decision for the entity being reviewed. The possible values are: `Approve`, `Deny`, `NotReviewed`, `DontKnow`. Required. |
| justification | String | Context of the review provided to admins. Required if **justificationRequiredOnApproval** is `true` on the **accessReviewScheduleDefinition**. |
| principalId | String | If supplied, all the **accessReviewInstanceDecisionItem** objects with matching **principalId** in the stage are reviewed in this batch. If not supplied, all **principalId** values are reviewed. |
| resourceId | String | If supplied, all the **accessReviewInstanceDecisionItem** objects with matching **resourceId** in the stage are reviewed in this batch. If not supplied, all **resourceId** values are reviewed. |

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/accessReviews/definitions/2b83cc42-09db-46f6-8c6e-16fec466a82d/instances/61a617dd-238f-4037-8fa5-d800e515f5bc/stages/5d431f4b-56f2-4a50-938b-fb1e4e2c91b9/batchRecordDecisions
Content-Type: application/json

{
  "decision": "Approve",
  "justification": "All principals with access need continued access to the resource as they are on the same team.",
  "resourceId": "a5c51e59-3fcd-4a37-87a1-835c0c21488a"
}
```

---

### Response

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/accessreviewstage-batchrecorddecisions?view=graph-rest-1.0&accept=text/markdown)
