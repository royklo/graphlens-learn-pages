---
ms.date: 2026-03-18T00:00:00.0000000Z
updated_at: 2026-05-12T23:36:00.0000000Z
git_commit_id: 22750f6ff817fc0422906dab77de2c33619a4e12
---

# Get configurationBaseline - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Read the properties and relationships of a [configurationBaseline](resources/configurationbaseline) object that is attached to a specific monitor.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ConfigurationMonitoring.Read.All | ConfigurationMonitoring.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ConfigurationMonitoring.Read.All | ConfigurationMonitoring.ReadWrite.All |

## HTTP request

```http
GET /admin/configurationManagement/configurationMonitors/{configurationMonitorId}/baseline
```

## Optional query parameters

This method supports the `$select` OData query parameter to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [configurationBaseline](resources/configurationbaseline) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/v1.0/admin/configurationManagement/configurationMonitors/b86049ce-0180-404e-803a-5616d49290d7/baseline
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#admin/configurationManagement/configurationMonitors('f1b46220-74af-4347-9ac7-89fe17d57bd7')/baseline/$entity",
  "@microsoft.graph.tips": "Use $select to choose only the properties your app needs, as this can lead to performance improvements. For example: GET admin/configurationManagement/configurationMonitors('<guid>')/baseline?$select=description,displayName",
  "id": "5b15be20-897f-4b79-85a6-97871c708f6f",
  "displayName": "Demo Baseline",
  "description": "This is a baseline with SharedMailbox, AcceptedDomain and MailContact",
  "parameters": [],
  "resources": [
    {
      "displayName": "TestSharedMailbox Resource",
      "resourceType": "microsoft.exchange.sharedmailbox",
      "properties": {
        "DisplayName": "TestSharedMailbox",
        "Alias": "testSharedMailbox",
        "Identity": "TestSharedMailbox",
        "Ensure": "Present",
        "PrimarySmtpAddress": "testSharedMailbox@contoso.onmicrosoft.com",
        "EmailAddresses": [
          "abc@contoso.onmicrosoft.com"
        ]
      }
    },
    {
      "displayName": "Accepted Domain",
      "resourceType": "microsoft.exchange.accepteddomain",
      "properties": {
        "Identity": "contoso.onmicrosoft.com",
        "DomainType": "InternalRelay",
        "Ensure": "Present"
      }
    },
    {
      "displayName": "Mail Contact Resource",
      "resourceType": "microsoft.exchange.mailcontact",
      "properties": {
        "Name": "Chris",
        "DisplayName": "Chris",
        "ExternalEmailAddress": "SMTP:chris@fabrikam.com",
        "Alias": "Chrisa",
        "Ensure": "Present"
      }
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/configurationbaseline-get?view=graph-rest-beta&accept=text/markdown)
