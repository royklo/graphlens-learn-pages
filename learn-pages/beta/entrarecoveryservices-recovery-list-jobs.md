---
ms.date: 2026-03-04T00:00:00.0000000Z
updated_at: 2026-10-22T00:39:00.0000000Z
git_commit_id: 1a41fe1d73e794ae4221c2a7293795d70f0674b3
---

# List jobs - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.entraRecoveryServices

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of all recovery [recoveryJobBase](resources/entrarecoveryservices-recoveryjobbase) objects (both preview and recovery jobs) across all snapshots for the tenant.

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
GET /directory/recovery/jobs
```

## Optional query parameters

This method supports the `$select`, `$top`, `$filter`, and `$orderby` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters). The default and maximum page sizes are 100 and 999 job objects respectively.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [microsoft.graph.entraRecoveryServices.recoveryJobBase](resources/entrarecoveryservices-recoveryjobbase) objects in the response body. The response uses `@odata.type` annotations to differentiate between [recoveryPreviewJob](resources/entrarecoveryservices-recoverypreviewjob) and [recoveryJob](resources/entrarecoveryservices-recoveryjob) objects.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/directory/recovery/jobs
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#directory/recovery/jobs",
  "value": [
    {
      "@odata.type": "#microsoft.graph.entraRecoveryServices.recoveryPreviewJob",
      "id": "d3f8e7e8-7e87-4a7f-9d2c-c1c2d7e8e1f1",
      "status": "successful",
      "targetStateDateTime": "2024-08-26T02:30:00Z",
      "jobStartDateTime": "2024-08-26T06:40:00Z",
      "jobCompletionDateTime": "2024-08-26T08:50:00Z",
      "filteringCriteria": null,
      "totalChangedObjectsCalculated": 2000,
      "totalChangedLinksCalculated": 300
    },
    {
      "@odata.type": "#microsoft.graph.entraRecoveryServices.recoveryJob",
      "id": "3f4a6b60-7c1e-4e7c-9c7b-13f8d44b20c4",
      "status": "successful",
      "targetStateDateTime": "2024-08-26T02:30:00Z",
      "jobStartDateTime": "2024-08-26T08:30:00Z",
      "jobCompletionDateTime": "2024-08-26T13:30:00Z",
      "filteringCriteria": null,
      "totalChangedObjectsCalculated": 1024,
      "totalChangedLinksCalculated": 124,
      "totalObjectsModified": 1024,
      "totalLinksModified": 124,
      "totalFailedChanges": 0
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/entrarecoveryservices-recovery-list-jobs?view=graph-rest-1.0&accept=text/markdown)
