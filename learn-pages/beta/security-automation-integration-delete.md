---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# Delete integration - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Delete a custom [integration](resources/security-automation-integration). If it doesn't exist or isn't accessible, this method returns `404 Not Found`.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationIntegrations.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationIntegrations.ReadWrite.All | Not available. |

## HTTP request

```http
DELETE /security/automation/integrations/{integrationId}
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| `integrationId` | String | Required. The GUID-formatted ID of the integration. |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content`.

For a `429 Too Many Requests` response, wait for the interval specified in the `Retry-After` header before retrying.

## Examples

### Request

The following example shows a request.

```http
DELETE https://graph.microsoft.com/beta/security/automation/integrations/8bba9495-4d50-4ee8-a4c3-8147c507a1cc
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```