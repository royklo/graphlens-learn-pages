---
ms.date: 2024-08-02T00:00:00.0000000Z
updated_at: 2026-04-10T00:35:00.0000000Z
git_commit_id: 49d42f58f2a1f55c7eb6a73c0cd5c610cb095bd9
---

# Get applicationTemplate - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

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
GET /applicationTemplates/{applicationTemplate-id}
```

## Optional query parameters

You can use a `$select` query parameter to specify only the properties you need for best performance. The `riskFactors` and `riskScore` properties are not returned by default. You must use `$select` to include them. See [#example-2-get-application-template-with-optional-properties](Example 2).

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
GET https://graph.microsoft.com/beta/applicationTemplates/006a06ef-9160-42cd-88bf-17a7588fc844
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#applicationTemplates/$entity",
    "id": "de92ca39-7b85-4b4c-90d8-2885eff5100b",
    "displayName": "LinkedIn Lookup",
    "homePageUrl": "www.linkedin.com",
    "supportedSingleSignOnModes": [
        "saml",
        "external"
    ],
    "supportedProvisioningTypes": [
        "sync"
    ],
    "logoUrl": "https://galleryapplogos1.azureedge.net/app-logo/linkedinlookup_B8D516A4_215.png",
    "categories": [
        "collaboration",
        "social"
    ],
    "publisher": "LinkedIn",
    "deprecationDate": "2027-12-31",
    "description": "LinkedIn Lookup is the easiest way to find coworkers and teams at your company. Lookup is a new people search tool that combines employees' LinkedIn profile information and Active Directory information, allowing you to quickly find and contact your coworkers, on desktop or mobile. Requires an existing Lookup company subscription.",
    "endpoints": [
        "linkedin.com",
        "licdn.com",
        "platform-alib.linkedin.cn",
        "platform-akam.linkedin.cn",
        "platform-qtil.linkedin.cn",
        "www.linkedin.com"
    ],
    "lastModifiedDateTime": "2025-08-01T21:05:17.943549Z",
    "isEntraIntegrated": true,
    "informationalUrls": {
        "singleSignOnDocumentationUrl": "https://go.microsoft.com/fwlink/?linkid=847714",
        "appSignUpUrl": null
    },
    "supportedClaimConfiguration": {
        "nameIdPolicyFormat": "urn:oasis:names:tc:SAML:1.1:nameid-format:unspecified"
    },
    "configurationUris": [
        {
            "usage": "identifierUri",
            "appliesToSingleSignOnMode": "saml",
            "values": [
                "https://www.linkedin.com/lookup/*"
            ],
            "examples": [
                "https://www.linkedin.com/lookup/EXAMPLE"
            ],
            "isRequired": true
        },
        {
            "usage": "redirectUri",
            "appliesToSingleSignOnMode": "saml",
            "values": [
                "https://www.linkedin.com/checkpoint/enterprise/*"
            ],
            "examples": [
                "https://www.linkedin.com/checkpoint/enterprise/*"
            ],
            "isRequired": true
        }
    ]
}
```

### Example 2: Get application template with optional properties

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/applicationTemplates/006a06ef-9160-42cd-88bf-17a7588fc844?$select=id,displayName,riskScore,riskFactors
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#applicationTemplates(id,displayName,riskScore,riskFactors)/$entity",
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
            // ... omitted for brewity
        },
        "security": {
            "hasMFA": true
            // ... omitted for brewity
        },
        "compliance": {
            "cobit": true
            // ... omitted for brewity
        },
        "legal": {
            "hasDmca": null
            // ... omitted for brewity
        }
    }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/applicationtemplate-get?view=graph-rest-1.0&accept=text/markdown)
