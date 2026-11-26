---
ms.date: 2024-06-22T00:00:00.0000000Z
updated_at: 2025-12-03T00:23:00.0000000Z
git_commit_id: e8eace7fa9bfa9e7afacfe9f5dec1ba42ffd493f
---

# Update inferenceClassificationOverride - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Change the **classifyAs** field of a [focused Inbox](resources/manage-focused-inbox) override as specified.

You cannot use PATCH to change any other fields in an [inferenceClassificationOverride](resources/inferenceclassificationoverride) instance.

If an override exists for a sender and the sender changes his/her display name, you can use [POST](inferenceclassification-post-overrides) to force an update to the name field in the existing override.

If an override exists for a sender and the sender changes his/her SMTP address, [deleting](inferenceclassificationoverride-delete) the existing override and [creating](inferenceclassification-post-overrides) a new one with the new SMTP address is the only way to "update" the override for this sender.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Mail.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Mail.ReadWrite | Not available. |
| Application | Mail.ReadWrite | Not available. |

## HTTP request

```http
PATCH /me/inferenceClassification/overrides/{id}
PATCH /users/{id}/inferenceClassification/overrides/{id}
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | string | Nature of the data in the body of an entity. Required. |

## Request body

In the request body, supply the new value for **classifyAs**. For best performance you shouldn't include existing values that are not changing.

| Property | Type | Description |
| --- | --- | --- |
| classifyAs | string | Specifies how incoming messages from a specific sender should always be classified as. The possible values are: `focused`, `other`. |

## Response

If successful, this method returns a `200 OK` response code and updated [inferenceClassificationOverride](resources/inferenceclassificationoverride) object in the response body.

## Example

### Request

The following example changes the override for the SMTP address randiw@contoso.com from `other` to `focused`.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/me/inferenceClassification/overrides/{id}
Content-type: application/json

{
  "classifyAs": "focused"
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "classifyAs": "focused",
  "senderEmailAddress": {
    "name": "Randi Welch",
    "address": "randiw@contoso.com"
  },
  "id": "98f5bdef-576a-404d-a2ea-07a3cf34af4r"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/inferenceclassificationoverride-update?view=graph-rest-1.0&accept=text/markdown)
