---
updated_at: 2026-12-09T00:35:00.0000000Z
---

# Create accessPackageResourceRoleScope - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [accessPackageResourceRoleScope](resources/accesspackageresourcerolescope) for adding a resource role to an access package. The access package resource, for a group, an app, or a SharePoint Online site, must already exist in the access package catalog, and the **originId** for the resource role retrieved from the [list of the resource roles](accesspackagecatalog-list-accesspackageresourceroles). Once you add the resource role scope to the access package, the user will receive this resource role through any current and future access package assignments.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementManagement.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EntitlementManagement.ReadWrite.All | Not available. |

Tip

For delegated access using work or school accounts, the signed-in user must be assigned an administrator role with supported role permissions through one of the following options:

- A [role in the Entitlement Management system](/en-us/entra/id-governance/entitlement-management-delegate)where the least privileged roles are:
    - *Access package manager*. **This is the least privileged option**
    - Catalog owner
- More privileged [Microsoft Entra roles](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json)supported for this operation:
    - Identity Governance Administrator

In app-only scenarios, the calling app can be assigned one of the preceding supported roles instead of the `EntitlementManagement.ReadWrite.All` application permission. The *Access package manager* role is less privileged than the `EntitlementManagement.ReadWrite.All` application permission.

For more information, see [Delegation and roles in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate) and [how to delegate access governance to access package managers in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate-managers).

## HTTP request

```http
POST /identityGovernance/entitlementManagement/accessPackages/{id}/accessPackageResourceRoleScopes
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of an [accessPackageResourceRoleScope](resources/accesspackageresourcerolescope) object. Include in the object the relationships to an [accessPackageResourceRole](resources/accesspackageresourcerole) object, which can be obtained from a request to [list access package resource roles of a resource in a catalog](accesspackagecatalog-list-accesspackageresourceroles), and an [accessPackageResourceScope](resources/accesspackageresourcescope) object, which can be obtained from a request to [list access package resources](accesspackagecatalog-list-accesspackageresources) with `$expand=accessPackageResourceScopes`.

## Response

If successful, this method returns a 200-series response code and a new [accessPackageResourceRoleScope](resources/accesspackageresourcerolescope) object in the response body.

## Examples

### Example 1: Add group membership as a resource role to an access package

#### Request

The following example shows a request. Previous to this request, the access package resource `1d08498d-72a1-403f-8511-6b1f875746a0` for the group `b31fe1f1-3651-488f-bd9a-1711887fd4ca` must already have been added to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](entitlementmanagement-post-accesspackageresourcerequests).

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/{id}/accessPackageResourceRoleScopes
Content-type: application/json

{
  "accessPackageResourceRole":{
    "originId":"Member_b31fe1f1-3651-488f-bd9a-1711887fd4ca",
    "displayName":"Member",
    "originSystem":"AadGroup",
    "accessPackageResource":{"id":"1d08498d-72a1-403f-8511-6b1f875746a0","resourceType":"O365 Group","originId":"b31fe1f1-3651-488f-bd9a-1711887fd4ca","originSystem":"AadGroup"}
  },
 "accessPackageResourceScope":{
   "originId":"b31fe1f1-3651-488f-bd9a-1711887fd4ca","originSystem":"AadGroup"
 }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#accessPackageResourceRoleScopes/$entity",
    "id": "ad5c7636-e481-4528-991f-198e3b38dd56_ffd4004a-f4a9-4b22-b027-759e55c0d1db",
    "createdBy": "admin@example.com",
    "createdDateTime": "2019-12-11T01:35:26.4754081Z",
    "modifiedBy": "admin@example.com",
    "modifiedDateTime": "2019-12-11T01:35:26.4754081Z"
}
```

### Example 2: Add a SharePoint Online site role to an access package

#### Request

The following example shows a request for a non-root scope resource. The access package resource for the site must already have been added to the access package catalog containing this access package.

The request contains an [accessPackageResourceRole](resources/accesspackageresourcerole) object, which can be obtained from an earlier request to [list access package resource roles of a resource in a catalog](accesspackagecatalog-list-accesspackageresourceroles). Each type of resource defines the format of the originId field in a resource role. For a SharePoint Online site, the originId is the sequence number of the role in the site.

If the [accessPackageResourceScope](resources/accesspackageresourcescope) object obtained from an earlier request to [list access package resources](accesspackagecatalog-list-accesspackageresources) has the resource as a root scope (**isRootScope** set to `true`), include the **isRootScope** property in the **accessPackageResourceScope** object of the request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/{id}/accessPackageResourceRoleScopes
Content-type: application/json

{
    "accessPackageResourceRole": {
        "originId": "4",
        "originSystem": "SharePointOnline",
        "accessPackageResource": {
            "id": "53c71803-a0a8-4777-aecc-075de8ee3991"
        }
    },
    "accessPackageResourceScope": {
        "id": "5ae0ae7c-d0a5-42aa-ab37-1f15e9a61d33",
        "originId": "https://microsoft.sharepoint.com/portals/Community",
        "originSystem": "SharePointOnline"
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
   "id": "6646a29e-da03-49f6-bcd9-dec124492de3_5ae0ae7c-d0a5-42aa-ab37-1f15e9a61d33"
}
```

### Example 3: Add a Microsoft Entra role as a resource in an access package

#### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/{id}/accessPackageResourceRoleScopes
Content-type: application/json

{
    "role": {
        "originId": "Eligible",
        "displayName": "Eligible Member",
        "originSystem": "DirectoryRole",
        "resource": {
            "id": "ea036095-57a6-4c90-a640-013edf151eb1"
        }
    },
    "scope": {
        "description": "Root Scope",
        "displayName": "Root",
        "isRootScope": true,
        "originSystem": "DirectoryRole",
        "originId": "c4e39bd9-1100-46d3-8c65-fb160da0071f"
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
   "id": "ea036095-57a6-4c90-a640-013edf151eb1_c4e39bd9-1100-46d3-8c65-fb160da0071f",
   "createdDateTime": "2023-06-28T01:19:48.4216782Z"
}
```

### Example 4: Add a PIM-managed group as a resource role to an access package

#### Request

The following example shows a request to add a PIM-managed group as a resource role to an access package. The group's members are eligible to the group.

Before this request, you must have already added the access package resource `b86a1828-3171-409e-8343-32a224f324a0` for the PIM-managed group `bcfae74a-91a6-46e9-99bf-89d6487cc3f3` to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](entitlementmanagement-post-accesspackageresourcerequests).

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/b86a1828-3171-409e-8343-32a224f324a0/accessPackageResourceRoleScopes
Content-type: application/json

{
  "accessPackageResourceRole":{
    "originId":"EligibleMember_89590e41-f49d-4792-b531-6ed6fe6cfe18",
    "displayName":"Eligible Member",
    "originSystem":"AadGroup",
    "accessPackageResource":{"id":"b86a1828-3171-409e-8343-32a224f324a0","resourceType":"O365 Group","originId":"bcfae74a-91a6-46e9-99bf-89d6487cc3f3","originSystem":"AadGroup"}
  },
 "accessPackageResourceScope":{
   "originId":"bcfae74a-91a6-46e9-99bf-89d6487cc3f3","originSystem":"AadGroup"
 }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#accessPackageResourceRoleScopes/$entity",
    "id": "ad5c7636-e481-4528-991f-198e3b38dd56_ffd4004a-f4a9-4b22-b027-759e55c0d1db",
    "createdBy": "admin@example.com",
    "createdDateTime": "2019-12-11T01:35:26.4754081Z",
    "modifiedBy": "admin@example.com",
    "modifiedDateTime": "2019-12-11T01:35:26.4754081Z"
}
```

### Example 5: Add an Active Subscription scoped to a Resource Group Resource Role to an access package

#### Request

The following example shows a request to add an active Subscription scoped to a Resource Group Resource Role to an access package.

Before this request, you must have already added the access package resource `b09a0288-a83e-4ae6-8a53-bc09aeb966ea` for the Subscription `828b526f-c769-4b19-9797-734b4843b978` to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](/en-us/graph/api/entitlementmanagement-post-accesspackageresourcerequests?view=graph-rest-beta).

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/5f7f4c7d-b3f5-4988-a17b-3f09b6f5a9ee/accessPackageResourceRoleScopes
Content-type: application/json

{
    "accessPackageResourceRole": {
        "originId": "/subscriptions/828b526f-c769-4b19-9797-734b4843b978/providers/Microsoft.Authorization/roleDefinitions/76cc9ee4-d5d3-4a45-a930-26add3d73475",
        "displayName": "Access Review Operator Service Role",
        "description": "Lets you grant Access Review System app permissions to discover and revoke access as needed by the access review process.",
        "accessPackageResource": {
            "id": "b09a0288-a83e-4ae6-8a53-bc09aeb966ea",
            "description": "Dev",
            "displayName": "Dev",
            "resourceType": "Subscription",
            "originId": "/subscriptions/828b526f-c769-4b19-9797-734b4843b978",
            "originSystem": "AzureResources"
        },
        "originSystem": "AzureResources",
        "type": "active"
    },
    "accessPackageResourceScope": {
        "id": "e1e0ec8c-472d-4ec5-a8f9-29e0bc275640",
        "description": "/resourceGroups/rg",
        "displayName": "/resourceGroups/rg",
        "isRootScope": false,
        "originSystem": "AzureResources",
        "originId": "/subscriptions/828b526f-c769-4b19-9797-734b4843b978/resourceGroups/rg"
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "id": "34b2d7de-e8d6-4ba8-843e-a03546feac63_e1e0ec8c-472d-4ec5-a8f9-29e0bc275640",
  "createdBy": "admin@example.com",
  "createdDateTime": "2026-02-09T22:31:55.3690356Z",
  "modifiedBy": "admin@example.com",
  "modifiedDateTime": "2026-02-09T22:31:55.3690356Z"
}
```

### Example 6: Add Eligible Management Group Resource Role to an access package

#### Request

The following example shows a request to add an eligible Management Group scoped to a Resource Role to an access package.

Before this request, you must have already added the access package resource `c347ca9b-a9cc-4df9-bc3c-00c8e0297692` for the Management Group `test-mgmtgroup` to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](/en-us/graph/api/entitlementmanagement-post-accesspackageresourcerequests?view=graph-rest-beta).

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/5f7f4c7d-b3f5-4988-a17b-3f09b6f5a9ee/accessPackageResourceRoleScopes
Content-type: application/json

{
    "accessPackageResourceRole": {
        "id": "055c76c1-a466-4f1a-9279-4a2ccaa7ac3e",
        "originId": "/providers/Microsoft.Authorization/roleDefinitions/76cc9ee4-d5d3-4a45-a930-26add3d73475",
        "displayName": "Access Review Operator Service Role",
        "description": "Lets you grant Access Review System app permissions to discover and revoke access as needed by the access review process.",
        "accessPackageResource": {
            "id": "c347ca9b-a9cc-4df9-bc3c-00c8e0297692",
            "description": "test-mgmtgroup",
            "displayName": "test-mgmtgroup",
            "resourceType": "ManagementGroup",
            "originId": "/providers/Microsoft.Management/managementGroups/test-mgmtgroup",
            "originSystem": "AzureResources"
        },
        "originSystem": "AzureResources",
        "type": "eligible"
    },
    "accessPackageResourceScope": {
        "id": "338613b3-b410-4c6d-b5e9-45590bc8a357",
        "displayName": "Root",
        "description": "Root Scope",
        "originId": "/providers/Microsoft.Management/managementGroups/test-mgmtgroup",
        "originSystem": "AzureResources",
        "isRootScope": true
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "id": "055c76c1-a466-4f1a-9279-4a2ccaa7ac3e_338613b3-b410-4c6d-b5e9-45590bc8a357",
  "createdBy": "admin@example.com",
  "createdDateTime": "2026-02-09T22:23:14.8561335Z",
  "modifiedBy": "admin@example.com",
  "modifiedDateTime": "2026-02-09T22:23:14.8561335Z"
}
```

### Example 7: Add Active Subscription Resource Role to access package

#### Request

The following example shows a request to Add Active Subscription Resource Role to an access package scoped to a Resource Role to an access package.

Before this request, you must have already added the access package resource `b09a0288-a83e-4ae6-8a53-bc09aeb966ea` for the Subscription `828b526f-c769-4b19-9797-734b4843b978` to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](/en-us/graph/api/entitlementmanagement-post-accesspackageresourcerequests?view=graph-rest-beta).

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/5f7f4c7d-b3f5-4988-a17b-3f09b6f5a9ee/accessPackageResourceRoleScopes
Content-type: application/json

{
    "accessPackageResourceRole": {
        "originId": "/subscriptions/828b526f-c769-4b19-9797-734b4843b978/providers/Microsoft.Authorization/roleDefinitions/76cc9ee4-d5d3-4a45-a930-26add3d73475",
        "displayName": "Access Review Operator Service Role",
        "description": "Lets you grant Access Review System app permissions to discover and revoke access as needed by the access review process.",
        "accessPackageResource": {
            "id": "b09a0288-a83e-4ae6-8a53-bc09aeb966ea",
            "description": "Dev",
            "displayName": "Dev",
            "resourceType": "Subscription",
            "originId": "/subscriptions/828b526f-c769-4b19-9797-734b4843b978",
            "originSystem": "AzureResources"
        },
        "originSystem": "AzureResources",
        "type": "active"
    },
    "accessPackageResourceScope": {
        "id": "c66c1e22-1093-46fb-a8a8-c0e334113ca4",
        "description": "Root",
        "displayName": "Root",
        "isRootScope": true,
        "originSystem": "AzureResources",
        "originId": "/subscriptions/828b526f-c769-4b19-9797-734b4843b978"
    }
}
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "id": "34b2d7de-e8d6-4ba8-843e-a03546feac63_c66c1e22-1093-46fb-a8a8-c0e334113ca4",
  "createdBy": "admin@example.com",
  "createdDateTime": "2026-02-09T22:29:40.3420825Z",
  "modifiedBy": "admin@example.com",
  "modifiedDateTime": "2026-02-09T22:29:40.3420825Z"
}
```

### Example 8: Add a Snowflake account role to an access package

#### Request

The following example shows a request to add a Snowflake account role to an access package.

Before this request, you must have already added the access package resource `8b414a0e-f755-4f27-871f-bc54ef7ddab0` for the Snowflake application `Snowflake for Microsoft Entra ID - Demo` to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](entitlementmanagement-post-accesspackageresourcerequests).

```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/{id}/accessPackageResourceRoleScopes
Content-type: application/json

{
    "accessPackageResourceRole": {
        "originId": "TargetSystemApplication_AAD_PROVISIONER",
        "displayName": "AAD_PROVISIONER",
        "description": null,
        "accessPackageResource": {
            "id": "8b414a0e-f755-4f27-871f-bc54ef7ddab0",
            "description": "AppId: c1a53d37-db8c-4e6b-812b-f03e10d5c1c9",
            "displayName": "Snowflake for Microsoft Entra ID - Demo",
            "resourceType": "Application",
            "originId": "cd685bb7-5d41-4a95-ac5e-f925b625ea25",
            "originSystem": "AadApplication"
        },
        "originSystem": "AadApplication"
    },
    "accessPackageResourceScope": {
        "id": "47e7f110-8239-41fb-bebd-ce8933de27b0",
        "displayName": "Root",
        "description": "Root Scope",
        "originId": "cd685bb7-5d41-4a95-ac5e-f925b625ea25",
        "originSystem": "AadApplication",
        "roleOriginId": null,
        "isRootScope": true
    }
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
    "id": "901453a7-8e52-42c9-ac90-14dae1624c5d_47e7f110-8239-41fb-bebd-ce8933de27b0",
    "createdBy": "admin@example.com",
    "createdDateTime": "2026-02-09T22:29:40.3420825Z",
    "modifiedBy": "admin@example.com",
    "modifiedDateTime": "2026-02-09T22:29:40.3420825Z"
}
```

### Example 9: Add a Snowflake database role to an access package

#### Request

The following example shows a request to add a Snowflake database role to an access package.

Before this request, you must have already added the access package resource `7c8fda0c-1ee6-4637-80fa-8cec13df5cc1` for the Snowflake database `IGA_CONNECTOR_OBJECT_TEST` to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](entitlementmanagement-post-accesspackageresourcerequests).

```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/{id}/accessPackageResourceRoleScopes
Content-type: application/json

{
    "accessPackageResourceRole": {
        "originId": "TargetSystemApplication_IGA_CONNECTOR_OBJECT_TEST_READER",
        "displayName": "IGA_CONNECTOR_OBJECT_TEST_READER",
        "description": null,
        "accessPackageResource": {
            "id": "7c8fda0c-1ee6-4637-80fa-8cec13df5cc1",
            "description": null,
            "displayName": "IGA_CONNECTOR_OBJECT_TEST",
            "resourceType": "TargetSystemApplication_database",
            "originId": "cd685bb7-5d41-4a95-ac5e-f925b625ea25_IGA_CONNECTOR_OBJECT_TEST",
            "originSystem": "AadApplication"
        },
        "originSystem": "AadApplication"
    },
    "accessPackageResourceScope": {
        "id": "467ef853-a96a-4fda-bef3-ed7edcabc541",
        "displayName": "Root",
        "description": "Root Scope",
        "originId": "cd685bb7-5d41-4a95-ac5e-f925b625ea25_IGA_CONNECTOR_OBJECT_TEST",
        "originSystem": "AadApplication",
        "roleOriginId": null,
        "isRootScope": true
    }
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
    "id": "061963b1-896a-4be8-88ea-901ac893f5d7_467ef853-a96a-4fda-bef3-ed7edcabc541",
    "createdBy": "admin@example.com",
    "createdDateTime": "2026-02-09T22:29:40.3420825Z",
    "modifiedBy": "admin@example.com",
    "modifiedDateTime": "2026-02-09T22:29:40.3420825Z"
}
```

### Example 10: Add a Snowflake application role to an access package

#### Request

The following example shows a request to add a Snowflake application role to an access package.

Before this request, you must have already added the access package resource `f805b2d8-d7ff-43ba-a8c5-eb7d8732be77` for the Snowflake application `PP_TEST_APP` to the access package catalog containing this access package. The resource could have been added to the catalog by [creating an access package resource request](entitlementmanagement-post-accesspackageresourcerequests).

```http
POST https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackages/{id}/accessPackageResourceRoleScopes
Content-type: application/json

{
    "accessPackageResourceRole": {
        "originId": "TargetSystemApplication_PP_ROLE",
        "displayName": "PP_ROLE",
        "description": null,
        "accessPackageResource": {
            "id": "f805b2d8-d7ff-43ba-a8c5-eb7d8732be77",
            "description": null,
            "displayName": "PP_TEST_APP",
            "resourceType": "TargetSystemApplication_application",
            "originId": "cd685bb7-5d41-4a95-ac5e-f925b625ea25_PP_TEST_APP",
            "originSystem": "AadApplication"
        },
        "originSystem": "AadApplication"
    },
    "accessPackageResourceScope": {
        "id": "94fd5302-6a81-4e90-871a-5c7a893765ed",
        "displayName": "Root",
        "description": "Root Scope",
        "originId": "cd685bb7-5d41-4a95-ac5e-f925b625ea25_PP_TEST_APP",
        "originSystem": "AadApplication",
        "roleOriginId": null,
        "isRootScope": true
    }
}
```

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
    "id": "d7de31a5-fa4b-4bd2-8329-9239dbf14998_94fd5302-6a81-4e90-871a-5c7a893765ed",
    "createdBy": "admin@example.com",
    "createdDateTime": "2026-02-09T22:29:40.3420825Z",
    "modifiedBy": "admin@example.com",
    "modifiedDateTime": "2026-02-09T22:29:40.3420825Z"
}
```