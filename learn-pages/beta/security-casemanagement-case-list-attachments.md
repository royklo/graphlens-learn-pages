---
ms.date: 2026-05-29T00:00:00.0000000Z
updated_at: 2026-08-26T00:36:00.0000000Z
git_commit_id: e6ab4c5dcebc245df6602f42b45c3413c5a5f91d
---

# List case attachments - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.caseManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [attachment](resources/security-casemanagement-attachment) objects for a [case](resources/security-casemanagement-case).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CaseManagement.Read.All | CaseManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CaseManagement.Read.All | CaseManagement.ReadWrite.All |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This API supports the following built-in roles:

- Global Reader
- Security Reader
- Security Operator
- Security Administrator

## HTTP request

```http
GET /security/caseManagement/cases/{caseId}/attachments
```

## Optional query parameters

This method supports the `$select` OData query parameter. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [attachment](resources/security-casemanagement-attachment) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/security/caseManagement/cases/{caseId}/attachments
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.security.caseManagement.attachment",
      "id": "1719f11c-21e9-acf2-85db-ade533556fba",
      "createdDateTime": "2026-05-20T11:12:28Z",
      "createdBy": "user@contoso.com",
      "lastModifiedDateTime": "2026-05-20T11:18:45Z",
      "lastModifiedBy": "user@contoso.com",
      "displayName": "Case MS-001 Attachment",
      "description": "Screenshot of suspicious sign-in activity",
      "fileSize": 1000,
      "fileExtension": ".jpeg",
      "scanResult": "noThreatsFound",
      "origin": {
        "@odata.type": "microsoft.graph.security.caseManagement.attachmentOrigin",
        "resourceId": "987757fb-6ef4-1061-17e7-9de0d088e1dd",
        "resourceType": "case"
      }
    }
  ]
}
```