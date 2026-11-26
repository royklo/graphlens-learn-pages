---
ms.date: 2026-03-04T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# List recoveryJobs - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.entraRecoveryServices

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [recoveryJob](resources/entrarecoveryservices-recoveryjob) objects for a specific snapshot.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Entra Backup Reader
- Entra Backup Administrator

## HTTP request

```http
GET /directory/recovery/snapshots/{snapshot-id}/recoveryJobs
```

## Optional query parameters

This method supports the `$select`, `$top`, `$filter`, and `$orderby` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters). The default and maximum page sizes are 100 and 999 recovery job objects respectively.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.entraRecoveryServices.recoveryJob](resources/entrarecoveryservices-recoveryjob) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/directory/recovery/snapshots/MjAyNC0wOC0yNlQwMjozMDowMFo=/recoveryJobs
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#directory/recovery/snapshots/MjAyNC0wOC0yNlQwMjozMDowMFo=./recoveryJobs",  
  "value": 
  [
    {
      "id": "d3f8e7e8-7e87-4a7f-9d2c-c1c2d7e8e1f1", 
      "status": "successful",
      "targetStateDateTime": "2024-08-26T02:30:00Z" ,
      "jobStartDateTime":  "2024-08-26T08:30:00Z",
      "jobCompletionDateTime": "2024-08-26T13:30:00Z",
      "totalObjectsModified": 1024,
      "totalLinksModified": 124,
      "totalFailedChanges": 0,
      "totalChangedObjectsCalculated" : 1024,
      "totalChangedLinksCalculated" : 124,
      "filteringCriteria": null
    },
    {
      "id": "a1b2c3d4-5e6f-7a8b-9c0d-e1f2a3b4c5d6", 
      "status": "successful",
      "targetStateDateTime": "2025-08-26T02:30:00Z" ,
      "jobStartDateTime":  "2025-08-26T08:30:00Z",
      "jobCompletionDateTime": "2025-08-26T13:30:00Z",
      "totalObjectsModified": 2048,
      "totalLinksModified": 256,
      "totalFailedChanges": 0,
      "totalChangedObjectsCalculated" : 2304,
      "totalChangedLinksCalculated" : 2304,
      "filteringCriteria": null
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/entrarecoveryservices-snapshot-list-recoveryjobs?view=graph-rest-1.0&accept=text/markdown)
