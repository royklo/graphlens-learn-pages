---
ms.date: 2026-09-07T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# cloudPCUserSettingsPersistenceDetail: bulkExportUserProfileSnapshot - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Export selected snapshots to a customer-managed Azure storage account as a long-running operation. This action is bound to the [cloudPCUserSettingsPersistenceDetail](resources/cloudpcusersettingspersistencedetail) entity. Use [Get subscriptions](cloudpcsnapshot-getsubscriptions) and [Get storage accounts](cloudpcsnapshot-getstorageaccounts) to discover available storage accounts before you export the snapshots.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.ReadWrite.All | Not available. |

## HTTP request

```http
POST /deviceManagement/virtualEndpoint/provisioningPolicies/{cloudPcProvisioningPolicy-id}/assignments/{cloudPcProvisioningPolicyAssignment-id}/userSettingsPersistenceDetail/bulkExportUserProfileSnapshot
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

| Parameter | Type | Description |
| --- | --- | --- |
| snapshotIds | String collection | Required. Indicates the list of unique identifiers for the snapshots to export. The collection must contain at least one and at most 50 items. Not nullable. |
| storageDetail | [cloudPcUserProfileSnapshotStorageDetail](resources/cloudpcuserprofilesnapshotstoragedetail) | Indicates the target storage details for the snapshot export, including the storage account ID, container name, and access tier. Not nullable. |

## Response

If successful, this action returns a `202 Accepted` response code and a [cloudPcUserProfileSnapshotExportBulkActionResult](resources/cloudpcuserprofilesnapshotexportbulkactionresult) object in the response body, derived from [cloudPcUserProfileBulkActionResult](resources/cloudpcuserprofilebulkactionresult).

Failed items are snapshot IDs from the **snapshotIds** request parameter. The inherited **totalCount** and **failedCount** properties count snapshot IDs.

## Examples

### Request

The following example exports a snapshot to a blob container in the selected storage account.

```http
POST https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/provisioningPolicies/b0c2d35f-3385-46c8-a6f5-6c3dfad7708b/assignments/64ff06de-9c00-4a5a-98b5-7f5abe26bfd9/userSettingsPersistenceDetail/bulkExportUserProfileSnapshot
Content-Type: application/json

{
  "snapshotIds": ["a1b2c3d4-e5f6-7890-abcd-ef1234567890"],
  "storageDetail": {
    "storageAccountId": "/subscriptions/cb6ad4c4-8a17-4245-a644-e4436b1ee204/resourceGroups/profile-recovery/providers/Microsoft.Storage/storageAccounts/contosoprofiles",
    "containerName": "profile-snapshots",
    "accessTier": "cool"
  }
}
```

### Response

The following response indicates that no snapshot IDs were rejected during validation. It doesn't indicate that export has completed.

```http
HTTP/1.1 202 Accepted
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.cloudPcUserProfileSnapshotExportBulkActionResult",
  "totalCount": 1,
  "failedCount": 0,
  "failedSnapshotIds": []
}
```