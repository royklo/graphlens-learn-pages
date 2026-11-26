---
ms.date: 2024-04-17T00:00:00.0000000Z
updated_at: 2026-05-14T00:20:00.0000000Z
git_commit_id: ebcc90c614c965aed201b7442bf7cc9bec8571cf
---

# user: exportPersonalData - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Submit a data policy operation request from a company administrator or an application to export an organizational user's data. This data includes the user's data stored in OneDrive and their activity reports. For more information about exporting data while complying with regulations, see [Data Subject Requests and the GDPR and CCPA](/en-us/compliance/regulatory/gdpr-data-subject-requests).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | User.Export.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | User.Export.All | Not available. |

> 
> **Note:** The export can only be performed by a company administrator when delegated permissions are used.

## HTTP request

```http
POST /users/{id}/exportPersonalData

```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, provide a JSON object with the following parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| storageLocation | String | A shared access signature (SAS) URL to an Azure Storage account, to where data should be exported. |

## Response

If successful, this method returns a `202 Accepted` response code. It doesn't return anything in the response body. The response contains the following response headers.

| Name | Description |
| --- | --- |
| Location | URL to check on the status of the request. |
| Retry-After | Time period in seconds. Request maker should wait this long after submitting a request to check for the status. |

## Example

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/users/{id}/exportPersonalData
Content-type: application/json

{
  "storageLocation": "storageLocation-value"
}
```

---

### Response

```http
{
  Location: https://graph.microsoft.com/v1.0/dataPolicyOperations/d007e3da-cd9b-4b02-8d66-422403c53e3f
  Retry-After: 60
}
```

```http
HTTP/1.1 202 Accepted
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/user-exportpersonaldata?view=graph-rest-beta&accept=text/markdown)
