---
updated_at: 2026-12-09T00:35:00.0000000Z
---

# security: getHuntingSchema - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve the advanced hunting schema accessible to the caller, including tables and functions available for [advanced hunting](/en-us/microsoft-365/security/defender/advanced-hunting-overview?view=o365-worldwide&amp;preserve-view=true) with Microsoft Defender XDR. This API supports delegated access on behalf of a signed-in user and application-only access without a signed-in user.

For delegated access, the returned schema reflects the signed-in user's effective permissions. Each user within a tenant may have a different effective schema depending on their role and access level.

For application-only access, the application must have the **ThreatHunting.Read.All** application permission granted for the tenant. The returned schema is evaluated in the tenant's application authorization context, rather than against a signed-in user's roles, and reflects the hunting tables and functions available to that context. Saved function metadata includes tenant-shared saved functions, not a user's private saved functions.

This function returns both table and function metadata in a [huntingSchemaResult](resources/security-huntingschemaresult). To retrieve only table metadata as a collection, use [getHuntingSchemaTables](security-security-gethuntingschematables).

Common use cases include:

- **Preventing unauthorized queries**: Determine which tables and functions the caller can access before executing Kusto queries, reducing the risk of authorization failures.
- **Permission-aware query generation**: Enable applications and tools to construct queries dynamically based on the caller's effective schema.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatHunting.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatHunting.Read.All | Not available. |

Important

For delegated access, the signed-in user must also be assigned a [Microsoft Defender XDR Unified RBAC role](/en-us/microsoft-365/security/defender/manage-rbac) that grants permission to run advanced hunting queries, or one of the following Microsoft Entra ID roles which provide only the least privilege necessary: **Security Reader**, **Security Operator**, **Security Administrator**. This signed-in-user role requirement doesn't apply to application-only access, which is authorized using the application's granted application permission.

## HTTP request

```http
GET /security/getHuntingSchema
```

## Function parameters

This method doesn't support any OData query parameters to customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [huntingSchemaResult](resources/security-huntingschemaresult) in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/security/getHuntingSchema
```

---

### Response

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "tables": [
    {
      "name": "DeviceProcessEvents",
      "description": "Process creation and related events",
      "columns": [
        {
          "name": "Timestamp",
          "dataType": "DateTime",
          "description": "Date and time when the record was generated"
        },
        {
          "name": "DeviceId",
          "dataType": "String",
          "description": "Unique identifier for the device in the service"
        },
        {
          "name": "DeviceName",
          "dataType": "String",
          "description": "Fully qualified domain name (FQDN) of the device"
        }
      ]
    },
    {
      "name": "DeviceNetworkEvents",
      "description": "Network connection and related events",
      "columns": [
        {
          "name": "Timestamp",
          "dataType": "DateTime",
          "description": "Date and time when the record was generated"
        },
        {
          "name": "DeviceId",
          "dataType": "String",
          "description": "Unique identifier for the device in the service"
        }
      ]
    }
  ],
  "functions": {
    "builtInFunctions": [
      {
        "huntingFunctionId": 1,
        "name": "FileProfile",
        "path": "Built-in",
        "documentation": "Enriches query results with file information such as file name, size, and hash.",
        "inputParameters": [
          {
            "name": "SHA1",
            "cslType": "string",
            "defaultValue": null
          }
        ],
        "outputColumns": [
          {
            "name": "SHA1",
            "dataType": "String",
            "description": "SHA-1 hash of the file"
          },
          {
            "name": "SHA256",
            "dataType": "String",
            "description": "SHA-256 hash of the file"
          }
        ]
      }
    ],
    "savedFunctions": [
      {
        "huntingFunctionId": 100,
        "name": "MyCustomQuery",
        "path": "Shared",
        "description": "A custom query that filters device events by severity.",
        "createdBy": "user@contoso.com",
        "lastModifiedBy": "user@contoso.com",
        "lastModifiedDateTime": "2026-04-15T10:30:00Z",
        "inputParameters": [],
        "outputColumns": [
          {
            "name": "DeviceId",
            "dataType": "String",
            "description": "Unique identifier for the device"
          }
        ]
      }
    ]
  }
}
```