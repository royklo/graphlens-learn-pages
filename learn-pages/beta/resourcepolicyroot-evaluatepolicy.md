---
updated_at: 2026-12-17T00:35:00.0000000Z
---

# resourcePolicyRoot: evaluatePolicy - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Evaluate an inline Rego policy for a supplied API request using [resourcePolicyRoot](resources/resourcepolicyroot).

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

Note

If the policy uses `fetchAsPolicy()` to read live Microsoft Graph data, the calling app also needs the `ResourcePolicyDefinition.ReadWrite.All` permission. For delegated access, the signed-in user also needs the [*Resource Policy Administrator*](/en-us/entra/identity/role-based-access-control/permissions-reference#resource-policy-administrator) or [*Global Administrator*](/en-us/entra/identity/role-based-access-control/permissions-reference#global-administrator) role. Live reads use the permissions of the configured [customer-owned application](resources/privilegedreadsetting), so a policy might expose data that the caller can't otherwise read. To use simulated responses instead, supply a **fetchResponses** collection.

## HTTP request

```http
POST /admin/resourcePolicy/evaluatePolicy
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
| policy | String | Required. The stringified Rego policy to evaluate. |
| resourceUri | String | Required. The URI of the request or resource to evaluate, such as `/beta/applications`. |
| httpMethod | [requestHttpMethod](resources/enums#requesthttpmethod-values) | Required. The HTTP method of the simulated request. The possible values are: `post`, `patch`, `put`, `get`, `delete`, `unknownFutureValue`. |
| resourceBody | [Json](resources/json) | Required. The JSON body of the simulated request. This nullable parameter can be set to null. |
| scope | String | Optional. The evaluation scope. The default is `/` (the tenant). |
| params | [Json](resources/json) | Optional. The JSON parameter values validated against the inline policy's declared **paramsSchema**. If no parameter schema is declared, supplying values is rejected. |
| fetchResponses | [fetchResponse](resources/fetchresponse) collection | Optional. Simulated fetch responses. Omit or send null for live fetch behavior. A supplied collection, including `[]`, enables strict simulation using exact **relativePathUri** matching. |
| enforcementMode | [enforcementMode](resources/enums#enforcementmode-values) | Optional. The enforcement mode to simulate. The default is `doNotEnforce`. The possible values are: `doNotEnforce`, `enforce`, `unknownFutureValue`. |
| isResultDetailed | Boolean | Optional. Whether to request detailed successful policy results. The default is `false`. Error-bearing details can be returned regardless of this value. |
| includeNormalizedRequestInput | Boolean | Optional. Whether to include the policy engine's input document in the response. The default is `false`. |

## Response

If successful, this action returns `200 OK` and a [policiesEvaluationResult](resources/policiesevaluationresult) object in the response body.

## Examples

### Example 1: Evaluate a compliant request

#### Request

```http
POST https://graph.microsoft.com/beta/admin/resourcePolicy/evaluatePolicy
Content-Type: application/json

{
  "policy": "package graph.require_application_name[\"1.0.0\"]\n\n__metadata__ := {\n  \"title\": \"Require an application name\",\n  \"description\": \"Require applications to have a display name\",\n  \"category\": \"identityAndTenant\",\n  \"selector\": {\n    \"resourceName\": \"microsoft.graph.application\",\n    \"operations\": [\n      \"create\",\n      \"updateOrUpsert\"\n    ]\n  }\n}\n\ndefault deny := {\"result\": false, \"reasons\": []}\n\ndeny := {\"result\": true, \"reasons\": [\"A display name is required.\"]} if {\n  object.get(input.resource, \"displayName\", \"\") == \"\"\n}\n",
  "resourceUri": "/beta/applications",
  "httpMethod": "post",
  "resourceBody": {
    "displayName": "Contoso application"
  },
  "enforcementMode": "doNotEnforce",
  "isResultDetailed": false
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
  "appliedPoliciesEffects": "compliant",
  "isBlocked": false,
  "message": "Resource is compliant with assigned policies.",
  "normalizedRequestInput": null,
  "details": []
}
```

### Example 2: Inspect a noncompliant result with enforcement disabled

The policy requires an application display name. The empty **displayName** in the simulated request causes the policy to report `deny`. The response includes the policy's reason, and **isBlocked** is `false` because **enforcementMode** is `doNotEnforce`.

#### Request

```http
POST https://graph.microsoft.com/beta/admin/resourcePolicy/evaluatePolicy
Content-Type: application/json

{
  "policy": "package graph.require_application_name[\"1.0.0\"]\n\n__metadata__ := {\n  \"title\": \"Require an application name\",\n  \"description\": \"Require applications to have a display name\",\n  \"category\": \"identityAndTenant\",\n  \"selector\": {\n    \"resourceName\": \"microsoft.graph.application\",\n    \"operations\": [\n      \"create\",\n      \"updateOrUpsert\"\n    ]\n  }\n}\n\ndefault deny := {\"result\": false, \"reasons\": []}\n\ndeny := {\"result\": true, \"reasons\": [\"A display name is required.\"]} if {\n  object.get(input.resource, \"displayName\", \"\") == \"\"\n}\n",
  "resourceUri": "/beta/applications",
  "httpMethod": "post",
  "resourceBody": {
    "displayName": ""
  },
  "enforcementMode": "doNotEnforce",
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
  "isBlocked": false,
  "message": "Resource is non-compliant with policies: PolicyEvaluation.",
  "normalizedRequestInput": null,
  "details": [
    {
      "@odata.type": "#microsoft.graph.policiesEvaluationDetail",
      "assignmentUniqueName": "PolicyEvaluation",
      "assignedPolicyDisplayName": "Require an application name",
      "appliedPolicyEffects": "deny",
      "enforcementMode": null,
      "reasons": [
        "A display name is required."
      ],
      "errorDetails": null
    }
  ]
}
```

### Example 3: Evaluate a policy with a simulated fetch response

The policy uses `fetchAsPolicy()` to read the target application's owners and requires at least one owner before an update. The **fetchResponses** collection supplies a simulated `200 OK` response with an empty owners collection, so the policy reports `deny`. Because **enforcementMode** is `enforce`, **isBlocked** is `true`.

Each simulated response specifies **relativePathUri**, **code**, and **data**. The **relativePathUri** must exactly match the URI used by the policy's fetch call, including the API version and query string. Supplying **fetchResponses** enables strict simulation: a fetch with no matching response produces an error instead of falling back to a live Microsoft Graph read.

The application update isn't performed, and the owners aren't read from Microsoft Graph.

#### Request

```http
POST https://graph.microsoft.com/beta/admin/resourcePolicy/evaluatePolicy
Content-Type: application/json

{
  "policy": "package graph.require_application_owner[\"1.0.0\"]\n\n__metadata__ := {\n  \"title\": \"Require an application owner\",\n  \"description\": \"Require applications to have an owner before updates\",\n  \"category\": \"identityAndTenant\",\n  \"selector\": {\n    \"resourceName\": \"microsoft.graph.application\",\n    \"operations\": [\"updateOrUpsert\"]\n  }\n}\n\ndefault deny := {\"result\": false, \"reasons\": []}\n\ndeny := {\"result\": true, \"reasons\": [\"The application must have at least one owner.\"]} if {\n  not has_owner\n}\n\nhas_owner if {\n  owners := fetchAsPolicy({\n    \"relativePathUri\": sprintf(\n      \"/%s/applications/%s/owners?$select=id\",\n      [input.request.apiVersion, input.request.resourceKeys.id]\n    )\n  })\n  owners.code == 200\n  count(owners.data.value) > 0\n}\n",
  "resourceUri": "/beta/applications/8b1c4b61-8369-42e5-8f6c-624d27dfba20",
  "httpMethod": "patch",
  "resourceBody": {
    "displayName": "Contoso application"
  },
  "fetchResponses": [
    {
      "relativePathUri": "/beta/applications/8b1c4b61-8369-42e5-8f6c-624d27dfba20/owners?$select=id",
      "code": 200,
      "data": {
        "value": []
      }
    }
  ],
  "enforcementMode": "enforce",
  "isResultDetailed": true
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
  "appliedPoliciesEffects": "deny",
  "isBlocked": true,
  "message": "Resource is non-compliant with policies: PolicyEvaluation.",
  "normalizedRequestInput": null,
  "details": [
    {
      "@odata.type": "#microsoft.graph.policiesEvaluationDetail",
      "assignmentUniqueName": "PolicyEvaluation",
      "assignedPolicyDisplayName": "Require an application owner",
      "appliedPolicyEffects": "deny",
      "enforcementMode": "enforce",
      "reasons": [
        "The application must have at least one owner."
      ],
      "errorDetails": null
    }
  ]
}
```