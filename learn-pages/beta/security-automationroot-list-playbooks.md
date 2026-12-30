---
updated_at: 2026-12-29T00:40:00.0000000Z
---

# List playbooks - Microsoft Graph beta

Namespace: microsoft.graph.security.automation

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List generated [playbooks](resources/security-automation-playbook). This method returns metadata only. To read the script, test script, or documentation, call [Get playbook](security-automation-playbook-get).

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AutomationPlaybooks.Read.All | AutomationPlaybooks.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AutomationPlaybooks.Read.All | AutomationPlaybooks.ReadWrite.All |

## HTTP request

```http
GET /security/automation/playbooks
```

## Optional query parameters

This method supports the following [OData query parameters](/en-us/graph/query-parameters). The metadata properties are `id`, `displayName`, `status`, `input`, `createdDateTime`, `createdBy`, `lastModifiedDateTime`, and `lastModifiedBy`.

| Parameter | Supported behavior |
| --- | --- |
| `$select` | Select metadata properties only. The response always includes `id`, and `$select=*` returns only metadata. Explicitly selecting `script`, `testScript`, or `documentation` returns `400 Bad Request`. |
| `$filter` | Use `eq` and `ne` on metadata. The `createdDateTime` and `lastModifiedDateTime` properties also support `gt`, `ge`, `lt`, and `le`. The `id`, `displayName`, `createdBy`, and `lastModifiedBy` properties support `startswith`, `endswith`, and `contains`. Only `createdBy` and `lastModifiedBy` support comparison with `null`. Combine conditions with `and`, `or`, `not`, and parentheses. |
| `$orderby` | Sort by one or more metadata properties, optionally specifying `asc` or `desc` for each one. |
| `$count` | Use `$count=true` to return the total number of matching playbooks before applying `$skip` or `$top`. |
| `$skip` | Skip a nonnegative number of matching playbooks. |
| `$top` | Limit the total number of results across all pages to an integer from 0 to 100. It doesn't change the page size. |

`$expand` isn't supported.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `200 OK` and a collection of [microsoft.graph.security.automation.playbook](resources/security-automation-playbook) objects.

Each page contains up to 25 playbooks. If the response includes `@odata.nextLink`, use the entire URL to request the next page. Continue until the response no longer includes `@odata.nextLink`.

## Examples

### Request

List playbooks to find the ID of one you want to read or run.

```http
GET https://graph.microsoft.com/beta/security/automation/playbooks
```

### Response

Each item contains metadata, not the script, test script, or documentation.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "id": "9f1c8a52-6d2e-4d0b-8f1a-9e2b7c3d4e5f",
      "displayName": "Log a sample message for an alert",
      "status": "active",
      "input": "alert",
      "createdDateTime": "2026-08-09T12:30:00Z",
      "createdBy": "operator@contoso.com",
      "lastModifiedDateTime": "2026-08-09T12:30:00Z",
      "lastModifiedBy": "operator@contoso.com"
    }
  ]
}
```