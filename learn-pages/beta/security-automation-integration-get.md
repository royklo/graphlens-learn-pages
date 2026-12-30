---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# Get integration - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Check the saved configuration for a custom [integration](resources/security-automation-integration). An integration outside the caller's scope isn't returned.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationIntegrations.Read.All | AutomationIntegrations.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationIntegrations.Read.All | AutomationIntegrations.ReadWrite.All |

## HTTP request

```http
GET /security/automation/integrations/{integrationId}
```

## Path parameters

| Parameter | Type | Description |
| --- | --- | --- |
| `integrationId` | String | Required. The GUID-formatted ID of the integration. |

## Optional query parameters

This method supports `$select`. The response always includes `id`, even if you don't select it.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `200 OK` and the [microsoft.graph.security.automation.integration](resources/security-automation-integration). Secret fields are omitted, and an integration that uses `none` omits `credentials`.

For a `429 Too Many Requests` response, wait for the interval specified in the `Retry-After` header before retrying.

## Examples

### Request

Get the ticketing service integration by ID. Use `$select` to read the service URL, authentication method, and credential details along with the display name.

```http
GET https://graph.microsoft.com/beta/security/automation/integrations/8bba9495-4d50-4ee8-a4c3-8147c507a1cc?$select=displayName,baseUrl,authenticationType,credentials
```

### Response

The response always includes `id`. The credential details include the username but omit the password. Reading the configuration doesn't test the connection.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": "8bba9495-4d50-4ee8-a4c3-8147c507a1cc",
  "displayName": "Support ticket service",
  "baseUrl": "https://support.contoso.com/api",
  "authenticationType": "basic",
  "credentials": {
    "@odata.type": "#microsoft.graph.security.automation.integrationBasicCredentials",
    "username": "automation-reader"
  }
}
```