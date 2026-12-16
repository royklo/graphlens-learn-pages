---
updated_at: 2026-12-15T00:42:00.0000000Z
---

# Update huntingSavedFunction - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update a [huntingSavedFunction](resources/security-huntingsavedfunction) by its caller-provided ID. This method supports upsert: if the ID doesn't exist, the service creates the function with that ID.

Only a missing resource triggers creation. Authorization, validation, and other service failures aren't treated as requests to create a function.

Delegated calls respect the signed-in user's existing Defender hunting access. Application-only callers can update only shared organizational functions and must set **isShared** to `true` when creating a function.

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
PATCH /security/huntingSavedFunctions/{huntingSavedFunctionId}
```

The URL ID must start with a letter, contain only letters, numbers, dashes, or underscores, and be no longer than 100 characters.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

The service doesn't expose an ETag or enforce `If-Match` version preconditions. Updates use last-write-wins semantics.

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| body | String | Kusto Query Language (KQL) definition of the function. |
| description | String | Description of the function. |
| inputParameters | [microsoft.graph.security.huntingSchemaFunctionParameter](resources/security-huntingschemafunctionparameter) collection | Input parameter definitions, replaced as a collection with the parent function. |
| name | String | Name of the function. |
| path | String | Folder path used to organize the function. |

If the ID doesn't exist, supply the [create payload](security-post-huntingsavedfunctions), including **name** and **body**. The URL supplies the new resource's ID. Set **isShared** for the newly created function; application-only callers must use `true`.

The **id** and **isShared** properties can't be changed on an existing function. If you include **id** in the request body, it must match the URL ID. Don't supply computed properties.

## Response

If successful, this method returns a `200 OK` response code and an updated [microsoft.graph.security.huntingSavedFunction](resources/security-huntingsavedfunction) object in the response body.

If the function is created, this method returns `201 Created` and the new [microsoft.graph.security.huntingSavedFunction](resources/security-huntingsavedfunction).

An invalid ID, mismatched body ID, or incomplete create payload returns `400 Bad Request`. A conflicting ID or function name returns `409 Conflict`.

Concurrent updates can overwrite one another. **lastModifiedDateTime** is informational, not a concurrency token; clients must not rely on `412 Precondition Failed` to prevent stale writes.

## Examples

### Example 1: Update an existing function

#### Request

```http
PATCH https://graph.microsoft.com/beta/security/huntingSavedFunctions/function-001
Content-Type: application/json

{
  "description": "Returns process events from the past two days.",
  "body": "DeviceProcessEvents | where Timestamp > ago(2d)"
}
```

#### Response

The response might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.huntingSavedFunction",
  "id": "function-001",
  "name": "RecentProcessEvents",
  "description": "Returns process events from the past two days.",
  "body": "DeviceProcessEvents | where Timestamp > ago(2d)",
  "isShared": true,
  "lastModifiedDateTime": "2026-11-05T07:05:00Z"
}
```

### Example 2: Create a function with PATCH

This example assumes that `function-002` doesn't exist.

#### Request

```http
PATCH https://graph.microsoft.com/beta/security/huntingSavedFunctions/function-002
Content-Type: application/json

{
  "name": "RecentNetworkEvents",
  "body": "DeviceNetworkEvents | where Timestamp > ago(1d)",
  "isShared": true,
  "inputParameters": []
}
```

#### Response

The response might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.security.huntingSavedFunction",
  "id": "function-002",
  "name": "RecentNetworkEvents",
  "body": "DeviceNetworkEvents | where Timestamp > ago(1d)",
  "isShared": true,
  "inputParameters": []
}
```