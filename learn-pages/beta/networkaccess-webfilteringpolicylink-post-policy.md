---
ms.date: 2026-09-09T00:00:00.0000000Z
updated_at: 2026-11-13T00:36:00.0000000Z
git_commit_id: d782f34774c5355c5f102f3d51d42829671036aa
---

# Add policy - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Associate a [webFilteringPolicy](resources/networkaccess-webfilteringpolicy) with a web filtering policy link.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
POST /networkAccess/filteringProfiles/{filteringProfileId}/policies/{policyLinkId}/policy/$ref
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON object that identifies the [webFilteringPolicy](resources/networkaccess-webfilteringpolicy) to associate.

| Property | Type | Description |
| --- | --- | --- |
| @odata.id | String | The URL of the web filtering policy to associate. Required. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/networkAccess/filteringProfiles/d734d2de-f2df-4b4a-8c4c-5111f8878275/policies/70405a6c-b823-4521-8981-de9d08a21f8f/policy/$ref
Content-Type: application/json

{
  "@odata.id": "https://graph.microsoft.com/beta/networkAccess/webFilteringPolicies/bb1d249e-0691-477c-aae4-adfca179746a"
}
```

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```