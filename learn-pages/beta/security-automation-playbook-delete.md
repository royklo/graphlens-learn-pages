---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# Delete playbook - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a generated [playbook](resources/security-automation-playbook). You can't start new executions for a deleted playbook. Existing executions remain readable for as long as they're retained.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationPlaybooks.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationPlaybooks.ReadWrite.All | Not available. |

## HTTP request

```http
DELETE /security/automation/playbooks/{playbookId}
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| `playbookId` | String | The ID of the playbook. Required. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content`.

If the playbook has an active editing session, the request returns `409 Conflict`. End the editing session before retrying the delete.

## Examples

### Request

The following example shows a request.

```http
DELETE https://graph.microsoft.com/beta/security/automation/playbooks/9f1c8a52-6d2e-4d0b-8f1a-9e2b7c3d4e5f
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```