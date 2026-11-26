---
ms.date: 2025-10-10T00:00:00.0000000Z
updated_at: 2026-08-04T00:35:00.0000000Z
git_commit_id: b569a7ae65107607011e3ac38ab617a8698e3cfc
---

# Create verifiedIdProfile - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Create a new [verifiedIdProfile](resources/verifiedidprofile) object.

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
POST /identity/verifiedId/profiles
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

## Request body

In the request body, supply a JSON representation of the [verifiedIdProfile](resources/verifiedidprofile) object.

You can specify the following properties when creating a **verifiedIdProfile**.

| Property | Type | Description |
| --- | --- | --- |
| description | String | Description for the verified Id profile. Required. |
| faceCheckConfiguration | [faceCheckConfiguration](resources/facecheckconfiguration) | Set of properties configuring Entra Verified ID Face Check behavior. Required. |
| lastModifiedDateTime | DateTimeOffset | DateTime the profile was last modified. Optional. |
| mobileDriversLicenseConfiguration | [mobileDriversLicenseConfiguration](resources/mobiledriverslicenseconfiguration) | Configuration for accepting mobile driver's licenses. Optional. |
| name | String | Display name for the verified Id profile. Required. |
| priority | Int32 | Defines profile processing priority if multiple profiles are configured. Optional. |
| selfServiceIssuance | [verifiedIdSelfServiceIssuance](resources/verifiedidselfserviceissuance) | Configuration for self-service issuance. Optional. |
| state | verifiedIdProfileState | Enablement state for the profile. The possible values are: `enabled`, `disabled`, `unknownFutureValue`. Required. |
| verifiedIdProfileConfiguration | [verifiedIdProfileConfiguration](resources/verifiedidprofileconfiguration) | Set of properties expressing the accepted issuer, claims binding, and credential type. Required. |
| verifiedIdUsageConfigurations | [verifiedIdUsageConfiguration](resources/verifiedidusageconfiguration) collection | Collection defining the usage purpose for the profile. The possible values are: `recovery`, `onboarding`, `all`, `unknownFutureValue`, `verification`. Use the `Prefer: include-unknown-enum-members` request header to get the following value from this [evolvable enum](/en-us/graph/best-practices-concept#handling-future-members-in-evolvable-enumerations): `verification`. Required. |
| verifierDid | String | Decentralized Identifier (DID) string that represents the verifier in the verifiable credential exchange. Required. |

## Response

If successful, this method returns a `201 Created` response code and a [verifiedIdProfile](resources/verifiedidprofile) object in the response body.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/identity/verifiedId/profiles
Content-Type: application/json

{
  "name": "Contoso Verified ID",
  "description": "Contoso Verified Identity",
  "lastModifiedDateTime": null,
  "state": "enabled",
  "verifierDid": "did:web:eu.did-dev.contoso.io",
  "priority": 0,
  "verifiedIdProfileConfiguration": {
      "methodType": "tenantCustomCredential",
      "type": "verifiedIdentity",
      "manifestUrl": "https://verifiedid.contoso.com/manifest",
      "acceptedIssuer": "did:web:eu.did-dev.contoso.io",
      "claimBindingSource": "directory",
      "claimBindings": [
          {
              "sourceAttribute": "First name",
              "verifiedIdClaim": "vc.credentialSubject.firstName"
          },
          {
              "sourceAttribute": "Last name",
              "verifiedIdClaim": "vc.credentialSubject.lastName"
          }
      ]
  },
  "faceCheckConfiguration": {
      "isEnabled": true,
      "sourcePhotoClaimName": "portrait"
  },
  "mobileDriversLicenseConfiguration": {
      "acceptedRegions": [
          "region-code"
      ],
      "documentStandard": "document-standard"
  },
  "verifiedIdUsageConfigurations": [
      {
          "isEnabledForTestOnly": true,
          "purpose": "verification"
      }
  ],
  "selfServiceIssuance": {
      "isEnabled": true,
      "issuanceUrl": "https://verifiedid.contoso.com/issue"
  }
}
```

---

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-Type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#identity/verifiedId/profiles/$entity",
    "id": "ca15ec56-7adf-42ee-847b-00c3008264fb",
    "name": "Contoso Verified ID",
    "description": "Contoso Verified ID",
    "lastModifiedDateTime": null,
    "state": "enabled",
    "verifierDid": "did:web:eu.did-dev.contoso.io",
    "priority": 0,
    "verifiedIdProfileConfiguration": {
        "methodType": "tenantCustomCredential",
        "type": "verifiedIdentity",
        "manifestUrl": "https://verifiedid.contoso.com/manifest",
        "acceptedIssuer": "did:web:eu.did-dev.contoso.io",
        "claimBindingSource": "directory",
        "claimBindings": [
            {
                "sourceAttribute": "First name",
                "verifiedIdClaim": "vc.credentialSubject.firstName"
            },
            {
                "sourceAttribute": "Last name",
                "verifiedIdClaim": "vc.credentialSubject.lastName"
            }
        ]
    },
    "faceCheckConfiguration": {
        "isEnabled": true,
        "sourcePhotoClaimName": "portrait"
    },
    "mobileDriversLicenseConfiguration": {
        "acceptedRegions": [
            "region-code"
        ],
        "documentStandard": "document-standard"
    },
    "verifiedIdUsageConfigurations": [
        {
            "isEnabledForTestOnly": true,
            "purpose": "verification"
        }
    ],
    "selfServiceIssuance": {
        "isEnabled": true,
        "issuanceUrl": "https://verifiedid.contoso.com/issue"
    }
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/identityverifiedidroot-post-profiles?view=graph-rest-1.0&accept=text/markdown)
