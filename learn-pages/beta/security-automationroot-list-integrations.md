---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# List integrations - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List custom [integrations](resources/security-automation-integration). For the count alone, call the `/$count` endpoint.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationIntegrations.Read.All | AutomationIntegrations.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationIntegrations.Read.All | AutomationIntegrations.ReadWrite.All |

## HTTP request

```http
GET /security/automation/integrations
```

```http
GET /security/automation/integrations/$count
```

## Optional query parameters

This method supports `$select`, `$top`, `$skip`, and `$count`. Use `$filter` with one `eq` comparison per supported property: `id`, `displayName`, `baseUrl`, and `authenticationType`. You can combine comparisons across properties with `and` and parentheses. String comparisons are ordinal and case-sensitive.

Use `$orderby` with `id` and `displayName` in ascending or descending order. The default order is `id asc`. If you specify an order that doesn't include `id`, the service uses `id asc` to break ties. Use nonnegative integers for `$top` and `$skip`. A value of `$top=0` returns no entities. If the response includes `@odata.nextLink`, use that URL unchanged to retrieve the next page.

The `/$count` endpoint supports `$filter`. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `200 OK` and a collection of [microsoft.graph.security.automation.integration](resources/security-automation-integration) objects without secret credential fields. A `/$count` request returns `200 OK` and the count as a plain-text integer.

For a `429 Too Many Requests` response, wait for the interval specified in the `Retry-After` header before retrying.

## Examples

### Example 1: List integrations

#### Request

List integrations without applying filters or choosing response fields.

```http
GET https://graph.microsoft.com/beta/security/automation/integrations
```

#### Response

Use the IDs in the collection to [get individual integrations](security-automation-integration-get). The response is shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "id": "8bba9495-4d50-4ee8-a4c3-8147c507a1cc",
      "displayName": "Support ticket service"
    }
  ]
}
```

### Example 2: Filter, sort, and count integrations

#### Request

Filter for integrations that use HTTP Basic authentication, sort them by display name, and request the first match along with the count.

```http
GET https://graph.microsoft.com/beta/security/automation/integrations?$filter=authenticationType%20eq%20'basic'&$orderby=displayName&$select=displayName,credentials&$top=1&$count=true
```

#### Response

The response contains the requested fields, the integration ID, and the count. It omits the password even though the request selects `credentials`.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.count": 1,
  "value": [
    {
      "id": "8bba9495-4d50-4ee8-a4c3-8147c507a1cc",
      "displayName": "Support ticket service",
      "credentials": {
        "@odata.type": "#microsoft.graph.security.automation.integrationBasicCredentials",
        "username": "automation-reader"
      }
    }
  ]
}
```

### Example 3: Get only the count

#### Request

Use `/$count` to count integrations that match a filter without returning the integration objects.

```http
GET https://graph.microsoft.com/beta/security/automation/integrations/$count?$filter=authenticationType%20eq%20'basic'
```

#### Response

The response contains only the count as plain text.

```http
HTTP/1.1 200 OK
Content-Type: text/plain

1
```