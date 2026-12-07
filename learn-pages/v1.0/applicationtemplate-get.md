---
ms.date: 2026-05-13T00:00:00.0000000Z
updated_at: 2026-06-12T01:16:00.0000000Z
git_commit_id: 2d078dfc691e4864401e32b951faeaef5922e812
---

# Get applicationTemplate - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Retrieve the properties of an [applicationTemplate](resources/applicationtemplate) object. Details about optional risk properties such as **riskScore** and **riskFactors** are available with either the Microsoft Entra Suite or Microsoft Entra Internet Access license.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Not supported. | Not supported. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Additional permissions aren't required to call this API, as long as your application has a valid access token to call Microsoft Graph.

## HTTP request

```http
GET /applicationTemplates/{id}
```

## Optional query parameters

You can use a `$select` query parameter to specify only the properties you need for best performance. The **id** property is always returned. The `riskFactors` and `riskScore` properties aren't returned by default. You must use `$select` to include them. See Example 2.

For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and the requested [applicationTemplate](resources/applicationtemplate) object in the response body.

## Examples

### Example 1: Get application template

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/applicationTemplates/00000007-0000-0000-c000-000000000000
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#applicationTemplates/$entity",
    "@microsoft.graph.tips": "Use $select to choose only the properties your app needs, as this can lead to performance improvements. For example: GET applicationTemplates('<guid>')?$select=categories,description",
    "id": "00000007-0000-0000-c000-000000000000",
    "displayName": "Dynamics CRM Online",
    "homePageUrl": "http://www.microsoft.com/dynamics/crm",
    "supportedSingleSignOnModes": [
        "oidc",
        "external"
    ],
    "supportedProvisioningTypes": [],
    "logoUrl": "https://az495088.vo.msecnd.net/app-logo/crm_215.png",
    "categories": [
        "crm",
        "productivity",
        "collaboration",
        "businessMgmt"
    ],
    "publisher": "Microsoft Corporation",
    "description": null,
    "deprecationDate": null,
     "endpoints": [
        "crm2.dynamics.com",
        "crm.dynamics.com",
        "crm6.dynamics.com",
        "crm5.dynamics.com",
        "crm4.dynamics.com",
        "svc.dynamics.com",
        "dynamics.microsoft.com",
        "dynamics.com",
        "microsoftdynamics.us",
        "home.dynamics.com",
        "crm11.dynamics.com"
    ],
    "lastModifiedDateTime": "2026-03-27T16:51:49.594913Z",
    "isEntraIntegrated": true
}
```

### Example 2: Get application template with optional properties

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/v1.0/applicationTemplates/006a06ef-9160-42cd-88bf-17a7588fc844?$select=id,displayName,riskScore,riskFactors
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#applicationTemplates(id,displayName,riskScore,riskFactors)/$entity",
    "id": "de92ca39-7b85-4b4c-90d8-2885eff5100b",
    "displayName": "LinkedIn Lookup",
    "riskScore": {
        "total": 9.910557,
        "security": 9.95,
        "provider": 9.611832,
        "compliance": 9.931034,
        "legal": 10.0
    },
    "riskFactors": {
        "general": {
            "hasDisasterRecoveryPlan": true
            // ... omitted for brevity
        },
        "security": {
            "hasMFA": true
            // ... omitted for brevity
        },
        "compliance": {
            "cobit": true
            // ... omitted for brevity
        },
        "legal": {
            "hasDmca": null
            // ... omitted for brevity
        }
    }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/applicationtemplate-get?view=graph-rest-beta&accept=text/markdown)
