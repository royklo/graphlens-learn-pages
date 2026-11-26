---
ms.date: 2024-08-06T00:00:00.0000000Z
updated_at: 2026-07-29T00:35:00.0000000Z
git_commit_id: 12a1a2fe692a496aac0bf67daad9ce97def96209
---

# virtualEventRegistration: cancel - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Cancel a registrant's [registration record](resources/virtualeventregistration) for a [webinar](resources/virtualeventwebinar) or [town hall](resources/virtualeventtownhall).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | VirtualEvent.ReadWrite | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | VirtualEventRegistration-Anon.ReadWrite.Chat | Not available. |

Note

- Use delegated permissions to cancel a registration record for a person who has a [Microsoft Entra ID](/en-us/entra/fundamentals/whatis).
- Use application permissions to cancel a registration record for an anonymous user.
- The `VirtualEventRegistration-Anon.ReadWrite.Chat` permission uses [resource-specific consent](/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent).

## HTTP request

To cancel the registration of a webinar:

```http
POST /solutions/virtualEvents/webinars/{webinarId}/registrations/{registrationId}/cancel
```

To cancel the registration of a town hall:

```http
POST /solutions/virtualEvents/townhalls/{townhallId}/registrations/{registrationId}/cancel
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this action returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/solutions/virtualEvents/webinars/f4b39f1c-520e-4e75-805a-4b0f2016a0c6@a1a56d21-a8a6-4a6b-97f8-ced53d30f143/registrations/127962bb-84e1-7b62-fd98-1c9d39def7b6/cancel
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/virtualeventregistration-cancel?view=graph-rest-beta&accept=text/markdown)
