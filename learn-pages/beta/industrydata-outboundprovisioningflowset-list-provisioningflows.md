---
ms.date: 2025-06-30T00:00:00.0000000Z
updated_at: 2025-07-23T10:06:00.0000000Z
git_commit_id: 82d0912dd8dd5a5f9a5e51d471f9c7f248f8e118
---

# List provisioningFlow objects - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph.industryData

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Get a list of the [provisioningFlow](resources/industrydata-provisioningflow) objects and their properties.

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ❌ | ❌ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permission | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | IndustryData-OutboundFlow.Read.All | IndustryData-OutboundFlow.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | IndustryData-OutboundFlow.Read.All | IndustryData-OutboundFlow.ReadWrite.All |

## HTTP request

```http
GET /external/industryData/outboundProvisioningFlowSets/{id}/provisioningFlows
```

## Optional query parameters

This method supports some of the OData query parameters to help customize the response. For general information, see [OData query parameters](/en-us/graph/query-parameters).

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a collection of [provisioningFlow](resources/industrydata-provisioningflow) objects in the response body.

Caution

The **markAllStudentsAsMinors** property of **additionalOptions** under **managementOptions** in [userProvisioningFlow](resources/industrydata-userprovisioningflow) is deprecated and will stop returning data on October 15, 2025. Going forward, use the **studentAgeGroup** property.

## Examples

### Request

The following example shows a request.

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/external/industryData/outboundProvisioningFlowSets/8c33d025-5e64-4550-2aa3-08dc4ac66fca/provisioningFlows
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
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#external/industryData/outboundProvisioningFlowSets('8c33d025-5e64-4550-2aa3-08dc4ac66fca')/provisioningFlows",
    "value": [
        {
            "@odata.type": "#microsoft.graph.industryData.securityGroupProvisioningFlow",
            "id": "51f99e09-bdc5-47ff-7a0a-08dc4ac74cf1",
            "createdDateTime": "2024-03-25T22:29:22.6303479Z",
            "lastModifiedDateTime": "2024-03-25T22:29:22.6303479Z",
            "readinessStatus": "disabled",
            "creationOptions": {
                "createBasedOnRoleGroup": true,
                "createBasedOnOrgPlusRoleGroup": false
            }
        },
        {
            "@odata.type": "#microsoft.graph.industryData.classGroupProvisioningFlow",
            "id": "6207e7d7-5eba-4ddc-e607-08dc4ac77409",
            "createdDateTime": "2024-03-25T22:29:16.1177912Z",
            "lastModifiedDateTime": "2024-03-25T22:29:16.1177912Z",
            "readinessStatus": "disabled",
            "configuration": {
                "additionalAttributes": [
                    "courseTitle",
                    "courseCode",
                    "courseSubject",
                    "courseGradeLevel",
                    "courseExternalId",
                    "academicSessionTitle",
                    "academicSessionExternalId"
                ],
                "additionalOptions": {
                    "createTeam": true,
                    "writeDisplayNameOnCreateOnly": true
                },
                "enrollmentMappings": {
                    "ownerEnrollmentMappings": [
                        {
                            "code": "teacher"
                        },
                        {
                            "code": "proctor"
                        },
                        {
                            "code": "teacherAssistant"
                        },
                        {
                            "code": "paraprofessional"
                        },
                        {
                            "code": "physicalTherapist"
                        },
                        {
                            "code": "speechTherapist"
                        },
                        {
                            "code": "visionTherapist"
                        },
                        {
                            "code": "occupationalTherapist"
                        },
                        {
                            "code": "staff"
                        }
                    ],
                    "memberEnrollmentMappings": [
                        {
                            "code": "student"
                        },
                        {
                            "code": "substitute"
                        },
                        {
                            "code": "aide"
                        },
                        {
                            "code": "proctor"
                        },
                        {
                            "code": "teacherAssistant"
                        },
                        {
                            "code": "paraprofessional"
                        },
                        {
                            "code": "physicalTherapist"
                        },
                        {
                            "code": "speechTherapist"
                        },
                        {
                            "code": "visionTherapist"
                        },
                        {
                            "code": "occupationalTherapist"
                        },
                        {
                            "code": "staff"
                        }
                    ]
                }
            }
        },
        {
            "@odata.type": "#microsoft.graph.industryData.administrativeUnitProvisioningFlow",
            "id": "7b355e84-0af2-42fd-d392-08dc4ac68cf2",
            "createdDateTime": "2024-03-25T22:29:05.4272368Z",
            "lastModifiedDateTime": "2024-03-25T22:29:05.4272368Z",
            "readinessStatus": "disabled",
            "creationOptions": {
                "createBasedOnOrg": true,
                "createBasedOnOrgPlusRoleGroup": true
            }
        },
        {
            "@odata.type": "#microsoft.graph.industryData.userProvisioningFlow",
            "id": "dfeec276-d507-4008-d393-08dc4ac68cf2",
            "createdDateTime": "2024-03-25T22:29:10.0687495Z",
            "lastModifiedDateTime": "2024-03-25T22:29:10.0687495Z",
            "readinessStatus": "disabled",
            "createUnmatchedUsers": true,
            "managementOptions": {
                "additionalAttributes": [
                    "userGradeLevel"
                ],
                "additionalOptions": {
                    "markAllStudentsAsMinors": true,
                    "allowStudentContactAssociation": false,
                    "studentAgeGroup": "minor"
                }
            },
            "creationOptions": {
                "configurations": [
                    {
                        "licenseSkus": [
                            "world-class"
                        ],
                        "defaultPasswordSettings": {
                            "@odata.type": "#microsoft.graph.industryData.simplePasswordSettings",
                            "password": "***************"
                        },
                        "roleGroup@odata.context": "https://graph.microsoft.com/beta/$metadata#external/industryData/outboundProvisioningFlowSets('8c33d025-5e64-4550-2aa3-08dc4ac66fca')/provisioningFlows('dfeec276-d507-4008-d393-08dc4ac68cf2')/microsoft.graph.industryData.userProvisioningFlow/creationOptions/configurations/roleGroup/$entity",
                        "roleGroup": {
                            "id": "students",
                            "displayName": "Students",
                            "roles": [
                                {
                                    "code": "student"
                                }
                            ]
                        }
                    },
                    {
                        "licenseSkus": [
                            "Strategist"
                        ],
                        "defaultPasswordSettings": {
                            "@odata.type": "#microsoft.graph.industryData.simplePasswordSettings",
                            "password": "***************"
                        },
                        "roleGroup@odata.context": "https://graph.microsoft.com/beta/$metadata#external/industryData/outboundProvisioningFlowSets('8c33d025-5e64-4550-2aa3-08dc4ac66fca')/provisioningFlows('dfeec276-d507-4008-d393-08dc4ac68cf2')/microsoft.graph.industryData.userProvisioningFlow/creationOptions/configurations/roleGroup/$entity",
                        "roleGroup": {
                            "id": "staff",
                            "displayName": "Staff",
                            "roles": [
                                {
                                    "code": "adjunct"
                                },
                                {
                                    "code": "administrator"
                                },
                                {
                                    "code": "advisor"
                                },
                                {
                                    "code": "affiliate"
                                },
                                {
                                    "code": "aide"
                                },
                                {
                                    "code": "alumni"
                                },
                                {
                                    "code": "assistant"
                                },
                                {
                                    "code": "chair"
                                },
                                {
                                    "code": "coach"
                                },
                                {
                                    "code": "faculty"
                                },
                                {
                                    "code": "instructor"
                                },
                                {
                                    "code": "itAdmin"
                                },
                                {
                                    "code": "lecturer"
                                },
                                {
                                    "code": "nurse"
                                },
                                {
                                    "code": "occupationalTherapist"
                                },
                                {
                                    "code": "officeStaff"
                                },
                                {
                                    "code": "paraprofessional"
                                },
                                {
                                    "code": "physicalTherapist"
                                },
                                {
                                    "code": "principal"
                                },
                                {
                                    "code": "proctor"
                                },
                                {
                                    "code": "professor"
                                },
                                {
                                    "code": "researcher"
                                },
                                {
                                    "code": "specialServices"
                                },
                                {
                                    "code": "speechTherapist"
                                },
                                {
                                    "code": "staff"
                                },
                                {
                                    "code": "substitute"
                                },
                                {
                                    "code": "teacher"
                                },
                                {
                                    "code": "teacherAssistant"
                                },
                                {
                                    "code": "visionTherapist"
                                }
                            ]
                        }
                    }
                ]
            }
        }
    ]
}
```