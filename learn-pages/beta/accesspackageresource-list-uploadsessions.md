---
ms.date: 2026-04-01T00:00:00.0000000Z
updated_at: 2026-06-06T00:39:00.0000000Z
git_commit_id: 079340ab74ca3ef01af41b529b67f9840cfdf402
---

# List customDataProvidedResourceUploadSession objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [customDataProvidedResourceUploadSession](resources/customdataprovidedresourceuploadsession) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementManagement.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EntitlementManagement.ReadWrite.All | Not available. |

Tip

For delegated access using work or school accounts, the signed-in user must be assigned an administrator role with supported role permissions through one of the following options:

- A [role in the Entitlement Management system](/en-us/entra/id-governance/entitlement-management-delegate) where the least privileged role is *Catalog owner*. **This is the least privileged option**.
- More privileged [Microsoft Entra roles](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json)supported for this operation:
    - Identity Governance Administrator

In app-only scenarios, the calling app can be assigned one of the preceding supported roles instead of the `EntitlementManagement.ReadWrite.All` application permission. The *Catalog owner* role is less privileged than the `EntitlementManagement.ReadWrite.All` application permission.

For more information, see [Delegation and roles in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate) and [how to delegate access governance to access package managers in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate-managers).

## HTTP request

```http
GET /identityGovernance/catalogs/{catalogId}/accessPackageResources/{accessPackageResourceId}/uploadSessions
```

## Optional query parameters

This method supports the `$expand`, `$filter`, `$top`, `$skip`, `$orderby`, `$count` OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

\*\* Example queries for nested `$filter` and `$orderby` supported for the **files** relationship of type **customDataProvidedResourceUploadSession**.

| Property | Operators | Example |
| --- | --- | --- |
| name | `eq`, `ne` | `$expand=files($filter=name eq 'building-a-access.csv')` |
| size | `eq`, `ne`, `gt`, `ge`, `lt`, `le` | `$expand=files($filter=size gt 1000000)` |
| uploadedDateTime | `eq`, `ne`, `gt`, `ge`, `lt`, `le` | `$expand=files($filter=uploadedDateTime ge 2026-01-01T00:00:00Z)` |

The **name**, **size**, and **uploadedDateTime** proeprties also support `$orderby` as shown in the following examples:

Get upload session with files sorted by **uploadedDateTime**:

```http
GET /identityGovernance/entitlementManagement/catalogs/{catalogId}/accessPackageResources/{resourceId}/uploadSessions/{sessionId}?$expand=files($orderby=uploadedDateTime desc)
```

Get upload session with files filtered by **size** (larger than 1MB)@

```http
GET /identityGovernance/entitlementManagement/catalogs/{catalogId}/accessPackageResources/{resourceId}/uploadSessions/{sessionId}?$expand=files($filter=size gt 1000000)
```

Get upload session with files sorted by **name**:

```http
GET /identityGovernance/entitlementManagement/catalogs/{catalogId}/accessPackageResources/{resourceId}/uploadSessions/{sessionId}?$expand=files($orderby=name asc)
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [customDataProvidedResourceUploadSession](resources/customdataprovidedresourceuploadsession) objects in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/identityGovernance/catalogs/{catalogId}/accessPackageResources/{accessPackageResourceId}/uploadSessions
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
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#identityGovernance/catalogs('3c9f2b1e-8a4d-4e7f-9d2a-6b3e1c7f5a9d')/accessPackageResources('15eeb4df-bd15-4d8b-9679-e75791dbc1d9')/uploadSessions",
  "value": [
    {
      "id": "2fa3bc17-de50-4f48-91f0-dd4aede5c424",
      "referenceId": "6ddffb12-922b-4825-93c3-9457dc2c1f81",
      "status": "complete",
      "isUploadDone": true,
      "createdDateTime": "2026-03-24T21:34:56.220345Z",
      "source": "BuildingAccessData",
      "type": "#microsoft.graph.accessReviewDataUploadTriggerCallbackData",
      "stats": {
        "filesUploaded": 1,
        "totalBytesUploaded": 10331
      },
      "data": {
        "@odata.type": "#microsoft.graph.accessReviewResourceDataUploadSessionContextData",
        "accessReviewId": "a89003b1-d457-4b8a-b060-42a3b6ad6c44",
        "accessReviewInstanceId": "6ddffb12-922b-4825-93c3-9457dc2c1f81"
      },
      "files": [
        {
          "id": "330667fd-c977-4367-99ea-2eb12c42c573",
          "name": "test-data.csv",
          "size": 10331,
          "uploadedDateTime": "2026-03-24T21:34:57.1713709Z"
        }
      ]
    },
    {
      "id": "3717bbf7-6d72-4a6d-b83e-11e6038de8a1",
      "referenceId": "ec98588d-6de1-4f47-8a6b-0ad1b6192b6f",
      "status": "complete",
      "isUploadDone": true,
      "createdDateTime": "2026-03-27T21:02:25.0632085Z",
      "source": "CustomAccessData",
      "type": "#microsoft.graph.accessReviewDataUploadTriggerCallbackData",
      "stats": {
        "filesUploaded": 1,
        "totalBytesUploaded": 2415
      },
      "data": {
        "@odata.type": "#microsoft.graph.accessReviewResourceDataUploadSessionContextData",
        "accessReviewId": "170dc1f2-0622-4380-b44b-ee8bc58b975d",
        "accessReviewInstanceId": "ec98588d-6de1-4f47-8a6b-0ad1b6192b6f"
      },
      "files": [
        {
          "id": "2d66944b-6fa8-4604-a60e-d03ec4962d00",
          "name": "generated_test_data_20.csv",
          "size": 2415,
          "uploadedDateTime": "2026-03-27T21:02:58.9849683Z"
        }
      ]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/accesspackageresource-list-uploadsessions?view=graph-rest-1.0&accept=text/markdown)
