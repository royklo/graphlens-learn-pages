---
ms.date: 2026-03-10T00:00:00.0000000Z
updated_at: 2026-09-25T00:35:00.0000000Z
git_commit_id: 62e6da2d5f8651cbdc81c9a5a92a48ba7fd1108d
---

# List relatedTenants - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of [relatedTenant](resources/tenantgovernanceservices-relatedtenant) objects and their properties, including relationship metrics.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | TenantGovernance-RelatedTenant.Read.All | TenantGovernance-RelatedTenant.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | TenantGovernance-RelatedTenant.Read.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json). The following least privileged roles are supported for this operation.

- Tenant Governance Administrator
- Global Reader
- Tenant Governance Reader

## HTTP request

```http
GET /directory/tenantGovernance/relatedTenants
```

## Optional query parameters

This method doesn't support OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [relatedTenant](resources/tenantgovernanceservices-relatedtenant) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/directory/tenantGovernance/relatedTenants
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#directory/tenantGovernance/relatedTenants",
  "value": [
    {
      "@odata.type": "#microsoft.graph.relatedTenant",
      "id": "aaaabbbb-0000-cccc-1111-dddd2222eeee",
      "createdDateTime": "2026-02-15T05:34:29.4426526Z",
      "b2BRegistrationMetrics": {
        "initial": {
          "createdDateTime": "2026-02-13T20:54:25Z",
          "watermarkDateTime": "2026-02-12T00:00:00Z",
          "inboundTotalUsers": 1,
          "outboundTotalUsers": 0
        },
        "recent": {
          "updateDateTime": "2026-02-16T23:13:49Z",
          "watermarkDateTime": "2026-02-15T00:00:00Z",
          "inboundTotalUsers": 0,
          "outboundTotalUsers": 0
        }
      },
      "b2BSignInActivityMetrics": {
        "initial": {
          "createdDateTime": "2026-02-17T08:08:23Z",
          "watermarkDateTime": "2026-02-15T00:00:00Z",
          "inboundMonthlyTotalUsers": 1,
          "outboundMonthlyTotalUsers": 0,
          "inboundMonthlyTotalApplications": 10,
          "outboundMonthlyTotalApplications": 0
        },
        "recent": {
          "updateDateTime": "2026-02-17T08:08:23Z",
          "watermarkDateTime": "2026-02-15T00:00:00Z",
          "inboundMonthlyTotalUsers": 1,
          "outboundMonthlyTotalUsers": 0,
          "inboundMonthlyTotalApplications": 10,
          "outboundMonthlyTotalApplications": 0
        }
      },
      "appB2BSignInActivityMetrics": {
        "initial": {
          "createdDateTime": "2026-02-17T08:08:23Z",
          "watermarkDateTime": "2026-02-15T00:00:00Z",
          "inboundMonthlyTotalUsers": 1,
          "outboundMonthlyTotalUsers": 0,
          "inboundMonthlyTotalApplications": 1,
          "outboundMonthlyTotalApplications": 0
        },
        "recent": {
          "updateDateTime": "2026-02-17T08:08:23Z",
          "watermarkDateTime": "2026-02-15T00:00:00Z",
          "inboundMonthlyTotalUsers": 1,
          "outboundMonthlyTotalUsers": 0,
          "inboundMonthlyTotalApplications": 1,
          "outboundMonthlyTotalApplications": 0
        }
      },
      "multiTenantApplicationMetrics": null,
      "billingMetrics": null
    },
    {
      "@odata.type": "#microsoft.graph.relatedTenant",
      "id": "bbbbcccc-1111-dddd-2222-eeee3333ffff",
      "createdDateTime": "2026-02-16T05:35:45.2357127Z",
      "b2BRegistrationMetrics": null,
      "b2BSignInActivityMetrics": null,
      "appB2BSignInActivityMetrics": null,
      "multiTenantApplicationMetrics": {
        "initial": {
          "createdDateTime": "2026-02-15T08:29:31Z",
          "watermarkDateTime": "2026-02-14T00:00:00Z",
          "inboundMonthlyTotalApplications": 10,
          "outboundMonthlyTotalApplications": 0
        },
        "recent": {
          "updateDateTime": "2026-02-15T08:29:31Z",
          "watermarkDateTime": "2026-02-14T00:00:00Z",
          "inboundMonthlyTotalApplications": 10,
          "outboundMonthlyTotalApplications": 0
        }
      },
      "billingMetrics": null
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/tenantgovernanceservices-list-relatedtenants?view=graph-rest-1.0&accept=text/markdown)
