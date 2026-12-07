---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2025-11-13T10:32:00.0000000Z
git_commit_id: b22910642f2464336204104c2a6863d4b0a7b4d9
---

# Get training - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Get an attack simulation [training](resources/training) for a tenant.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AttackSimulation.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | AttackSimulation.Read.All | Not available. |

## HTTP request

```http
GET /security/attackSimulation/trainings/{trainingId}
```

## Optional query parameters

This method doesn't currently support the [OData query parameters](/en-us/graph/query-parameters) to customize the response.

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a [training](resources/training) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/security/attackSimulation/trainings/21b2b7d1-11ae-a7a8-99c8-9029a4e70cc9
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#security/attackSimulation/trainings/$entity",
    "id": "db8175cd-bafe-433a-a823-a2d6dd6c5e6a",
    "displayName": "Mass Market Phishing - Amazon Gift Card",
    "description": "Mass Market Phishing - Amazon Gift Card",
    "durationInMinutes": 3,
    "source": "global",
    "type": "unknown",
    "tags": [
        "CredentialHarvesting",
        "DriveByUrl",
        "Compliance",
        "Basic",
        "Phishing"
    ],
    "availabilityStatus": "available",
    "supportedLocales": [
        "tr",
        "pl",
        "fa",
        "da",
        "nl"
    ],
    "hasEvaluation": false,
    "createdDateTime": "2020-09-18T06:54:46.1930597Z",
    "lastModifiedDateTime": "2023-03-28T12:01:33.3568194Z",
    "createdBy": {
        "email": "yibsu",
        "id": null,
        "displayName": null
    },
    "lastModifiedBy": {
        "email": "yibsu",
        "id": null,
        "displayName": null
    }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/training-get?view=graph-rest-beta&accept=text/markdown)
