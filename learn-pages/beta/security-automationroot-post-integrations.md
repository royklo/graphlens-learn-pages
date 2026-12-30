---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# Create integration - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a custom [integration](resources/security-automation-integration) for an external service. The service generates the integration ID.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationIntegrations.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationIntegrations.ReadWrite.All | Not available. |

## HTTP request

```http
POST /security/automation/integrations
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

Supply `displayName`, `baseUrl`, and `authenticationType`. For authenticated integrations, provide the matching concrete `credentials` object and its `@odata.type`. For `none`, omit `credentials` or set it to `null`. Don't supply `id`.

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | The nonblank display name. Required. |
| description | String | The description. Set to `null` to clear it. |
| baseUrl | String | The absolute URL of the external service. Required. |
| authenticationType | [microsoft.graph.security.automation.integrationAuthenticationType](resources/security-automation-integration#integrationauthenticationtype-values) | The authentication method. It must match the concrete type of `credentials`. Required. |
| credentials | [microsoft.graph.security.automation.integrationCredentials](resources/security-automation-integrationcredentials) | The typed configuration, including `@odata.type` when supplying a credential object. |

## Response

If successful, this method returns `201 Created`, a `Location` header, and the created [microsoft.graph.security.automation.integration](resources/security-automation-integration). Secret credential fields are omitted.

For a `429 Too Many Requests` response, wait for the interval specified in the `Retry-After` header before retrying.

## Examples

### Request

Configure a ticketing service that requires HTTP Basic authentication. The `credentials` type matches `authenticationType`. Replace the example service URL and credential placeholders with your own values.

```http
POST https://graph.microsoft.com/beta/security/automation/integrations
Content-Type: application/json

{
  "displayName": "Support ticket service",
  "description": "Connection configuration for the support ticket service.",
  "baseUrl": "https://support.contoso.com/api",
  "authenticationType": "basic",
  "credentials": {
    "@odata.type": "#microsoft.graph.security.automation.integrationBasicCredentials",
    "username": "automation-reader",
    "password": "{password}"
  }
}
```

### Response

`201 Created` confirms that the configuration was saved, not that the ticketing service accepted the credentials. The response includes the username but omits the password. Use the `Location` URL to [get the integration](security-automation-integration-get).

```http
HTTP/1.1 201 Created
Location: https://graph.microsoft.com/beta/security/automation/integrations/8bba9495-4d50-4ee8-a4c3-8147c507a1cc
Content-Type: application/json

{
  "displayName": "Support ticket service",
  "description": "Connection configuration for the support ticket service.",
  "baseUrl": "https://support.contoso.com/api",
  "authenticationType": "basic",
  "credentials": {
    "@odata.type": "#microsoft.graph.security.automation.integrationBasicCredentials",
    "username": "automation-reader"
  },
  "id": "8bba9495-4d50-4ee8-a4c3-8147c507a1cc"
}
```