---
ms.date: 2024-08-13T00:00:00.0000000Z
updated_at: 2026-06-19T00:35:00.0000000Z
git_commit_id: 41a8240c9e82349a6a695509e5b5cfd74e2a7fa5
---

# List filteringPolicyLink objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.networkaccess

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [filteringPolicyLink](resources/networkaccess-filteringpolicylink) objects and their properties. The response can include one or more of the following objects:

- [cloudFirewallPolicyLink](resources/networkaccess-cloudfirewallpolicylink)
- [threatIntelligencePolicyLink](resources/networkaccess-threatintelligencepolicylink)
- [tlsInspectionPolicyLink](resources/networkaccess-tlsinspectionpolicylink) objects

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | NetworkAccessPolicy.Read.All | NetworkAccessPolicy.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Global Reader
- Global Secure Access Log Reader
- Global Secure Access Administrator
- Security Administrator

## HTTP request

```http
GET /filteringProfiles/{filteringProfileId}/policies
```

## Optional query parameters

This method doesn't support OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [filteringPolicyLink](resources/networkaccess-filteringpolicylink) objects in the response body.

## Examples

### Example 1: List filteringPolicyLink objects

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkaccess/filteringProfiles/519085fd-efb2-437c-af22-04bff0c2b571/policies
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#networkAccess/filteringProfiles('519085fd-efb2-437c-af22-04bff0c2b571')/policies",
    "value": [
        {
            "@odata.type": "#microsoft.graph.networkaccess.filteringPolicyLink",
            "id": "0f55c3c1-5502-48a6-8c49-570448226368",
            "state": "enabled",
            "version": "1.0.0",
            "priority": 100,
            "action": "block",
            "loggingState": "enabled",
            "lastModifiedDateTime": "2023-06-20T23:14:03Z",
            "createdDateTime": "2023-06-20T23:14:03Z",
            "policy": {
                "@odata.type": "#microsoft.graph.networkaccess.filteringPolicy",
                "id": "9f875dd1-c1d4-484a-a967-b428e4e1cafe",
                "name": "Social Media siteswer",
                "description": null,
                "version": "1.0.0",
                "lastModifiedDateTime": "2023-07-14T22:53:24Z",
                "createdDateTime": "2023-06-05T23:43:53Z"
            }
        }
    ]
}
```

### Example 2: List tlsInspectionPolicyLink objects

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/networkAccess/filteringProfiles/d734d2de-f2df-4b4a-8c4c-5111f8878275/policies?$filter=isof('microsoft.graph.networkaccess.tlsInspectionPolicyLink')
```

---

#### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "@odata.type": "#microsoft.graph.networkaccess.tlsInspectionPolicyLink",
      "id": "70405a6c-b823-c521-c981-de9d08a21f8f",
      "state": "enabled",
      "version": "1.0",
      "policy": {
        "@odata.type": "#microsoft.graph.networkaccess.tlsInspectionPolicy",
        "id": "b712c469-e7cd-e7cb-738f-94b199570b0d",
        "name": "Default TLS Inspection Policy",
        "description": "Policy for inspecting TLS traffic",
        "version": "1.0.0",
        "lastModifiedDateTime": "2025-06-02T20:54:19.146638Z",
        "settings": {
          "defaultAction": "bypass"
        }
      }
    }
  ]
}
```