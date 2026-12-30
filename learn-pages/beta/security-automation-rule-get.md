---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Get rule - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Inspect a [security automation rule](resources/security-automation-rule) to see what event it responds to and what action it runs.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationRules.Read.All | AutomationRules.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationRules.Read.All | AutomationRules.ReadWrite.All |

## HTTP request

```http
GET /security/automation/rules/{automationRuleId}
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| automationRuleId | String | The unique identifier of the rule. Required. |

## Optional query parameters

This method supports only the `$select`[OData query parameter](/en-us/graph/query-parameters), and only for top-level properties.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code, an `ETag` response header, and a [rule](resources/security-automation-rule) object in the response body.

## Examples

### Request

Get the rule that starts triage for high-severity alerts.

```http
GET https://graph.microsoft.com/beta/security/automation/rules/a1b2c3d400054f009abc000000000005
```

### Response

The response describes the saved playbook rule, not its run history. For a conditional update or delete, copy the HTTP `ETag` header value unchanged into `If-Match`.

> 
> **Note:** The response object shown here is shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json
ETag: W/"670269cb-0000-0200-0000-6ae349c60000"

{
  "id": "a1b2c3d400054f009abc000000000005",
  "displayName": "Run triage playbook on high-severity alerts",
  "eTag": "\"670269cb-0000-0200-0000-6ae349c60000\"",
  "trigger": {
    "isEnabled": true,
    "triggersOn": "alert",
    "triggersWhen": "created"
  },
  "conditions": {
    "@odata.type": "#microsoft.graph.security.automation.propertyCondition",
    "operator": "is",
    "property": "alertSeverity",
    "propertyValues": ["High"]
  },
  "action": {
    "actionProviderType": "microsoft",
    "actionType": "runPlaybook",
    "actionRequestPayload": {
      "@odata.type": "#microsoft.graph.security.automation.runPlaybookActionPayload",
      "playbookId": "22222222-2222-2222-2222-222222222222"
    }
  },
  "scopes": ["11111111-1111-1111-1111-111111111111"]
}
```