---
ms.date: 2025-07-18T00:00:00.0000000Z
updated_at: 2026-11-03T00:35:00.0000000Z
git_commit_id: 1cb2961f010f8d6421ced4678dfa8ca9a61840e2
---

# List assignmentErrors - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.cloudLicensing

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [assignmentError](resources/cloudlicensing-assignmenterror) objects within an organization or affecting a specific user.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudLicensing.Read | CloudLicensing.Read.All, User-CloudLicensing.Read.All, User.Read.All, User.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudLicensing.Read.All | User-CloudLicensing.Read.All, User.Read.All, User.ReadWrite.All, Directory.Read.All, Directory.ReadWrite.All |

## HTTP request

To list the assignment errors for the signed-in user using delegated (`/me`) permissions:

```http
GET /me/cloudLicensing/assignmentErrors
```

To list the assignment errors using either delegated or application permissions:

```http
GET /admin/cloudLicensing/assignmentErrors
GET /users/{userId}/cloudLicensing/assignmentErrors
```

## Optional query parameters

This method supports the `$select`, `$top`, `$expand`, and `$filter` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.cloudLicensing.assignmentError](resources/cloudlicensing-assignmenterror) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/admin/cloudLicensing/assignmentErrors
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
      "@odata.type": "#microsoft.graph.cloudLicensing.assignmentError",
      "code": "MissingDependency",
      "id": "33ca790e-ed9f-b975-9ada-503e02e2b933",
      "message": "Service plan 0337d124-4da1-45e4-9b28-936079cc72bb cannot be assigned without service plan f1df97e2-b3d9-4c17-b931-30fdbfeb5c18, which this user does not currently have.",
      "occurrenceDateTime": "2024-09-22T17:11:10.6635939+00:00",
      "skuId": "f48db87f-583c-486e-a6de-096155d8fb8f"
    }
  ]
}
```