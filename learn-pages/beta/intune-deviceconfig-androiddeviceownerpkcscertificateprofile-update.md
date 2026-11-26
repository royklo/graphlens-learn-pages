---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update androidDeviceOwnerPkcsCertificateProfile - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [androidDeviceOwnerPkcsCertificateProfile](resources/intune-deviceconfig-androiddeviceownerpkcscertificateprofile) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementConfiguration.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementConfiguration.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceManagement/deviceConfigurations/{deviceConfigurationId}
PATCH /deviceManagement/deviceConfigurations/{deviceConfigurationId}/groupAssignments/{deviceConfigurationGroupAssignmentId}/deviceConfiguration
PATCH /deviceManagement/deviceConfigurations/{deviceConfigurationId}/microsoft.graph.windowsDomainJoinConfiguration/networkAccessConfigurations/{deviceConfigurationId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [androidDeviceOwnerPkcsCertificateProfile](resources/intune-deviceconfig-androiddeviceownerpkcscertificateprofile) object.

The following table shows the properties that are required when you create the [androidDeviceOwnerPkcsCertificateProfile](resources/intune-deviceconfig-androiddeviceownerpkcscertificateprofile).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| lastModifiedDateTime | DateTimeOffset | DateTime the object was last modified. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| roleScopeTagIds | String collection | List of Scope Tags for this Entity instance. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| supportsScopeTags | Boolean | Indicates whether or not the underlying Device Configuration supports the assignment of scope tags. Assigning to the ScopeTags property is not allowed when this value is false and entities will not be visible to scoped users. This occurs for Legacy policies created in Silverlight and can be resolved by deleting and recreating the policy in the Azure Portal. This property is read-only. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| deviceManagementApplicabilityRuleOsEdition | [deviceManagementApplicabilityRuleOsEdition](resources/intune-deviceconfig-devicemanagementapplicabilityruleosedition) | The OS edition applicability for this Policy. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| deviceManagementApplicabilityRuleOsVersion | [deviceManagementApplicabilityRuleOsVersion](resources/intune-deviceconfig-devicemanagementapplicabilityruleosversion) | The OS version applicability rule for this Policy. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| deviceManagementApplicabilityRuleDeviceMode | [deviceManagementApplicabilityRuleDeviceMode](resources/intune-deviceconfig-devicemanagementapplicabilityruledevicemode) | The device mode applicability rule for this Policy. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| createdDateTime | DateTimeOffset | DateTime the object was created. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| description | String | Admin provided description of the Device Configuration. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| displayName | String | Admin provided name of the device configuration. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| version | Int32 | Version of the device configuration. Inherited from [deviceConfiguration](resources/intune-shared-deviceconfiguration) |
| renewalThresholdPercentage | Int32 | Certificate renewal threshold percentage. Valid values 1 to 99 Inherited from [androidDeviceOwnerCertificateProfileBase](resources/intune-deviceconfig-androiddeviceownercertificateprofilebase) |
| subjectNameFormat | [subjectNameFormat](resources/intune-deviceconfig-subjectnameformat) | Certificate Subject Name Format. Inherited from [androidDeviceOwnerCertificateProfileBase](resources/intune-deviceconfig-androiddeviceownercertificateprofilebase). Possible values are: `commonName`, `commonNameIncludingEmail`, `commonNameAsEmail`, `custom`, `commonNameAsIMEI`, `commonNameAsSerialNumber`, `commonNameAsAadDeviceId`, `commonNameAsIntuneDeviceId`, `commonNameAsDurableDeviceId`. |
| certificateValidityPeriodValue | Int32 | Value for the Certificate Validity Period. Inherited from [androidDeviceOwnerCertificateProfileBase](resources/intune-deviceconfig-androiddeviceownercertificateprofilebase) |
| certificateValidityPeriodScale | [certificateValidityPeriodScale](resources/intune-shared-certificatevalidityperiodscale) | Scale for the Certificate Validity Period. Inherited from [androidDeviceOwnerCertificateProfileBase](resources/intune-deviceconfig-androiddeviceownercertificateprofilebase). Possible values are: `days`, `months`, `years`. |
| extendedKeyUsages | [extendedKeyUsage](resources/intune-deviceconfig-extendedkeyusage) collection | Extended Key Usage (EKU) settings. This collection can contain a maximum of 500 elements. Inherited from [androidDeviceOwnerCertificateProfileBase](resources/intune-deviceconfig-androiddeviceownercertificateprofilebase) |
| subjectAlternativeNameType | [subjectAlternativeNameType](resources/intune-shared-subjectalternativenametype) | Certificate Subject Alternative Name Type. Inherited from [androidDeviceOwnerCertificateProfileBase](resources/intune-deviceconfig-androiddeviceownercertificateprofilebase). Possible values are: `none`, `emailAddress`, `userPrincipalName`, `customAzureADAttribute`, `domainNameService`, `universalResourceIdentifier`. |
| certificationAuthority | String | PKCS Certification Authority |
| certificationAuthorityName | String | PKCS Certification Authority Name |
| certificationAuthorityType | [deviceManagementCertificationAuthority](resources/intune-deviceconfig-devicemanagementcertificationauthority) | Certification authority type. Possible values are: `notConfigured`, `microsoft`, `digiCert`. |
| certificateTemplateName | String | PKCS Certificate Template Name |
| subjectAlternativeNameFormatString | String | Custom String that defines the AAD Attribute. |
| subjectNameFormatString | String | Custom format to use with SubjectNameFormat = Custom. Example: CN={{EmailAddress}},E={{EmailAddress}},OU=Enterprise Users,O=Contoso Corporation,L=Redmond,ST=WA,C=US |
| certificateStore | [certificateStore](resources/intune-shared-certificatestore) | Target store certificate. Possible values are: `user`, `machine`. |
| customSubjectAlternativeNames | [customSubjectAlternativeName](resources/intune-deviceconfig-customsubjectalternativename) collection | Custom Subject Alternative Name Settings. This collection can contain a maximum of 500 elements. |
| certificateAccessType | [androidDeviceOwnerCertificateAccessType](resources/intune-deviceconfig-androiddeviceownercertificateaccesstype) | Certificate access type. Possible values are: `userApproval`, `specificApps`, `unknownFutureValue`. |
| silentCertificateAccessDetails | [androidDeviceOwnerSilentCertificateAccess](resources/intune-deviceconfig-androiddeviceownersilentcertificateaccess) collection | Certificate access information. This collection can contain a maximum of 50 elements. |

## Response

If successful, this method returns a `200 OK` response code and an updated [androidDeviceOwnerPkcsCertificateProfile](resources/intune-deviceconfig-androiddeviceownerpkcscertificateprofile) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceManagement/deviceConfigurations/{deviceConfigurationId}
Content-type: application/json
Content-length: 2303

{
  "@odata.type": "#microsoft.graph.androidDeviceOwnerPkcsCertificateProfile",
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "supportsScopeTags": true,
  "deviceManagementApplicabilityRuleOsEdition": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsEdition",
    "osEditionTypes": [
      "windows10EnterpriseN"
    ],
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleOsVersion": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsVersion",
    "minOSVersion": "Min OSVersion value",
    "maxOSVersion": "Max OSVersion value",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleDeviceMode": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleDeviceMode",
    "deviceMode": "sModeConfiguration",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "renewalThresholdPercentage": 10,
  "subjectNameFormat": "commonNameIncludingEmail",
  "certificateValidityPeriodValue": 14,
  "certificateValidityPeriodScale": "months",
  "extendedKeyUsages": [
    {
      "@odata.type": "microsoft.graph.extendedKeyUsage",
      "name": "Name value",
      "objectIdentifier": "Object Identifier value"
    }
  ],
  "subjectAlternativeNameType": "emailAddress",
  "certificationAuthority": "Certification Authority value",
  "certificationAuthorityName": "Certification Authority Name value",
  "certificationAuthorityType": "microsoft",
  "certificateTemplateName": "Certificate Template Name value",
  "subjectAlternativeNameFormatString": "Subject Alternative Name Format String value",
  "subjectNameFormatString": "Subject Name Format String value",
  "certificateStore": "machine",
  "customSubjectAlternativeNames": [
    {
      "@odata.type": "microsoft.graph.customSubjectAlternativeName",
      "sanType": "emailAddress",
      "name": "Name value"
    }
  ],
  "certificateAccessType": "specificApps",
  "silentCertificateAccessDetails": [
    {
      "@odata.type": "microsoft.graph.androidDeviceOwnerSilentCertificateAccess",
      "packageId": "Package Id value"
    }
  ]
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 2475

{
  "@odata.type": "#microsoft.graph.androidDeviceOwnerPkcsCertificateProfile",
  "id": "5e86a0e6-a0e6-5e86-e6a0-865ee6a0865e",
  "lastModifiedDateTime": "2017-01-01T00:00:35.1329464-08:00",
  "roleScopeTagIds": [
    "Role Scope Tag Ids value"
  ],
  "supportsScopeTags": true,
  "deviceManagementApplicabilityRuleOsEdition": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsEdition",
    "osEditionTypes": [
      "windows10EnterpriseN"
    ],
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleOsVersion": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleOsVersion",
    "minOSVersion": "Min OSVersion value",
    "maxOSVersion": "Max OSVersion value",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "deviceManagementApplicabilityRuleDeviceMode": {
    "@odata.type": "microsoft.graph.deviceManagementApplicabilityRuleDeviceMode",
    "deviceMode": "sModeConfiguration",
    "name": "Name value",
    "ruleType": "exclude"
  },
  "createdDateTime": "2017-01-01T00:02:43.5775965-08:00",
  "description": "Description value",
  "displayName": "Display Name value",
  "version": 7,
  "renewalThresholdPercentage": 10,
  "subjectNameFormat": "commonNameIncludingEmail",
  "certificateValidityPeriodValue": 14,
  "certificateValidityPeriodScale": "months",
  "extendedKeyUsages": [
    {
      "@odata.type": "microsoft.graph.extendedKeyUsage",
      "name": "Name value",
      "objectIdentifier": "Object Identifier value"
    }
  ],
  "subjectAlternativeNameType": "emailAddress",
  "certificationAuthority": "Certification Authority value",
  "certificationAuthorityName": "Certification Authority Name value",
  "certificationAuthorityType": "microsoft",
  "certificateTemplateName": "Certificate Template Name value",
  "subjectAlternativeNameFormatString": "Subject Alternative Name Format String value",
  "subjectNameFormatString": "Subject Name Format String value",
  "certificateStore": "machine",
  "customSubjectAlternativeNames": [
    {
      "@odata.type": "microsoft.graph.customSubjectAlternativeName",
      "sanType": "emailAddress",
      "name": "Name value"
    }
  ],
  "certificateAccessType": "specificApps",
  "silentCertificateAccessDetails": [
    {
      "@odata.type": "microsoft.graph.androidDeviceOwnerSilentCertificateAccess",
      "packageId": "Package Id value"
    }
  ]
}
```