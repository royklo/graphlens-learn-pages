---
ms.date: 2026-10-16T00:00:00.0000000Z
updated_at: 2026-11-03T00:35:00.0000000Z
git_commit_id: 1cb2961f010f8d6421ced4678dfa8ca9a61840e2
---

# Create roleManagementCustomCalloutExtension - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [roleManagementCustomCalloutExtension](resources/rolemanagementcustomcalloutextension) object for Privileged Identity Management (PIM).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | PrivilegedAccess-CustomExt.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | PrivilegedAccess-CustomExt.ReadWrite.All | Not available. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Privileged Role Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
POST /identityGovernance/privilegedAccess/customExtensions
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [roleManagementCustomCalloutExtension](resources/rolemanagementcustomcalloutextension) object.

| Property | Type | Description |
| --- | --- | --- |
| authenticationConfiguration | [customExtensionAuthenticationConfiguration](resources/customextensionauthenticationconfiguration) | The authentication configuration used to secure calls to the external app. Optional. |
| clientConfiguration | [customExtensionClientConfiguration](resources/customextensionclientconfiguration) | The timeout and retry settings for calls to the external app. Optional. |
| customAttributes | String collection | The custom attribute names to include in the callout payload. Required. |
| description | String | The description of the custom extension. Optional. |
| displayName | String | The display name of the custom extension. Optional. |
| endpointConfiguration | [customExtensionEndpointConfiguration](resources/customextensionendpointconfiguration) | The configuration for the external endpoint that PIM calls. Optional. |
| isEnabled | Boolean | Indicates whether the custom extension is enabled. Optional. |
| resourceType | [customExtensionResourceType](resources/enums#customextensionresourcetype-values) | The PIM provider to which the extension applies. The possible values are: `entraRoles`, `azureResources`, `entraGroups`, `unknownFutureValue`, `applicationAuthorization`, `appRoles`. Required. |
| type | [customCalloutExtensionType](resources/enums#customcalloutextensiontype-values) | The lifecycle stage at which PIM invokes the extension. The possible values are: `preApproval`, `postApproval`, `grant`, `revoke`, `unknownFutureValue`. Required. |

For the `applicationAuthorization` and `appRoles` values of **resourceType** to be returned in responses, use the `Prefer: include-unknown-enum-members` request header. For more information, see [Handling future members in evolvable enumerations](/en-us/graph/best-practices-concept#handling-future-members-in-evolvable-enumerations).

## Response

If successful, this method returns a `201 Created` response code and a [roleManagementCustomCalloutExtension](resources/rolemanagementcustomcalloutextension) object in the response body.

## Examples

### Request

The following example creates an enabled preapproval extension for PIM for Microsoft Entra roles.

```http
POST https://graph.microsoft.com/beta/identityGovernance/privilegedAccess/customExtensions
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.roleManagementCustomCalloutExtension",
  "displayName": "Role assignment ticket validation",
  "description": "Validates ticket information against the service desk",
  "resourceType": "entraRoles",
  "type": "preApproval",
  "customAttributes": ["department", "costCenter"],
  "isEnabled": true,
  "endpointConfiguration": {
    "@odata.type": "#microsoft.graph.httpRequestEndpoint",
    "targetUrl": "https://api.contoso.com/webhooks/role-assignments"
  },
  "clientConfiguration": {
    "timeoutInMilliseconds": 10000,
    "maximumRetries": 3
  },
  "authenticationConfiguration": {
    "@odata.type": "#microsoft.graph.azureAdTokenAuthentication",
    "resourceId": "api://api.contoso.com/00001111-aaaa-2222-bbbb-3333cccc4444"
  }
}
```

### Response

The following example shows the response.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.roleManagementCustomCalloutExtension",
  "id": "a1b2c3d4-e5f6-4a5b-8c9d-0e1f2a3b4c5d",
  "displayName": "Role assignment ticket validation",
  "description": "Validates ticket information against the service desk",
  "resourceType": "entraRoles",
  "type": "preApproval",
  "customAttributes": ["department", "costCenter"],
  "isEnabled": true,
  "endpointConfiguration": {
    "@odata.type": "#microsoft.graph.httpRequestEndpoint",
    "targetUrl": "https://api.contoso.com/webhooks/role-assignments"
  },
  "clientConfiguration": {
    "timeoutInMilliseconds": 10000,
    "maximumRetries": 3
  },
  "authenticationConfiguration": {
    "@odata.type": "#microsoft.graph.azureAdTokenAuthentication",
    "resourceId": "api://api.contoso.com/00001111-aaaa-2222-bbbb-3333cccc4444"
  }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/privilegedaccessroot-post-customextensions?view=graph-rest-1.0&accept=text/markdown)
