---
ms.date: 2024-08-01T00:00:00.0000000Z
updated_at: 2026-01-12T22:37:00.0000000Z
git_commit_id: 3602cccfe6ab9ccaac221c8aa925b3134d055f6b
---

# Update iosVppEBookAssignment - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

> 
> **Important:** Microsoft supports Intune /beta APIs, but they are subject to more frequent change. Microsoft recommends using version v1.0 when possible. Check an API's availability in version v1.0 using the Version selector.

> 
> **Note:** The Microsoft Graph API for Intune requires an [active Intune license](https://go.microsoft.com/fwlink/?linkid=839381) for the tenant.

Update the properties of a [iosVppEBookAssignment](resources/intune-books-iosvppebookassignment) object.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

One of the following permissions is required to call this API. To learn more, including how to choose permissions, see [Permissions](/en-us/graph/permissions-reference).

| Permission type | Permissions (from least to most privileged) |
| --- | --- |
| Delegated (work or school account) | DeviceManagementApps.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. |
| Application | DeviceManagementApps.ReadWrite.All |

## HTTP Request

```http
PATCH /deviceAppManagement/managedEBooks/{managedEBookId}/assignments/{managedEBookAssignmentId}
```

## Request headers

| Header | Value |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Accept | application/json |

## Request body

In the request body, supply a JSON representation for the [iosVppEBookAssignment](resources/intune-books-iosvppebookassignment) object.

The following table shows the properties that are required when you create the [iosVppEBookAssignment](resources/intune-books-iosvppebookassignment).

| Property | Type | Description |
| --- | --- | --- |
| id | String | Key of the entity. Inherited from [managedEBookAssignment](resources/intune-books-managedebookassignment) |
| target | [deviceAndAppManagementAssignmentTarget](resources/intune-shared-deviceandappmanagementassignmenttarget) | The assignment target for eBook. Inherited from [managedEBookAssignment](resources/intune-books-managedebookassignment) |
| installIntent | [installIntent](resources/intune-shared-installintent) | The install intent for eBook. Inherited from [managedEBookAssignment](resources/intune-books-managedebookassignment). Possible values are: `available`, `required`, `uninstall`, `availableWithoutEnrollment`. |

## Response

If successful, this method returns a `200 OK` response code and an updated [iosVppEBookAssignment](resources/intune-books-iosvppebookassignment) object in the response body.

## Example

### Request

Here is an example of the request.

```http
PATCH https://graph.microsoft.com/beta/deviceAppManagement/managedEBooks/{managedEBookId}/assignments/{managedEBookAssignmentId}
Content-type: application/json
Content-length: 360

{
  "@odata.type": "#microsoft.graph.iosVppEBookAssignment",
  "target": {
    "@odata.type": "microsoft.graph.deviceAndAppManagementAssignmentTarget",
    "deviceAndAppManagementAssignmentFilterId": "Device And App Management Assignment Filter Id value",
    "deviceAndAppManagementAssignmentFilterType": "include"
  },
  "installIntent": "required"
}
```

### Response

Here is an example of the response. Note: The response object shown here may be truncated for brevity. All of the properties will be returned from an actual call.

```http
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 409

{
  "@odata.type": "#microsoft.graph.iosVppEBookAssignment",
  "id": "48f05789-5789-48f0-8957-f0488957f048",
  "target": {
    "@odata.type": "microsoft.graph.deviceAndAppManagementAssignmentTarget",
    "deviceAndAppManagementAssignmentFilterId": "Device And App Management Assignment Filter Id value",
    "deviceAndAppManagementAssignmentFilterType": "include"
  },
  "installIntent": "required"
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/intune-books-iosvppebookassignment-update?view=graph-rest-1.0&accept=text/markdown)
