---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Delete rule - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Remove a [security automation rule](resources/security-automation-rule) that you no longer want to run.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationRules.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationRules.ReadWrite.All | Not available. |

## HTTP request

```http
DELETE /security/automation/rules/{automationRuleId}
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| automationRuleId | String | The unique identifier of the rule. Required. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| If-Match | Required. To delete a specific version, send the HTTP `ETag` value returned by Graph unchanged. Use `*` to delete the rule without checking its version. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code. If the rule doesn't exist, the method returns `404 Not Found`. If you omit **If-Match** for an existing rule, the method returns `428 Precondition Required`. If you supply a specific ETag and it doesn't match the current version, the method returns `412 Precondition Failed`.

## Examples

### Request

Delete a rule using its ID and the current HTTP `ETag` value from [Get rule](security-automation-rule-get).

```http
DELETE https://graph.microsoft.com/beta/security/automation/rules/a1b2c3d400054f009abc000000000005
If-Match: W/"670269cb-0000-0200-0000-6ae349c60000"
```

### Response

The service confirms deletion with `204 No Content` and no response body.

```http
HTTP/1.1 204 No Content
```