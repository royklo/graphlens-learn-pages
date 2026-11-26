---
ms.date: 2026-10-22T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: a49f7c41c0dde8431b4eb498cfaa81ac95596390
---

# resourcePolicyRoot: evaluateAssignedPolicies - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Evaluate the applicable assigned policies for a supplied API request using [resourcePolicyRoot](resources/resourcepolicyroot).

This action doesn't perform the simulated API request. The reported effect and whether the request would be blocked are returned separately. Policy loading or evaluation errors can appear in the **errorDetails** property of entries in the **details** collection even when **isResultDetailed** is false.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ResourcePolicyEvaluation.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ResourcePolicyEvaluation.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Resource Policy Evaluator* is the least privileged role supported for this operation.

## HTTP request

```http
POST /admin/resourcePolicy/evaluateAssignedPolicies
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| resourceUri | String | Required. The URI of the request or resource to evaluate, such as `/beta/applications`. |
| httpMethod | [requestHttpMethod](resources/enums#requesthttpmethod-values) | Required. The HTTP method of the simulated request. The possible values are: `post`, `patch`, `put`, `get`, `delete`, `unknownFutureValue`. |
| resourceBody | [Json](resources/json) | Required. The JSON body of the simulated request. This nullable parameter can be set to null. |
| scope | String | Optional. The evaluation scope. The default is `/` (the tenant). |
| isResultDetailed | Boolean | Optional. Whether to request detailed successful policy results. The default is `false`. Error-bearing details can be returned regardless of this value. |
| includeNormalizedRequestInput | Boolean | Optional. Whether to include the policy engine's input document in the response. The default is `false`. |

## Response

If successful, this action returns `200 OK` and a [policiesEvaluationResult](resources/policiesevaluationresult) object in the response body.

## Examples

These examples assume that the tenant has the following enabled assignments at scope `/`. Both policies apply to application creation and update operations.

| Assignment unique name | Definition unique name | Policy requirement | Enforcement mode |
| --- | --- | --- | --- |
| `tenant_application_baseline` | `require_application_name` | The application has a nonempty **displayName**. | `doNotEnforce` |
| `tenant_application_audience` | `require_single_tenant_application` | The application's **signInAudience** is `AzureADMyOrg`. | `enforce` |

### Example 1: Evaluate multiple assigned policies

The simulated request supplies a display name and a multitenant sign-in audience. The name policy reports `compliant`, and the audience policy reports `deny`. Because the audience policy is enforced, the aggregate result has **appliedPoliciesEffects** set to `deny` and **isBlocked** set to `true`.

#### Request

```http
POST https://graph.microsoft.com/beta/admin/resourcePolicy/evaluateAssignedPolicies
Content-Type: application/json

{
  "resourceUri": "/beta/applications",
  "httpMethod": "post",
  "resourceBody": {
    "displayName": "Contoso application",
    "signInAudience": "AzureADMultipleOrgs"
  },
  "scope": "/",
  "isResultDetailed": true
}
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.policiesEvaluationResult",
  "resourceUri": "/beta/applications",
  "httpMethod": "post",
  "appliedPoliciesEffects": "deny",
  "isBlocked": true,
  "message": "Resource is non-compliant with policies: require_single_tenant_application.",
  "normalizedRequestInput": null,
  "details": [
    {
      "@odata.type": "#microsoft.graph.policiesEvaluationDetail",
      "assignmentUniqueName": "tenant_application_baseline",
      "assignedPolicyDisplayName": "Require an application name",
      "appliedPolicyEffects": "compliant",
      "enforcementMode": "doNotEnforce",
      "reasons": null,
      "errorDetails": null
    },
    {
      "@odata.type": "#microsoft.graph.policiesEvaluationDetail",
      "assignmentUniqueName": "tenant_application_audience",
      "assignedPolicyDisplayName": "Require a single-tenant application",
      "appliedPolicyEffects": "deny",
      "enforcementMode": "enforce",
      "reasons": [
        "Applications must use the AzureADMyOrg sign-in audience."
      ],
      "errorDetails": null
    }
  ]
}
```

### Example 2: Inspect the normalized request input

Set **includeNormalizedRequestInput** to `true` to inspect the input supplied to the policy engine. This example evaluates an application update that satisfies both assigned policies. The normalized input contains the API version, the caller's authentication context, the URI segments and resource keys, and the supplied resource body. The authentication context values reflect the caller of the evaluation API.

#### Request

```http
POST https://graph.microsoft.com/beta/admin/resourcePolicy/evaluateAssignedPolicies
Content-Type: application/json

{
  "resourceUri": "/beta/applications/8b1c4b61-8369-42e5-8f6c-624d27dfba20",
  "httpMethod": "patch",
  "resourceBody": {
    "displayName": "Contoso application",
    "signInAudience": "AzureADMyOrg"
  },
  "scope": "/",
  "isResultDetailed": true,
  "includeNormalizedRequestInput": true
}
```

#### Response

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.policiesEvaluationResult",
  "resourceUri": "/beta/applications/8b1c4b61-8369-42e5-8f6c-624d27dfba20",
  "httpMethod": "patch",
  "appliedPoliciesEffects": "compliant",
  "isBlocked": false,
  "message": "Resource is compliant with assigned policies.",
  "normalizedRequestInput": {
    "request": {
      "apiVersion": "beta",
      "authContext": {
        "isAppOnly": true,
        "appid": "bdf7919e-a1bd-46d6-b99d-446cc0116353",
        "tid": "f41b6369-cba8-48c9-bf58-1e066b0a46f0",
        "oid": "0d52b272-6161-49d5-a0e8-31082a0e7d19"
      },
      "uriSegments": [
        {
          "name": "applications",
          "type": "microsoft.graph.application",
          "keys": {
            "id": "8b1c4b61-8369-42e5-8f6c-624d27dfba20"
          }
        }
      ],
      "resourceKeys": {
        "id": "8b1c4b61-8369-42e5-8f6c-624d27dfba20"
      }
    },
    "resource": {
      "displayName": "Contoso application",
      "signInAudience": "AzureADMyOrg"
    }
  },
  "details": [
    {
      "@odata.type": "#microsoft.graph.policiesEvaluationDetail",
      "assignmentUniqueName": "tenant_application_baseline",
      "assignedPolicyDisplayName": "Require an application name",
      "appliedPolicyEffects": "compliant",
      "enforcementMode": "doNotEnforce",
      "reasons": null,
      "errorDetails": null
    },
    {
      "@odata.type": "#microsoft.graph.policiesEvaluationDetail",
      "assignmentUniqueName": "tenant_application_audience",
      "assignedPolicyDisplayName": "Require a single-tenant application",
      "appliedPolicyEffects": "compliant",
      "enforcementMode": "enforce",
      "reasons": null,
      "errorDetails": null
    }
  ]
}
```