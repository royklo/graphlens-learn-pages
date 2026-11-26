---
ms.date: 2025-05-07T00:00:00.0000000Z
updated_at: 2026-03-19T00:37:00.0000000Z
git_commit_id: 73bf211ffd3664cf871200461c72c04c292cf3a0
---

# incidentTask: executeResponseAction - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Execute a remediation action on a Microsoft Defender XDR incident task. Only the following **actionType** values are supported for automated execution: `collectInvestigationPackage`, `isolateDevice`, `unRestrictAppExecution`, `unIsolateDevice`, `restrictAppExecution`, `runAntiVirusScan`, `stopAndQuarantineFile`, `submitIocRule`.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Security Operator
- Security Administrator

## HTTP request

```http
POST /security/incidentTasks/{incidentTaskId}/executeResponseAction
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `204 No Content` response code. If a status code other than 2xx or 404 is returned or if a provider times out, see [Microsoft Graph Security API error responses](resources/security-error-codes).

Note

Attempting to execute a response action with an unsupported actionType will return a `400 Bad Request` error with the message "Currently {incidentTask.ActionType} is not supported".

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/security/incidentTasks/213213/executeResponseAction
```

---

### Response

```http
HTTP/1.1 204 No Content
```