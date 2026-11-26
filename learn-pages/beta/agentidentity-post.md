---
ms.date: 2025-10-27T00:00:00.0000000Z
updated_at: 2026-11-21T00:41:00.0000000Z
git_commit_id: fd4e2845db3c936648384403a19a91cd062687e1
---

# Create agentIdentity - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [agentIdentity](resources/agentidentity) object from the specified [agent identity blueprint](resources/agentidentityblueprint).

Alternatively, create an agent identity backed by a client ID metadata document (CIMD) by supplying the document URL instead of an agent identity blueprint identifier.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AgentIdentity.Create.All | AgentIdentity.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AgentIdentity.Create.All | AgentIdentity.CreateAsManager, AgentIdentity.ReadWrite.All |

Important

- A principal who creates an agent identity blueprint or blueprint principal is automatically assigned as the owner.
- Owners can create and modify agent identities associated with a blueprint they own without being assigned an Agent ID role.
- For nonowners to call this API in delegated scenarios using work or school accounts, the admin must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference). This operation supports the following least-privileged built-in role:
    - [Agent ID Administrator](/en-us/entra/identity/role-based-access-control/permissions-reference#agent-id-administrator)

## HTTP request

```http
POST /servicePrincipals/microsoft.graph.agentIdentity
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of an [agentIdentity](resources/agentidentity) object. The request body must contain **displayName** and a valid **sponsor** reference. To create an identity from a blueprint, also supply **agentIdentityBlueprintId**. To create a CIMD-backed identity, supply **clientIdMetadataDocumentUrl** instead; don't supply an external **agentIdentityBlueprintId**.

The **clientIdMetadataDocumentUrl** must be an absolute HTTPS URL with a host and a path that contains no `.` or `..` segments. It must not contain user information, a query, or a fragment. An explicit port is allowed and preserved; URLs that differ only by an explicit port are distinct. The service validates and canonicalizes the URL but doesn't retrieve the document. The URL can't be changed after creation.

Don't supply **hasClientIdMetadataDocument** in the request body. This read-only property is computed by the service.

The **displayName** must follow the [agent identity display-name character rules](resources/agentidentity#properties).

For a blueprint with **isSingleInstance** set to `true`, this operation creates an agent identity backed directly by that blueprint without creating an agent identity blueprint principal. Its **instanceMode** is `singleInstance`. For the default blueprint-based multi-instance topology, **instanceMode** is `multiInstance`. The service determines **instanceMode**; don't supply it in the request body.

## Response

If successful, this method returns a `201 Created` response code and a [agentIdentity](resources/agentidentity) object in the response body.

If **displayName** contains prohibited characters, this method returns `400 Bad Request` with a property-specific `ProhibitedCharactersInDisplayName` error code for `displayName`. The error message identifies the prohibited Unicode code points.

If **clientIdMetadataDocumentUrl** doesn't satisfy the URL requirements in the request body section, this method returns `400 Bad Request`.

If a service principal for the same CIMD URL already exists, this method returns `409 Conflict` with the error code `Request_MultipleObjectsWithSameKeyValue`. The error message indicates that the service principal name is already in use. The response can also include `ObjectConflict` in `error.details[].code`.

For information about errors returned by agent identity APIs, see [Agent identity error codes](/en-us/entra/agent-id/identity-platform/error-codes).

If an active single-instance agent identity already exists for the same blueprint in the tenant, this method returns `409 Conflict`.

## Examples

### Example 1: Create a multi-instance agent identity

#### Request

The following example shows a request.

```http
POST https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentity
Content-type: application/json

{
  "displayName": "My Agent Identity",
  "agentIdentityBlueprintId": "65415bb1-9267-4313-bbf5-ae259732ee12",
  "sponsors@odata.bind": [
    "https://graph.microsoft.com/v1.0/users/acc9f0a1-9075-464f-9fe7-049bf1ae6481",
    "https://graph.microsoft.com/v1.0/groups/47309f33-e0ff-7be6-defe-28b504c8cd2e"
  ]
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#servicePrincipals/$entity",
    "@odata.type": "#microsoft.graph.agentIdentity",
    "id": "59e617e5-e447-4adc-8b88-00af644d7c92",
    "createdByAppId": "f98c895e-6ce2-4f5b-a31b-da7e48f25daa",
    "displayName": "My Agent Identity",
    "instanceMode": "multiInstance",
    "servicePrincipalType": "ServiceIdentity",
    "tags": [],
    "agentIdentityBlueprintId": "65415bb1-9267-4313-bbf5-ae259732ee12"
}
```

### Example 2: Create a single-instance agent identity

The blueprint identified by **agentIdentityBlueprintId** was created with **isSingleInstance** set to `true`.

#### Request

```http
POST https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentity
Content-Type: application/json

{
  "displayName": "Contoso Single-Instance Agent",
  "agentIdentityBlueprintId": "65415bb1-9267-4313-bbf5-ae259732ee12",
  "sponsors@odata.bind": [
    "https://graph.microsoft.com/v1.0/users/acc9f0a1-9075-464f-9fe7-049bf1ae6481"
  ]
}
```

#### Response

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.agentIdentity",
  "id": "59e617e5-e447-4adc-8b88-00af644d7c92",
  "displayName": "Contoso Single-Instance Agent",
  "agentIdentityBlueprintId": "65415bb1-9267-4313-bbf5-ae259732ee12",
  "instanceMode": "singleInstance",
  "accountEnabled": true,
  "createdDateTime": "2026-11-02T23:00:00Z"
}
```

### Example 3: Create a CIMD-backed agent identity

#### Request

```http
POST https://graph.microsoft.com/beta/servicePrincipals/microsoft.graph.agentIdentity
Content-Type: application/json

{
  "displayName": "Contoso Agent",
  "clientIdMetadataDocumentUrl": "https://client.contoso.com/oauth/client-metadata.json",
  "sponsors@odata.bind": [
    "https://graph.microsoft.com/v1.0/users/acc9f0a1-9075-464f-9fe7-049bf1ae6481"
  ]
}
```

#### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "@odata.type": "#microsoft.graph.agentIdentity",
  "id": "11111111-2222-3333-4444-555555555555",
  "agentIdentityBlueprintId": "a1b2c3d4-e5f6-4789-abcd-0123456789ab",
  "displayName": "Contoso Agent",
  "clientIdMetadataDocumentUrl": "https://client.contoso.com/oauth/client-metadata.json",
  "hasClientIdMetadataDocument": true
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/agentidentity-post?view=graph-rest-1.0&accept=text/markdown)
