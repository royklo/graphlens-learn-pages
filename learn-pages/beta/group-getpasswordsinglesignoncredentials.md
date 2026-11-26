---
ms.date: 2024-06-21T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# group: getPasswordSingleSignOnCredentials - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get the list of password-based single sign-on credentials for a [group](resources/group). This API returns the encrypted passwords as null.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Directory.AccessAsUser.All | Application.ReadWrite.All, Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /groups/{groupsId}/getPasswordSingleSignOnCredentials
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this action returns a `200 OK` response code and a [passwordSingleSignOnCredentialSet](resources/passwordsinglesignoncredentialset) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/groups/314ac440-129f-4cb3-ad61-24ef4a7de1d9/getPasswordSingleSignOnCredentials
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
  "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#Collection(microsoft.graph.passwordSingleSignOnCredentialSet)",
  "value": [
    {
      "id": "314ac440-129f-4cb3-ad61-24ef4a7de1d9",
      "credentials": [
        {
          "fieldId": "param_userName",
          "value": "xyz@company.com",
          "type": "username"
        },
        {
          "fieldId": "param_password",
          "value": null,
          "type": "password"
        }
      ]
    },
    {
      "id": "b097509f-96a3-4e66-ae01-9d5a337be55f",
      "credentials": [
        {
          "fieldId": "param_email",
          "value": "xyz@company.com",
          "type": "username"
        },
        {
          "fieldId": "param_password",
          "value": null,
          "type": "password"
        }
      ]
    }
  ]
}
```