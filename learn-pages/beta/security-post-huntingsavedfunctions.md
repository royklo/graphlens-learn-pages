---
updated_at: 2026-12-24T00:43:00.0000000Z
---

# Create huntingSavedFunction - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a [huntingSavedFunction](resources/security-huntingsavedfunction) with a caller-provided, immutable ID.

Delegated calls respect the signed-in user's existing Defender hunting access. Application-only callers can create only shared organizational functions and must set **isShared** to `true`.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatHunting.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatHunting.ReadWrite.All | Not available. |

## HTTP request

```http
POST /security/huntingSavedFunctions
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [microsoft.graph.security.huntingSavedFunction](resources/security-huntingsavedfunction) object.

| Property | Type | Description |
| --- | --- | --- |
| body | String | Kusto Query Language (KQL) definition of the function. Required. |
| description | String | Description of the function. Optional. |
| id | String | Caller-provided identifier. Must start with a letter, contain only letters, numbers, dashes, or underscores, and be no longer than 100 characters. Required. |
| inputParameters | [microsoft.graph.security.huntingSchemaFunctionParameter](resources/security-huntingschemafunctionparameter) collection | Input parameter definitions. Optional. |
| isShared | Boolean | Whether the function is shared with the organization. Optional for delegated callers. Application-only callers must supply `true`. Can't be changed after creation. |
| name | String | Name of the function. Required. |
| path | String | Folder path used to organize the function. Optional. |

Don't supply computed properties such as **functionType**, **resourceId**, **isReadOnly**, **createdBy**, **lastModifiedBy**, **lastModifiedDateTime**, or **outputColumns**.

## Response

If successful, this method returns a `201 Created` response code and a [microsoft.graph.security.huntingSavedFunction](resources/security-huntingsavedfunction) object in the response body.

An invalid ID or request body returns `400 Bad Request`. An existing client ID or conflicting function name returns `409 Conflict`. For repeatable deployments, use [PATCH upsert](security-huntingsavedfunction-update).

## Examples

### Request

```http
POST https://graph.microsoft.com/beta/security/huntingSavedFunctions
Content-Type: application/json

{
  "id": "function-001",
  "name": "RecentProcessEvents",
  "path": "Endpoint",
  "description": "Returns process events from the past day.",
  "body": "DeviceProcessEvents | where Timestamp > ago(1d)",
  "isShared": true,
  "inputParameters": []
}
```

### Response

The response might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.huntingSavedFunction",
  "id": "function-001",
  "functionType": "defenderSavedFunction",
  "name": "RecentProcessEvents",
  "path": "Endpoint",
  "description": "Returns process events from the past day.",
  "body": "DeviceProcessEvents | where Timestamp > ago(1d)",
  "isShared": true,
  "isReadOnly": false,
  "lastModifiedDateTime": "2026-11-05T07:00:00Z",
  "inputParameters": []
}
```