---
ms.date: 2024-11-06T00:00:00.0000000Z
updated_at: 2026-07-04T00:35:00.0000000Z
git_commit_id: ace28590d96809db6965fcc621975b09e5778a74
---

# List accessPackagecustomWorkflowExtensions - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

List the [accessPackageAssignmentRequestWorkflowExtension](resources/accesspackageassignmentrequestworkflowextension) and [accessPackageAssignmentWorkflowExtension](resources/accesspackageassignmentworkflowextension) objects in the **accessPackageCustomWorkflowExtensions** relationship of an [accessPackageCatalog](resources/accesspackagecatalog). The resulting list includes all the **customAccessPackageWorkflowExtension** objects for the catalog that the caller has access to read. Each object includes an `@odata.type` property that indicates whether the object is an **accessPackageAssignmentRequestWorkflowExtension** or an **accessPackageAssignmentWorkflowExtension**.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementManagement.Read.All | EntitlementManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | EntitlementManagement.Read.All | EntitlementManagement.ReadWrite.All |

Tip

For delegated access using work or school accounts, the signed-in user must be assigned an administrator role with supported role permissions through one of the following options:

- A [role in the Entitlement Management system](/en-us/entra/id-governance/entitlement-management-delegate)where the least privileged roles are:
    - *Catalog reader*. **This is the least privileged option**
    - *Catalog creator*
    - *Access package manager*
- More privileged [Microsoft Entra roles](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json)supported for this operation:
    - Security Reader
    - Global Reader
    - Compliance Administrator
    - Security Administrator
    - Identity Governance Administrator

In app-only scenarios, the calling app can be assigned one of the preceding supported roles instead of the `EntitlementManagement.Read.All` application permission. The *Catalog reader* role is less privileged than the `EntitlementManagement.Read.All` application permission.

For more information, see [Delegation and roles in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate) and [how to delegate access governance to access package managers in entitlement management](/en-us/entra/id-governance/entitlement-management-delegate-managers).

## HTTP request

```http
GET /identityGovernance/entitlementManagement/accessPackageCatalogs/{catalogId}/accessPackageCustomWorkflowExtensions
```

## Optional query parameters

This method supports the `$select` and `$filter` OData query parameters to help customize the response. For example, to search for access packages with a particular name, include a filter such as `$filter=contains(tolower(displayName),'team')` in the query. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [accessPackageAssignmentRequestWorkflowExtension](resources/accesspackageassignmentrequestworkflowextension) or [accessPackageAssignmentWorkflowExtension](resources/accesspackageassignmentworkflowextension) objects in the response body.

## Examples

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackageCatalogs/32efb28c-9a7a-446c-986b-ca6528c6669d/accessPackageCustomWorkflowExtensions
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
   "@odata.context":"https://graph.microsoft.com/beta/identityGovernance/entitlementManagement/accessPackageCatalogs/32efb28c-9a7a-446c-986b-ca6528c6669d/accessPackageCustomWorkflowExtensions",
   "value":[
      {
         "@odata.type":"#microsoft.graph.accessPackageAssignmentRequestWorkflowExtension",
         "id":"98ffaec5-ae8e-4902-a434-5ffc5d3d3cd0",
         "displayName":"test_action_0124",
         "description":"this is for graph testing only",
         "createdDateTime":"2022-01-24T21:48:57.15Z",
         "lastModifiedDateTime":"2022-01-24T21:55:44.953Z",
         "clientConfiguration":null,
         "endpointConfiguration":{
            "@odata.type":"#microsoft.graph.logicAppTriggerEndpointConfiguration",
            "subscriptionId":"38ab2ccc-3747-4567-b36b-9478f5602f0d",
            "resourceGroupName":"test",
            "logicAppWorkflowName":"elm-extension-email",
            "url":"https://prod-31.eastus.logic.azure.com:443/workflows/8ccffea766ae48e680gd9a22d1549bbc/triggers/manual/paths/invoke?api-version=2016-10-01"
         },
         "authenticationConfiguration":{
            "@odata.type":"#microsoft.graph.azureAdPopTokenAuthentication"
         },
         "callbackConfiguration":{
            "@odata.type":"microsoft.graph.customExtensionCallbackConfiguration",
            "durationBeforeTimeout":"PT1H"
         }
      },
      {
         "@odata.type":"#microsoft.graph.accessPackageAssignmentWorkflowExtension",
         "id":"98ffaec5-ae8e-4902-a434-5ffc5d3d3cd0",
         "displayName":"test_action_0124",
         "description":"this is for graph testing only",
         "createdDateTime":"2022-01-24T21:48:57.15Z",
         "lastModifiedDateTime":"2022-01-24T21:55:44.953Z",
         "clientConfiguration":null,
         "endpointConfiguration":{
            "@odata.type":"#microsoft.graph.logicAppTriggerEndpointConfiguration",
            "subscriptionId":"38ab2ccc-3747-4567-b36b-9478f5602f0d",
            "resourceGroupName":"test",
            "logicAppWorkflowName":"elm-extension-email",
            "url":"https://prod-31.eastus.logic.azure.com:443/workflows/9ccffea766ae48e680gd9a22d1549bbc/triggers/manual/paths/invoke?api-version=2016-10-01"
         },
         "authenticationConfiguration":{
            "@odata.type":"#microsoft.graph.azureAdPopTokenAuthentication"
         }
      }
   ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/accesspackagecatalog-list-accesspackagecustomworkflowextensions?view=graph-rest-1.0&accept=text/markdown)
