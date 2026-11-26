---
ms.date: 2025-06-30T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# Update userProvisioningFlow - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.industryData

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [userProvisioningFlow](resources/industrydata-userprovisioningflow) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IndustryData-OutboundFlow.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IndustryData-OutboundFlow.ReadWrite.All | Not available. |

## HTTP request

```http
PATCH /external/industryData/OutboundProvisioningFlowSets/{id}/provisioningFlows/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| createUnmatchedUsers | Boolean | A Boolean choice indicating whether unmatched users should be created or ignored. Optional. |
| creationOptions | [microsoft.graph.industryData.userCreationOptions](resources/industrydata-usercreationoptions) | The different management choices for the new users to be provisioned. Optional. |
| managementOptions | [microsoft.graph.industryData.userManagementOptions](resources/industrydata-usermanagementoptions) | The different attribute choices for all the users to be considered. Required |

Caution

The **markAllStudentsAsMinors** property of **additionalOptions** under **managementOptions** is deprecated and will stop returning data on October 15, 2025. Going forward, use the **studentAgeGroup** property.

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/external/industryData/OutboundProvisioningFlowSets/9ab41255-5364-4c53-e15c-08dc4ab6ee03/provisioningFlows/dbd36d16-c574-4ed8-3ac7-08dc4ac6fb7f
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.industryData.userProvisioningFlow",
  "createUnmatchedUsers": true,
  "managementOptions": {
    "additionalAttributes": [
      "userGradeLevel"
    ],
    "additionalOptions": {
      "studentAgeGroup": "minor",
      "allowStudentContactAssociation": true
    }
  },
  "creationOptions": {
    "configurations": [
      {
        "roleGroup@odata.bind": "https://graph.microsoft.com/beta/external/industryData/roleGroups/staff",
        "defaultPasswordSettings": {
          "@odata.type": "#microsoft.graph.industryData.simplePasswordSettings",
          "password": "********"
        },
        "licenseSkus": [
          "SkuUpdated"
        ]
      },
      {
        "roleGroup@odata.bind": "https://graph.microsoft.com/beta/external/industryData/roleGroups/students",
        "defaultPasswordSettings": {
          "@odata.type": "#microsoft.graph.industryData.simplePasswordSettings",
          "password": "********"
        },
        "licenseSkus": [
          "SkuUpdated2"
        ]
      }
    ]
  }
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```