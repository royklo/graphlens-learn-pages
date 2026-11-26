---
ms.date: 2024-06-21T00:00:00.0000000Z
updated_at: 2026-05-21T00:47:00.0000000Z
git_commit_id: a26178e7ffd01ab19e005e14374140e465b5d399
---

# Create subcategoryTemplate - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph.security

Create a new [subcategoryTemplate](resources/security-subcategorytemplate) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | RecordsManagement.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | RecordsManagement.ReadWrite.All | Not available. |

## HTTP request

```http
POST /security/labels/categories/{categoryTemplateId}/subcategories
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [microsoft.graph.security.subcategoryTemplate](resources/security-subcategorytemplate) object.

You can specify the following properties when creating a **subcategoryTemplate**.

| Property | Type | Description |
| --- | --- | --- |
| displayName | String | Unique string that defines a sub-category name. Inherited from [microsoft.graph.security.filePlanDescriptorTemplate](resources/security-fileplandescriptor). Optional. |

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.security.subcategoryTemplate](resources/security-subcategorytemplate) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/security/labels/categories/{categoryTemplateId}/subcategories
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.subcategoryTemplate",
  "displayName": "Vendor Invoice",
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.subcategoryTemplate",
  "id": "2ac39915-dbeb-e933-82e2-92b981835fa0",
  "displayName": "Vendor Invoice",
  "createdBy":  {
        "user": {
          "id": "efee1b77-fb3b-4f65-99d6-274c11914d12",
          "displayName": "Admin"
        }
      },
      "createdDateTime": "2021-03-24T02:09:08Z"
    }
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/security-categorytemplate-post-subcategories?view=graph-rest-beta&accept=text/markdown)
