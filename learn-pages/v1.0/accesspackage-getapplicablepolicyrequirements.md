---
ms.date: 2024-04-04T00:00:00.0000000Z
updated_at: 2026-07-04T00:35:00.0000000Z
git_commit_id: ace28590d96809db6965fcc621975b09e5778a74
---

# accessPackage: getApplicablePolicyRequirements - Microsoft Graph v1.0 | Microsoft Learn

Namespace: microsoft.graph

In [Microsoft Entra entitlement management](resources/entitlementmanagement-overview), this action retrieves [accessPackageAssignmentRequestRequirements](resources/accesspackageassignmentrequestrequirements) objects for an [accessPackage](resources/accesspackage) that the currently signed-in user can use to create an [accessPackageAssignmentRequest](resources/accesspackageassignmentrequest). Each requirement object corresponds to an access package assignment policy that the currently signed-in user is allowed to request an assignment for.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | EntitlementMgmt-SubjectAccess.ReadWrite | EntitlementManagement.Read.All, EntitlementManagement.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
POST /identityGovernance/entitlementManagement/accessPackages/{accessPackageId}/getApplicablePolicyRequirements
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and an [accessPackageAssignmentRequestRequirements](resources/accesspackageassignmentrequestrequirements) collection in the response body, one object for each policy for which the user is an **allowedRequestor**. If there is a policy with no requirements, the **accessPackageAssignmentRequestRequirements** will have `false` and `null` values. If there are no policies where the user is an **allowedRequestor**, an empty collection will be returned instead.

## Examples

### Request

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/identityGovernance/entitlementManagement/accessPackages/{accessPackageId}/getApplicablePolicyRequirements
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "value": [
    {
      "policyId": "d6322c23-04d6-eb11-b22b-c8d9d21f4e9a",
      "policyDisplayName": "Initial Policy",
      "policyDescription": "Initial Policy",
      "isApprovalRequiredForAdd": false,
      "isApprovalRequiredForUpdate": false,
      "isRequestorJustificationRequired": false,
      "allowCustomAssignmentSchedule": true,
      "schedule": {
        "expiration": {
          "endDateTime": null,
          "duration": "P365D",
          "type": "afterDuration"
        }
      },
      "questions": [
        {
          "@odata.type": "#microsoft.graph.textInputQuestion",
          "id": "0fd349e2-a3a7-4712-af08-660f29c12b90",
          "isRequired": true,
          "sequence": 0,
          "isSingleLineQuestion": true,
          "text": {
            "defaultText": "What is your display name",
            "localizedTexts": []
          }
        }
      ]
    }
  ]
}
```

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/accesspackage-getapplicablepolicyrequirements?view=graph-rest-beta&accept=text/markdown)
