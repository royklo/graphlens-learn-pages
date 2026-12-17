---
updated_at: 2026-12-16T00:49:00.0000000Z
---

# Get conditionalAccessPolicyPlan - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the properties and relationships of a [conditionalAccessPolicyPlan](resources/conditionalaccesspolicyplan) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Policy.Read.ConditionalAccess | Policy.Read.All, Policy.ReadWrite.ConditionalAccess |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Policy.Read.ConditionalAccess | Policy.Read.All, Policy.ReadWrite.ConditionalAccess |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Conditional Access Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
GET /identity/conditionalAccess/plans/{conditionalAccessPolicyPlanId}
```

## Optional query parameters

This method supports the `$select`[OData query parameter](/en-us/graph/query-parameters) to customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [conditionalAccessPolicyPlan](resources/conditionalaccesspolicyplan) object in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/identity/conditionalAccess/plans/d1e2f3a4-b5c6-7d8e-9f0a-1b2c3d4e5f6a
```

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.conditionalAccessPolicyPlan",
  "id": "d1e2f3a4-b5c6-7d8e-9f0a-1b2c3d4e5f6a",
  "displayName": "Device compliance plan",
  "description": "Requires compliant devices for all users.",
  "owners": [
    "a1b2c3d4-0004-0000-0000-000000000000"
  ],
  "tags": [
    "device-compliance"
  ],
  "version": 1,
  "templateId": null,
  "createdDateTime": "2026-04-10T15:30:00Z",
  "modifiedDateTime": "2026-04-10T15:30:00Z",
  "sharedConditions": {
    "@odata.type": "microsoft.graph.conditionalAccessConditionSet",
    "platforms": {
      "includePlatforms": [
        "windows"
      ]
    }
  },
  "rules": [
    {
      "@odata.type": "#microsoft.graph.conditionalAccessPolicyRule",
      "id": "d1e2f3a4-b5c6-7d8e-9f0a-100000000001",
      "displayName": "Require compliant Windows devices",
      "description": "Requires Windows devices to be compliant.",
      "state": "enabled",
      "conditions": {
        "@odata.type": "microsoft.graph.conditionalAccessConditionSet",
        "users": {
          "includeUsers": [
            "All"
          ]
        },
        "applications": {
          "includeApplications": [
            "All"
          ]
        }
      },
      "controls": {
        "@odata.type": "microsoft.graph.conditionalAccessPolicyRuleControls",
        "grantControls": {
          "operator": "OR",
          "builtInControls": [
            "compliantDevice"
          ]
        }
      }
    }
  ]
}
```