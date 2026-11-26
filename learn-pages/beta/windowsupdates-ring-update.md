---
ms.date: 2026-02-05T00:00:00.0000000Z
updated_at: 2026-10-23T00:41:00.0000000Z
git_commit_id: ac55420c62dedb229f52ac963c7fbc629c4adcb3
---

# Update ring - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.windowsUpdates

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [ring](resources/windowsupdates-ring) object.

You can use this method with the following child object types: [driverUpdateRing](resources/windowsupdates-driverupdatering), [featureUpdateRing](resources/windowsupdates-featureupdatering), and [qualityUpdateRing](resources/windowsupdates-qualityupdatering).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | WindowsUpdates.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | WindowsUpdates.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be an owner or member of the group or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Intune Administrator*, or *Windows Update Deployment Administrator* are the least privileged roles supported for this operation.

## HTTP request

```http
PATCH /admin/windows/updates/policies/{policyId}/rings/{ringId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

Specify the concrete type in the `@odata.type` property. Supported values include `#microsoft.graph.windowsUpdates.driverUpdateRing`, `#microsoft.graph.windowsUpdates.featureUpdateRing`, and `#microsoft.graph.windowsUpdates.qualityUpdateRing`.

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| deferralInDays | Int32 | The update deferral period in days. The value must be between `0` and `30`. Optional. |
| description | String | The ring description. The maximum length is 1,500 characters. Optional. |
| displayName | String | The ring display name.The maximum length is 200 characters. Optional. |
| excludedGroupAssignment | [microsoft.graph.windowsUpdates.excludedGroupAssignment](resources/windowsupdates-excludedgroupassignment) | Governs the update deployment audience with excluded groups. Groups are logical containers of devices represented by Microsoft Entra groups. Optional. |
| includedGroupAssignment | [microsoft.graph.windowsUpdates.includedGroupAssignment](resources/windowsupdates-includedgroupassignment) | Governs the update deployment audience with included groups. Groups are logical containers of devices represented by Microsoft Entra groups. Optional. |
| isHotpatchEnabled | Boolean | Indicates whether hotpatch updates are enabled. Applies only to **qualityUpdateRing**. Optional. |
| isOfferOptional | Boolean | Indicates whether the feature update is offered to end users as optional. Applies only to **featureUpdateRing**. Optional. |
| isPaused | Boolean | Indicates whether update offers for the ring are paused. Optional. |
| offerDurationInDays | Int32 | The total length of the gradual rollout window, in days. Applies only to **featureUpdateRing**. Optional. |
| offerIntervalInDays | Int32 | How often, in days, a new subset of devices is offered the update. Applies only to **featureUpdateRing**. Optional. |

## Response

If successful, this method returns a `200 OK` response code and an updated [microsoft.graph.windowsUpdates.ring](resources/windowsupdates-ring) object in the response body.

## Examples

### Request

The following example shows how to update a quality update ring.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/admin/windows/updates/policies/33333333-3333-4333-8333-333333333333/rings/66666666-6666-4666-8666-666666666666
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.windowsUpdates.qualityUpdateRing",
  "displayName": "Test Policy 123",
  "description": "Pre-production test policy",
  "deferralInDays": 5,
  "isPaused": true,
  "isHotpatchEnabled": true
}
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
  "@odata.type": "#microsoft.graph.windowsUpdates.qualityUpdateRing",
  "displayName": "Ring0 - IT devices",
  "description": "First deployment ring to test updates before going to prod.",
  "includedGroupAssignment": {
    "@odata.type": "#microsoft.graph.windowsUpdates.includedGroupAssignment"
  },
  "excludedGroupAssignment": {
    "@odata.type": "#microsoft.graph.windowsUpdates.excludedGroupAssignment"
  },
  "deferralInDays": 5,
  "isPaused": false,
  "id": "a2c7637a-cda5-e59e-2385-972c4ee528d2",
  "createdDateTime": "2020-06-09T10:00:00Z",
  "lastModifiedDateTime": "2020-06-09T10:00:00Z",
  "isHotpatchEnabled": true
}
```