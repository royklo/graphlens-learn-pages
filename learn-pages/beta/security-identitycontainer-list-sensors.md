---
ms.date: 2024-09-10T00:00:00.0000000Z
updated_at: 2026-06-05T00:35:00.0000000Z
git_commit_id: ff6a6f43a0d99b07a6e4cfeccd779c9cc43db0a8
---

# List sensors - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [sensor](resources/security-sensor) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | SecurityIdentitiesSensors.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | SecurityIdentitiesSensors.Read.All | Not available. |

## HTTP request

```http
GET /security/identities/sensors
```

## Optional query parameters

This method supports the `$count`, `$filter`, `$skip`, and `$top` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.security.sensor](resources/security-sensor) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/identities/sensors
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
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.sensor",
      "id": "b3c1b5fc-828c-45fa-a1e1-10d74f6d6e9c",
      "displayName": "DC1",
      "sensorType": "domainControllerIntegrated",
      "version": "2.239.18124.58593",
      "deploymentStatus": "upToDate",
      "createdDateTime": "2023-11-16T09:41:24.2585071Z",
      "domainName": "domain1.test.local",
      "healthStatus": "healthy",
      "openHealthIssuesCount": 0,
      "settings": {
        "@odata.type": "microsoft.graph.security.sensorSettings",
        "description": "dc1 settings",
        "domainControllerDnsNames": [
            "DC1.domain1.test.local"
        ],
        "isDelayedDeploymentEnabled": true
      },
      "serviceStatus": "running",
      "migrationState": "readyForMigration"
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-identitycontainer-list-sensors?view=graph-rest-1.0&accept=text/markdown)
