---
ms.date: 2026-07-31T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: e5301051095c776623811077f070f988ce324bcf
---

# Update lifecyclePolicyRule - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.identityGovernance

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [lifecyclePolicyRule](resources/identitygovernance-lifecyclepolicyrule) object.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | LifecyclePolicies-AgentId.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | LifecyclePolicies-AgentId.ReadWrite.All | Not available. |

## HTTP request

```http
PATCH /identityGovernance/lifecycleWorkflows/lifecyclePolicies/{lifecyclePolicyId}/rules/{lifecyclePolicyRuleId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

You must specify the `@odata.type` property when updating a [lifecyclePolicyRule](resources/identitygovernance-lifecyclepolicyrule) object. For example, to update a [periodicAttestationRule](resources/identitygovernance-periodicattestationrule) object, set `@odata.type` to `#microsoft.graph.identityGovernance.periodicAttestationRule`.

| Property | Type | Description |
| --- | --- | --- |
| attestationIntervalInDays | Int32 | The number of days between required attestations. Applies to `periodicAttestationRule`. |
| gracePeriodInDays | Int32 | The grace period, in days, that starts when the rule violation is first detected. The allowed range is 0 through 30. Set to `null` to clear the rule-level value and use the containing lifecycle policy's grace period. Set to `0` for no additional grace period. |
| isEnabled | Boolean | Indicates whether the rule is enabled and evaluated. |
| lastActivityThresholdInDays | Int32 | The number of days of inactivity after which the identity is considered noncompliant. Applies to `inactivityRule`. |
| minimumSponsorCount | Int32 | The minimum number of sponsors an identity must have. Applies to `sponsorPresenceRule`. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

```http
PATCH https://graph.microsoft.com/beta/identityGovernance/lifecycleWorkflows/lifecyclePolicies/ba9191ab-e88f-4278-942c-4dcc6a4f05b1/rules/6f3b8c1a-2d4e-4f6a-8b0c-1e2f3a4b5c6d
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.identityGovernance.periodicAttestationRule",
  "isEnabled": false,
  "gracePeriodInDays": 7,
  "attestationIntervalInDays": 120
}
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```