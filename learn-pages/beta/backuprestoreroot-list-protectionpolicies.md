---
ms.date: 2024-08-03T00:00:00.0000000Z
updated_at: 2026-03-04T01:01:00.0000000Z
git_commit_id: f8ea9b447b4302c3d598252c8fe2115257d78f2a
---

# List protectionPolicyBase - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List all the protection policies available in a tenant.

Read the properties and relationships of a [protectionPolicyBase](resources/protectionpolicybase) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | BackupRestore-Configuration.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | BackupRestore-Configuration.Read.All | Not available. |

## HTTP request

```http
GET /solutions/backupRestore/protectionPolicies
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [protectionPolicyBase](resources/protectionpolicybase) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/solutions/backupRestore/ProtectionPolicies
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Location: https://graph.microsoft.com/beta/solutions/backupRestore/ProtectionPolicies

{
  "@odata.context": "/solutions/backupRestore/$metadata#ProtectionPolicies",
  "@odata.nextLink": "https://graph.microsoft.com/beta/solutions/backuprestore/ProtectionPolicies?$skiptoken=M2UyZDAwMDAwMDMxMzkzYTMyNjQ2MTM0NjMzMjM5NjYzNjY0MzczMDM0MzE2NTYzNjEzNzMwNjIzNjMzMzg2MjM0MzM2NDM0MzUzNDMzMzc0MDc0Njg3MjY1NjE2NDJlNzYzMjAxZThmYjY4M2Y3ODAxMDAwMDg4NjA5ODdhNzgwMTAwMDB8MTYxNjk2NDUwOTgzMg%3d%3d",
  "value": [
    {
      "@odata.type": "#microsoft.graph.sharePointProtectionPolicy",
      "id": "b218eb4a-ea72-42bd-8f0b-d0bbf794bec7",
      "displayName": "SharePoint Protection Policy",
      "status": "inactive",
      "isEnabled": false,
      "createdBy": {
        "application": {
          "id": "1fec8e78-bce4-4aaf-ab1b-5451cc387264",
          "displayName": "Microsoft Enhanced Restore"
        },
        "user": {
          "email": "User1@contoso.com",
          "id": "845457dc-4bb2-4815-bef3-8628ebd1952e",
          "displayName": "User1"
        }
      },
      "createdDateTime": "2015-06-19T12:01:03.45Z",
      "lastModifiedBy": {
        "application": {
          "id": "1fec8e78-bce4-4aaf-ab1b-5451cc387264",
          "displayName": "Microsoft Enhanced Restore"
        },
        "user": {
          "email": "User2@contoso.com",
          "id": "845457dc-4bb2-4815-bef3-8628ebd1952e",
          "displayName": "User2"
        }
      },
      "lastModifiedDateTime": "2015-06-19T12:01:03.45Z",
      "offboardRequestedDateTime": "2015-06-20T09:30:00Z",
      "retentionSettings": [
        {
          "interval": "R/PT10M",
          "period": "P2W"
        },
        {
          "interval": "R/P1W",
          "period": "P1Y"
        }
      ]
    },
    {
      "@odata.type": "#microsoft.graph.exchangeProtectionPolicy",
      "id": "945457dc-4bb2-4815-bef3-8628ebd1952e",
      "displayName": "Exchange Protection Policy",
      "status": "active",
      "isEnabled": true,
      "createdBy": {
        "application": {
          "id": "1fec8e78-bce4-4aaf-ab1b-5451cc387264",
          "displayName": "Microsoft Enhanced Restore"
        },
        "user": {
          "email": "User1@contoso.com",
          "id": "845457dc-4bb2-4815-bef3-8628ebd1952e",
          "displayName": "User1"
        }
      },
      "createdDateTime": "2015-06-19T12:01:03.45Z",
      "lastModifiedBy": {
        "application": {
          "id": "1fec8e78-bce4-4aaf-ab1b-5451cc387264",
          "displayName": "Microsoft Enhanced Restore"
        },
        "user": {
          "email": "User2@contoso.com",
          "id": "845457dc-4bb2-4815-bef3-8628ebd1952e",
          "displayName": "User2"
        }
      },
      "lastModifiedDateTime": "2015-06-19T12:01:03.45Z",
      "offboardRequestedDateTime": "2016-01-01T00:00:00Z",
      "retentionSettings": [
        {
          "interval": "R/PT10M",
          "period": "P2W"
        },
        {
          "interval": "R/P1W",
          "period": "P1Y"
        }
      ]
    },
    {
      "@odata.type": "#microsoft.graph.oneDriveForBusinessProtectionPolicy",
      "id": "785457dc-4bb2-4815-bef3-8628ebd1952e",
      "displayName": "OneDrive Protection",
      "status": "updating",
      "isEnabled": true,
      "createdBy": {
        "application": {
          "id": "1fec8e78-bce4-4aaf-ab1b-5451cc387264",
          "displayName": "Microsoft Enhanced Restore"
        },
        "user": {
          "email": "User1@contoso.com",
          "id": "845457dc-4bb2-4815-bef3-8628ebd1952e",
          "displayName": "User1"
        }
      },
      "createdDateTime": "2015-06-19T12:01:03.45Z",
      "lastModifiedBy": {
        "application": {
          "id": "1fec8e78-bce4-4aaf-ab1b-5451cc387264",
          "displayName": "Microsoft Enhanced Restore"
        },
        "user": {
          "email": "User2@contoso.com",
          "id": "845457dc-4bb2-4815-bef3-8628ebd1952e",
          "displayName": "User2"
        }
      },
      "lastModifiedDateTime": "2015-06-19T12:01:03.45Z",
      "offboardRequestedDateTime": "2024-01-15T10:00:00Z",
      "retentionSettings": [
        {
          "interval": "R/PT10M",
          "period": "P2W"
        },
        {
          "interval": "R/P1W",
          "period": "P1Y"
        }
      ]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/backuprestoreroot-list-protectionpolicies?view=graph-rest-1.0&accept=text/markdown)
