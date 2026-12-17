---
updated_at: 2026-12-16T00:49:00.0000000Z
---

# Update conditionalAccessPolicyRule - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [conditionalAccessPolicyRule](resources/conditionalaccesspolicyrule) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.Read.All | Policy.ReadWrite.ConditionalAccess |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.Read.All | Policy.ReadWrite.ConditionalAccess |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Conditional Access Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /identity/conditionalAccess/plans/{conditionalAccessPolicyPlanId}/rules/{conditionalAccessPolicyRuleId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| conditions | [conditionalAccessConditionSet](resources/conditionalaccessconditionset) | The conditions specific to the rule. During evaluation, these conditions are combined with the parent plan's **sharedConditions** property to determine the rule's effective targeting. |
| controls | [conditionalAccessPolicyRuleControls](resources/conditionalaccesspolicyrulecontrols) | The grant and session controls enforced when the rule's effective conditions are met. |
| description | String | A free-text description of the rule's purpose. |
| displayName | String | The administrator-defined display name for the rule. |
| state | [conditionalAccessPolicyState](resources/enums#conditionalaccesspolicystate-values) | The state of the rule. The possible values are: `enabled`, `disabled`, `enabledForReportingButNotEnforced`. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

```http
PATCH https://graph.microsoft.com/beta/identity/conditionalAccess/plans/d1e2f3a4-b5c6-7d8e-9f0a-1b2c3d4e5f6a/rules/d1e2f3a4-b5c6-7d8e-9f0a-100000000001
Content-Type: application/json

{
  "description": "Requires compliant Windows devices and reports results before enforcement.",
  "state": "enabledForReportingButNotEnforced"
}
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```