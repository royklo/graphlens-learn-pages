---
ms.date: 2025-04-21T00:00:00.0000000Z
updated_at: 2026-11-26T00:40:00.0000000Z
git_commit_id: 4e0fc72e3534046b781f28d448d9909ae7fb5b51
---

# sensitivityLabel: computeRightsAndInheritance - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

Computes the rights and inheritance for sensitivity labels based on the input content and labels.

Before calling this API, ensure that your organization meets the following requirements:

- **Conditional Access configuration:** If your organization uses Microsoft Entra Conditional Access policies that restrict access to cloud applications, exclude **Microsoft Information Protection Sync Service** (MIP Sync Service), application ID `870c4f2e-85b6-4d43-bdda-6ed9a579b725`, from the applicable policies. Otherwise, these policies can block sensitivity label and usage rights evaluation, resulting in authorization failures.
- **Rights Management activation:** Ensure that Azure Rights Management (Azure RMS) is activated for your organization. Azure RMS is required for sensitivity label protection and rights evaluation.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | SensitivityLabel.Evaluate | SensitivityLabel.Evaluate.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | SensitivityLabel.Evaluate | SensitivityLabel.Evaluate.All |

## HTTP request

```http
POST /security/dataSecurityAndGovernance/sensitivityLabels/computeRightsAndInheritance
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the parameters.

The following table lists the parameters that are required when you call this action.

| Parameter | Type | Description |
| --- | --- | --- |
| delegatedUserEmail | String | The upn of the user for whom the rights and inheritance are being computed. |
| locale | String | The localization code (for example, 'en-US') to use for the inherited label content. |
| protectedContents | [protectedContent](resources/protectedcontent) collection | A collection of protected content entities for which rights and inheritance are being computed. |
| supportedContentFormats | String collection | A collection of content formats (for example, `email`, `file`) to include in the rights and inheritance calculation. |

## Response

If successful, this action returns a `200 OK` response code and a [computeRightsAndInheritanceResult](resources/computerightsandinheritanceresult) in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/security/dataSecurityAndGovernance/sensitivityLabels/computeRightsAndInheritance
Content-Type: application/json

{
  "delegatedUserEmail": "String",
  "locale": "String",
  "protectedContents": [
    {
      "@odata.type": "microsoft.graph.protectedContent"
    }
  ],
  "supportedContentFormats": [
    "String"
  ]
}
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
  "value": {
    "@odata.type": "microsoft.graph.computeRightsAndInheritanceResult"
  }
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/sensitivitylabel-computerightsandinheritance?view=graph-rest-beta&accept=text/markdown)
