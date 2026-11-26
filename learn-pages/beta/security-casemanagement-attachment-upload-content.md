---
ms.date: 2026-08-04T00:00:00.0000000Z
updated_at: 2026-09-05T00:43:00.0000000Z
git_commit_id: c423144b2d98a55ccdfc2c0a2a0e02dd104b27ac
---

# Upload attachment content - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.caseManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Upload binary content for an [attachment](resources/security-casemanagement-attachment). Create the attachment metadata first by using [Create case attachment](security-casemanagement-case-post-attachments).

The maximum file size is 100 MB. Upload files in chunks of no more than 1 MB. For files larger than 1 MB, send one PUT request for each chunk until all byte ranges are uploaded.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CaseManagement.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CaseManagement.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This API supports the following built-in roles:

- Global Reader
- Security Reader
- Security Operator
- Security Administrator

## HTTP request

```http
PUT /security/caseManagement/cases/{caseId}/attachments/{attachmentId}/content
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Range | The zero-based, inclusive byte range of the chunk and the total file size, in the format `bytes {start}-{end}/{total}`. The total must match the attachment **fileSize**. Required. |
| Content-Type | `application/octet-stream`. Required. |

## Request body

Supply a binary content chunk of no more than 1 MB.

## Response

When all chunks are uploaded successfully, this method returns a `201 Created` response code and no response body.

After upload completes, the service asynchronously scans the attachment for malware. The content isn't available to download until scanning completes successfully.

## Examples

### Request

The following example uploads an 11-byte file in one chunk.

# [HTTP](#tab/http)
```http
PUT https://graph.microsoft.com/beta/security/caseManagement/cases/{caseId}/attachments/{attachmentId}/content
Content-Type: application/octet-stream
Content-Range: bytes 0-10/11

hello world
```

---

### Response

The following example shows the response after the upload completes.

```http
HTTP/1.1 201 Created
```