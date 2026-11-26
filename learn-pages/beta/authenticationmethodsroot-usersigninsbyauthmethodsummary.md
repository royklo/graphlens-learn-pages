---
ms.date: 2025-07-23T00:00:00.0000000Z
updated_at: 2025-08-20T01:15:00.0000000Z
git_commit_id: 396a80c37ad843a3c75069ccfc2e812c404ec58e
---

# authenticationMethodsRoot: userSignInsByAuthMethodSummary - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Gets a list of the number of successful sign ins for each authentication method that is available.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | AuditLog.Read.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be an owner or member of the group or be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. This operation supports the following built-in roles, which provide only the least privilege necessary:

- Reports Reader
- Security Reader
- Security Administrator
- Global Reader

## HTTP request

```http
GET /reports/authenticationMethods/userSignInsByAuthMethodSummary(period='{period}')
```

## Function parameters

In the request URL, provide the following query parameters with values.

| Parameter | Type | Description |
| --- | --- | --- |
| period | aggregationPeriod | The aggregation window to get summary for. The possible values are: `d1` (1 day), `d7` (7 days), `d30` (30 days). |

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this function returns a `200 OK` response code and a [userSignInUsageByAuthMethodActivity](resources/usersigninusagebyauthmethodactivity) collection in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
GET https://graph.microsoft.com/beta/reports/authenticationMethods/userSignInsByAuthMethodSummary(period='d1')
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
  "value": [
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "password",
      "successActivityCount": 1470
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "sms",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "smsSignIn",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "mobilePhone",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "alternateMobilePhone",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "officePhone",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "microsoftAuthenticatorPush",
      "successActivityCount": 8
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "oneTimePasscode",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "microsoftAuthenticatorPasswordless",
      "successActivityCount": 504
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "windowsHelloForBusiness",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "fido2SecurityKey",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "temporaryAccessPass",
      "successActivityCount": 90
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "macOsSecureEnclaveKey",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "passKeyDeviceBound",
      "successActivityCount": 843
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "passKeySynced",
      "successActivityCount": 0
    },
    {
      "@odata.type": "#microsoft.graph.userSignInUsageByAuthMethodActivity",
      "authenticationMethod": "externalAuthMethod",
      "successActivityCount": 0
    }
  ]
}

```