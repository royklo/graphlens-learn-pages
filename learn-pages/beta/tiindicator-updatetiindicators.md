---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2026-03-06T00:32:00.0000000Z
git_commit_id: 6e2f18d75745cdd670bd51e659cb5415dbf987f7
---

# tiIndicator: updateTiIndicators (deprecated) - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Note

The [tiIndicator](resources/tiindicator) entity is deprecated.

Update multiple threat intelligence (TI) indicators in one request instead of multiple requests.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatIndicators.ReadWrite.OwnedBy | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatIndicators.ReadWrite.OwnedBy | Not available. |

## HTTP request

```http
POST /security/tiIndicators/updateTiIndicators
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, provide a JSON object with the following parameters. For details about properties that can be updated, see [update tiIndicator](tiindicator-update). Required fields for each tiIndicator are: `id`, `expirationDateTime`, `targetProduct`.

| Parameter | Type | Description |
| --- | --- | --- |
| value | tiIndicator collection | Collection of **tiIndicators** to update. Each entity must have **id** and other editable properties to be updated. |

## Response

If successful, this method returns a `200 OK` response code and a collection of [tiIndicator](resources/tiindicator) objects in the response body. If there is an error, this method returns a `206 Partial Content` response code. See [Errors](resources/security-error-codes#threat-indicator-bulk-action-errors) for more information.

## Examples

The following example shows how to call this API.

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/security/tiIndicators/updateTiIndicators
Content-type: application/json

{
  "value": [
    {
      "id": "c6fb948b-89c5-3bba-a2cd-a9d9a1e430e4",
      "additionalInformation": "mytest"
    },
    {
      "id": "e58c072b-c9bb-a5c4-34ce-eb69af44fb1e",
      "additionalInformation": "test again"
    }
  ]
}

```

---

### Response

The following example shows the response.

Note

The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.tiIndicator",
      "id": "c6fb948b-89c5-3bba-a2cd-a9d9a1e430e4",
      "azureTenantId": "XXXXXXXXXXXXXXXXXX",
      "action": null,
      "additionalInformation": "mytest",
      "activityGroupNames": [],
      "confidence": 0,
      "description": "This is a test indicator for demo purpose. Take no action on any observables set in this indicator.",
    }
  ]
}
```