---
ms.date: 2026-09-07T00:00:00.0000000Z
updated_at: 2026-12-03T00:49:00.0000000Z
git_commit_id: 81b79579bd87e71ba1d8916f9f5d0550af5c7400
---

# List userProfileSnapshots - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List all [snapshots](resources/cloudpcuserprofilesnapshot) for a [cloudPCUserSettingsPersistenceDetail](resources/cloudpcusersettingspersistencedetail) resource through the **userProfileSnapshots** navigation property.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | CloudPC.Read.All | CloudPC.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | CloudPC.Read.All | CloudPC.ReadWrite.All |

## HTTP request

```http
GET /deviceManagement/virtualEndpoint/provisioningPolicies/{cloudPcProvisioningPolicy-id}/assignments/{cloudPcProvisioningPolicyAssignment-id}/userSettingsPersistenceDetail/userProfileSnapshots
```

## Optional query parameters

This method supports the `$select`, `$filter` (`eq` on **snapshotType**), and `$top` OData query parameters. For example, use `$filter=snapshotType eq 'manual'` to retrieve manual snapshots. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [cloudPcUserProfileSnapshot](resources/cloudpcuserprofilesnapshot) objects in the response body.

## Examples

### Request

The following example shows a request.

```http
GET https://graph.microsoft.com/beta/deviceManagement/virtualEndpoint/provisioningPolicies/b0c2d35f-3385-46c8-a6f5-6c3dfad7708b/assignments/64ff06de-9c00-4a5a-98b5-7f5abe26bfd9/userSettingsPersistenceDetail/userProfileSnapshots
```

### Response

The following example shows the response.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#Collection(microsoft.graph.cloudPcUserProfileSnapshot)",
  "value": [
    {
      "@odata.type": "#microsoft.graph.cloudPcUserProfileSnapshot",
      "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "cloudProfileId": "8fd04a0b-ed49-46c0-a62d-e7980d829058",
      "userPrincipalName": "connie@contoso.com",
      "snapshotType": "automatic",
      "snapshotSizeInGB": 4,
      "createdDateTime": "2026-03-29T08:00:00Z",
      "expirationDateTime": "2026-04-28T08:00:00Z",
      "lastRestoredDateTime": null
    },
    {
      "@odata.type": "#microsoft.graph.cloudPcUserProfileSnapshot",
      "id": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
      "cloudProfileId": "8fd04a0b-ed49-46c0-a62d-e7980d829058",
      "userPrincipalName": "connie@contoso.com",
      "snapshotType": "manual",
      "snapshotSizeInGB": 16,
      "createdDateTime": "2026-03-30T14:30:00Z",
      "expirationDateTime": "2026-04-29T14:30:00Z",
      "lastRestoredDateTime": null
    }
  ]
}
```