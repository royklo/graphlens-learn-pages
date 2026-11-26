---
ms.date: 2024-12-19T00:00:00.0000000Z
updated_at: 2025-11-08T00:36:00.0000000Z
git_commit_id: c5bdea5b2d849451be9b260f1f9bbf3d27997198
---

# Create webApplicationSegment - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [webApplicationSegment](resources/webapplicationsegment) object.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation.

- *Application Administrator* is the least privileged role supported for this operation.
- *Cloud Application Administrator* can't manage app proxy settings.

## HTTP request

```http
POST /applications/{applicationObjectId}/onPremisesPublishing/segmentsConfiguration/microsoft.graph.webSegmentConfiguration/applicationSegments
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [webApplicationSegment](resources/webapplicationsegment) object.

You can specify the following properties when creating a **webApplicationSegment**.

| Property | Type | Description |
| --- | --- | --- |
| alternateUrl | String | Optional. If you're configuring a traffic manager in front of multiple app proxy application segments, this property contains the user-friendly URL that points to the traffic manager. |
| externalUrl | String | Required. The published external URL for the application segment; for example, `https://intranet.contoso.com/`. |
| internalUrl | String | Required. The internal URL of the application segment; for example, `https://intranet/`. |
| corsConfigurations | [corsConfiguration_v2](resources/corsconfiguration_v2) collection | Optional. A collection of CORS Rule definitions for a particular application segment. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/applications/2709c601-fcff-4010-94ea-5f862f755568/onPremisesPublishing/segmentsConfiguration/microsoft.graph.webSegmentConfiguration/applicationSegments/
Content-Type: application/json

{
    "externalUrl": "https://fe.contoso.com",
    "internalUrl": "https://be.contoso.com",
    "corsConfigurations": [
        {
            "resource": "/",
            "allowedOrigins": "*",
            "allowedHeaders": "*",
            "allowedMethods": "*",
            "maxAgeInSeconds": "3000"
        }
    ]
}
```

---

### Response

The following example shows the response.

```http
HTTP/1.1 204 No Content
```