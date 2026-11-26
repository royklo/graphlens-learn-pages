---
ms.date: 2024-04-05T00:00:00.0000000Z
updated_at: 2024-12-06T03:14:00.0000000Z
git_commit_id: caeacc8056b7fbd6dcd23ae52269497e7d70ef02
---

# Update onPremisesPublishingProfile - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Update the properties of an [onPremisesPublishingProfile](resources/onpremisespublishingprofile) object.

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | Directory.ReadWrite.All | Not available. |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | Not supported. | Not supported. |

## HTTP request

```http
PATCH /onPremisesPublishingProfiles/{profile-id}/hybridAgentUpdaterConfiguration
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply the values for relevant fields to update. Existing properties that are not included in the request body will maintain their previous values or be recalculated based on changes to other property values. For best performance, don't include existing values that haven't changed.

| Property | Type | Description |
| --- | --- | --- |
| hybridAgentUpdaterConfiguration | hybridAgentUpdaterConfiguration | Represents [hybridAgentUpdaterConfiguration](resources/hybridagentupdaterconfiguration). |

## Response

If successful, this method returns a `204 No Content` response code.

## Examples

### Example 1: Update updateWindow in the hybridAgentUpdaterConfiguration

The following example updates the **updateWindow** in the **hybridAgentUpdaterConfiguration**.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/onPremisesPublishingProfiles/provisioning/hybridAgentUpdaterConfiguration
Content-Type: application/json

{
   "updateWindow" :
{
      "updateWindowStartTime" : "0:00:00",
      "updateWindowEndTime" : "23:59:00"
  }
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 2: Update deferUpdate in the hybridAgentUpdaterConfiguration

The following example updates **deferUpdate** in the **hybridAgentUpdaterConfiguration**.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/onPremisesPublishingProfiles/provisioning/hybridAgentUpdaterConfiguration
Content-Type: application/json

{
    "deferUpdate" : "2018-08-20T12:00"
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```

### Example 3: Update allowUpdateConfigurationOverride in the hybridAgentUpdaterConfiguration

The following example updates **allowUpdateConfigurationOverride** in the **hybridAgentUpdaterConfiguration**.

#### Request

The following example shows a request.

# [HTTP](#tab/http)
```http
PATCH https://graph.microsoft.com/beta/onPremisesPublishingProfiles/provisioning/hybridAgentUpdaterConfiguration
Content-Type: application/json

{
    "allowUpdateConfigurationOverride" : false
}
```

---

#### Response

```http
HTTP/1.1 204 No Content
```