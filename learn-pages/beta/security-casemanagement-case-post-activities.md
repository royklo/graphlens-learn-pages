---
ms.date: 2026-05-29T00:00:00.0000000Z
updated_at: 2026-10-28T00:48:00.0000000Z
git_commit_id: d5516672e2037baa5c7cbeecb862d006392ce5df
---

# Create case activity - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.security.caseManagement

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [comment](resources/security-casemanagement-comment) activity for a [case](resources/security-casemanagement-case).

Note

A case supports a maximum of 100 comments.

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
POST /security/caseManagement/cases/{caseId}/activities
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [microsoft.graph.security.caseManagement.activity](resources/security-casemanagement-activity) object. To create a comment, include `@odata.type` with `#microsoft.graph.security.caseManagement.comment` and the **message** property. Audit log activities are system generated and can't be created by clients.

You can specify the following properties when creating an **activity**.

| Property | Type | Description |
| --- | --- | --- |
| @odata.type | String | The OData type of the concrete activity. To create a comment, use `#microsoft.graph.security.caseManagement.comment`. Required. |
| message | String | The comment body. The maximum length is 1,000 characters for [incident cases](resources/security-casemanagement-incidentcase) and 5,000 characters for [generic cases](resources/security-casemanagement-genericcase). Required. |

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.security.caseManagement.activity](resources/security-casemanagement-activity) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/security/caseManagement/cases/{caseId}/activities
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.caseManagement.comment",
  "message": "This is a comment for the case."
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.caseManagement.comment",
  "id": "d2a408d7-9023-4e99-ac69-2e00b36314eb",
  "message": "This is a comment for the case.",
  "createdDateTime": "2026-05-20T11:12:28Z",
  "createdBy": "user@contoso.com",
  "lastModifiedDateTime": "2026-05-20T11:18:45Z",
  "lastModifiedBy": "user@contoso.com"
}
```