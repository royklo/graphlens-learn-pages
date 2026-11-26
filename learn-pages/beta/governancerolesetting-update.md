---
ms.date: 2024-03-08T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# Update governanceRoleSetting (deprecated) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Caution

This version of the Privileged Identity Management (PIM) API for Azure resources is deprecated and will stop returning data on October 28, 2026. Use the new [Azure REST PIM API for Azure resource roles](/en-us/graph/api/resources/privilegedidentitymanagement-root#migrate-from-pim-v2-to-pim-v3-apis).

Update the properties of [governanceRoleSetting](resources/governancerolesetting).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

The following table shows the least privileged permission or permissions required to call this API on each supported resource type. Follow [best practices](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions) to request least privileged permissions. For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| Microsoft Entra ID | PrivilegedAccess.ReadWrite.AzureAD | Not supported. | Not supported. |
| Azure resources | PrivilegedAccess.ReadWrite.AzureResources | Not supported. | Not supported. |
| [group](resources/group) | PrivilegedAccess.ReadWrite.AzureADGroup | Not supported. | Not supported. |

The requester must also have at least one active administrator role assignment (`owner` or `user access administrator`) on the resource.

## HTTP request

```http
PATCH /privilegedAccess/azureResources/roleSettings/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-type | application/json |

## Request body

In the request body, supply the values for [governanceRuleSettings](resources/governancerulesetting) that need to be updated.

| Property | Type | Description |
| --- | --- | --- |
| adminEligibleSettings | [governanceRuleSetting](resources/governancerulesetting) collection | The rule settings that are evaluated when an administrator tries to add an eligible role assignment. |
| adminMemberSettings | [governanceRuleSetting](resources/governancerulesetting) collection | The rule settings that are evaluated when an administrator tries to add a direct member role assignment. |
| userEligibleSettings | [governanceRuleSetting](resources/governancerulesetting) collection | The rule settings that are evaluated when a user tries to add an eligible role assignment. |
| userMemberSettings | [governanceRuleSetting](resources/governancerulesetting) collection | The rule settings that are evaluated when a user tries to activate his role assignment. |

## Response

If successful, this method returns a `204 NoContent` response code. It doesn't return anything in the response body.

### Error codes

This API returns the standard HTTP error codes. In addition, it returns the following custom error codes.

| Error code | Error message | Details |
| --- | --- | --- |
| 400 BadRequest | RoleSettingNotFound | The [governanceRoleSetting](resources/governancerolesetting) doesn't exist in system. |
| 400 BadRequest | InvalidRoleSetting | The [governanceRuleSettings](resources/governancerulesetting) values provided in the request body are not valid. |

## Example

This example updates the role setting for Custom Role 3 in the subscription Wingtip Toys - Prod.

### Request

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/privilegedAccess/azureResources/roleSettings/5fb5aef8-1081-4b8e-bb16-9d5d0385bab5
Content-type: application/json

{
   "adminEligibleSettings":[
      {
         "ruleIdentifier":"ExpirationRule",
         "setting":"{\"permanentAssignment\":false,\"maximumGrantPeriodInMinutes\":129600}"
      }
   ]
}
```

---

### Response

```http
HTTP/1.1 204 No Content
```