---
layout: Conceptual
title: Delete group - Microsoft Graph v1.0
canonicalUrl: https://learn.microsoft.com/en-us/graph/api/group-delete?view=graph-rest-1.0
breadcrumb_path: /graph/ref-toc/breadcrumb/toc.json
uhfHeaderId: MSDocsHeader-MSGraph
ms.subservice: entra-groups
author: yuhko-msft
ms.localizationpriority: medium
doc_type: apiPageType
description: Delete group.
ms.date: 2024-04-04T00:00:00.0000000Z
ms.topic: reference
locale: en-us
document_id: 3e8b1e0f-6d5c-1d49-0b1a-1e4fd7a0b2c1
document_version_independent_id: 9a4c2f60-2b1f-6d7e-43f5-3f2c1f0e9b77
updated_at: 2025-11-12T10:44:00.0000000Z
original_content_git_url: https://github.com/microsoftgraph/microsoft-graph-docs/blob/live/api-reference/v1.0/api/group-delete.md
gitcommit: https://github.com/microsoftgraph/microsoft-graph-docs/blob/370a726ead116c29c4d3e0e0bd484fd260d28bed/api-reference/v1.0/api/group-delete.md
git_commit_id: 370a726ead116c29c4d3e0e0bd484fd260d28bed
site_name: Docs
depot_name: MSDN.microsoft-graph-ref
page_type: conceptual
toc_rel: ../toc.json
feedback_system: OpenSource
feedback_product_url: https://developer.microsoft.com/graph/support
word_count: 812
asset_id: api/group-delete
moniker_range_name: 6ed7ad8f4d0c3df0a77a69b4c7e8b4f1
monikers:
- graph-rest-1.0
item_type: Content
source_path: api-reference/v1.0/api/group-delete.md
cmProducts:
- https://authoring-docs-microsoft.poolparty.biz/devrel/3a2a0e0c-1f8d-4c10-90a6-5d3b4c8b0f1c
platformId: 0a2f4b3c-7e3b-6d7a-55c1-9c2b8f4e1a00
---

# Delete group - Microsoft Graph API - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Delete a [group](resources/group).

When deleted, both Microsoft 365 and security groups are moved to a temporary container and can be restored within 30 days. After that time, they're permanently deleted. This doesn't apply to Distribution groups which are permanently deleted immediately. To learn more, see [deletedItems](resources/directory).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Group.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Group.ReadWrite.All | Not available. |

The following conditions apply for apps to delete role-assignable groups:

- For delegated scenarios, the app must be assigned the *RoleManagement.ReadWrite.Directory* delegated permission, and the calling user must be the creator of the group or be assigned at least the Privileged Role Administrator Microsoft Entra role.
- For app-only scenarios, the calling app must be the owner of the group or be assigned the *RoleManagement.ReadWrite.Directory* application permission or be assigned at least the Privileged Role Administrator Microsoft Entra role.

## HTTP request

```http
DELETE /groups/{id}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns `204 No Content` response code. It doesn't return anything in the response body.

## Example

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
DELETE https://graph.microsoft.com/v1.0/groups/{id}
```

# [C#](#tab/csharp)
```csharp

// Code snippets are only available for the latest version. Current version is 5.x

// To initialize your graphClient, see https://learn.microsoft.com/en-us/graph/sdks/create-client?from=snippets&tabs=csharp
await graphClient.Groups["{group-id}"].DeleteAsync();
```

For details about how to [add the SDK](/en-us/graph/sdks/sdk-installation) to your project and [create an authProvider](/en-us/graph/sdks/choose-authentication-providers) instance, see the [SDK documentation](/en-us/graph/sdks/sdks-overview).

# [JavaScript](#tab/javascript)
```javascript
const options = {
	authProvider,
};

const client = Client.init(options);

await client.api('/groups/{id}')
	.delete();
```

For details about how to [add the SDK](/en-us/graph/sdks/sdk-installation) to your project and [create an authProvider](/en-us/graph/sdks/choose-authentication-providers) instance, see the [SDK documentation](/en-us/graph/sdks/sdks-overview).

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/group-delete?view=graph-rest-beta&accept=text/markdown)
