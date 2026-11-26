---
ms.date: 2025-10-10T00:00:00.0000000Z
updated_at: 2026-08-04T00:35:00.0000000Z
git_commit_id: b569a7ae65107607011e3ac38ab617a8698e3cfc
---

# Update verifiedIdProfile - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of a [verifiedIdProfile](resources/verifiedidprofile) object.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | VerifiedId-Profile.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

Important

For delegated access using work or school accounts, the signed-in user must be assigned a supported [Microsoft Entra role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) or a custom role that grants the permissions required for this operation. *Authentication Policy Administrator* is the least privileged role supported for this operation.

## HTTP request

```http
PATCH /identity/verifiedId/profiles/{verifiedIdProfileId}
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply *only* the values for properties to update. Existing properties that aren't included in the request body maintain their previous values or are recalculated based on changes to other property values.

The following table specifies the properties that can be updated.

| Property | Type | Description |
| --- | --- | --- |
| description | String | Description for the verified ID profile. |
| faceCheckConfiguration | [faceCheckConfiguration](resources/facecheckconfiguration) | Set of properties configuring Microsoft Entra Verified ID Face Check behavior. |
| lastModifiedDateTime | DateTimeOffset | Date and time when the profile was last modified. |
| mobileDriversLicenseConfiguration | [mobileDriversLicenseConfiguration](resources/mobiledriverslicenseconfiguration) | Configuration for accepting mobile driver's licenses. |
| name | String | Display name for the verified ID profile. |
| priority | Int32 | Defines profile processing priority if multiple profiles are configured. |
| selfServiceIssuance | [verifiedIdSelfServiceIssuance](resources/verifiedidselfserviceissuance) | Configuration for self-service issuance. |
| state | verifiedIdProfileState | Enablement state for the profile. The possible values are: `enabled`, `disabled`, `unknownFutureValue`. |
| verifiedIdProfileConfiguration | [verifiedIdProfileConfiguration](resources/verifiedidprofileconfiguration) | Set of properties expressing the accepted issuer, claims binding, and credential type. |
| verifiedIdUsageConfigurations | [verifiedIdUsageConfiguration](resources/verifiedidusageconfiguration) collection | Collection defining the usage purpose for the profile. The possible values are: `recovery`, `onboarding`, `all`, `unknownFutureValue`, `verification`. Use the `Prefer: include-unknown-enum-members` request header to get the following value from this [evolvable enum](/en-us/graph/best-practices-concept#handling-future-members-in-evolvable-enumerations): `verification`. |
| verifierDid | String | Decentralized identifier (DID) string that represents the verifier in the verifiable credential exchange. |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/identity/verifiedId/profiles/ca15ec56-7adf-42ee-847b-00c3008264fb
Content-Type: application/json

{
  "verifiedIdProfileConfiguration": {
    "methodType": "tenantCustomCredential",
    "manifestUrl": "https://verifiedid.contoso.com/manifest"
  },
  "mobileDriversLicenseConfiguration": {
    "acceptedRegions": [
      "region-code"
    ],
    "documentStandard": "document-standard"
  },
  "selfServiceIssuance": {
    "isEnabled": true,
    "issuanceUrl": "https://verifiedid.contoso.com/issue"
  },
  "verifiedIdUsageConfigurations": [
    {
      "isEnabledForTestOnly": false,
      "purpose": "verification"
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

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/verifiedidprofile-update?view=graph-rest-1.0&accept=text/markdown)
