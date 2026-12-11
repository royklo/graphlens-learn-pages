---
updated_at: 2026-12-11T00:38:00.0000000Z
---

# List subscriptions - Microsoft Graph beta

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Retrieve a list of webhook subscriptions.

The content of the response depends on the context in which the app is calling; for details, see the scenarios in the Permissions section.

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

Depending on the resource and the permission type (delegated or application) requested, the permission specified in the following table is the least privileged required to call this API. To learn more, including [taking caution](/en-us/graph/auth/auth-concepts#best-practices-for-requesting-permissions) before choosing more privileged permissions, search for the following permissions in [Permissions](/en-us/graph/permissions-reference).

Note

Some resources support change notifications in multiple scenarios, each of which may require different permissions. In those cases, use the resource path to differentiate the scenarios.

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| [aiInsights](/en-us/microsoft-365/copilot/extensibility/api/ai-services/meeting-insights/resources/callaiinsight)`/copilot/users/{userId}/onlineMeetings/getAllAiInsights` Copilot AI insights from meetings that a particular user is part of. | OnlineMeetingAiInsight.Read.All | Not supported. | OnlineMeetingAiInsight.Read.All |
| [aiInsights](/en-us/microsoft-365/copilot/extensibility/api/ai-services/meeting-insights/resources/callaiinsight)`/copilot/users/{userId}/onlineMeetings/{onlineMeetingId}/aiInsights` Copilot AI insights for a particular meeting. | OnlineMeetingAiInsight.Read.All | Not supported. | OnlineMeetingAiInsight.Read.All |
| [aiInteraction](/en-us/microsoft-365-copilot/extensibility/api/ai-services/interaction-export/resources/aiinteraction)`copilot/users/{userId}/interactionHistory/getAllEnterpriseInteractions` Copilot AI interactions that a particular user is part of. | AiEnterpriseInteraction.Read | Not supported. | AiEnterpriseInteraction.Read.All, AiEnterpriseInteraction.Read.User |
| [aiInteraction](/en-us/microsoft-365-copilot/extensibility/api/ai-services/interaction-export/resources/aiinteraction)`copilot/interactionHistory/getAllEnterpriseInteractions` Copilot AI interactions in an organization. | Not supported. | Not supported. | AiEnterpriseInteraction.Read.All |
| [approvalItems](resources/approvalitem) | Not supported. | Not supported. | ApprovalSolution.ReadWrite.All |
| [callRecord](resources/callrecords-callrecord) | Not supported. | Not supported. | CallRecords.Read.All |
| [callRecording](resources/callrecording)`communications/onlineMeetings/getAllRecordings` Any recording becomes available in the tenant. | Not supported. | Not supported. | OnlineMeetingRecording.Read.All |
| [callRecording](resources/callrecording)`communications/onlineMeetings/{onlineMeetingId}/recordings` Any recording becomes available for a specific meeting. | OnlineMeetingRecording.Read.All | Not supported. | OnlineMeetingRecording.Read.All |
| [callRecording](resources/callrecording)`users/{userId}/onlineMeetings/getAllRecordings` A call recording that becomes available in a meeting organized by a specific user. | OnlineMeetingRecording.Read.All | Not supported. | OnlineMeetingRecording.Read.All |
| [callRecording](resources/callrecording)`appCatalogs/teamsApps/{id}/installedToOnlineMeetings/getAllRecordings` A call recording that becomes available in a meeting where a particular Teams app is installed. | Not supported. | Not supported. | OnlineMeetingRecording.Read.All, OnlineMeetingRecording.Read.Chat |
| [callTranscript](resources/calltranscript)`communications/onlineMeetings/getAllTranscripts` Any transcript becomes available in the tenant. | Not supported. | Not supported. | OnlineMeetingTranscript.Read.All |
| [callTranscript](resources/calltranscript)`communications/onlineMeetings/{onlineMeetingId}/transcripts` Any transcript becomes available for a specific meeting. | OnlineMeetingTranscript.Read.All | Not supported. | OnlineMeetingTranscript.Read.All |
| [callTranscript](resources/calltranscript)`users/{userId}/onlineMeetings/getAllTranscripts` A call transcript that becomes available in a meeting organized by a specific user. | OnlineMeetingTranscript.Read.All | Not supported. | OnlineMeetingTranscript.Read.All |
| [callTranscript](resources/calltranscript)`appCatalogs/teamsApps/{id}/installedToOnlineMeetings/getAllTranscripts` A call transcript that becomes available in a meeting where a particular Teams app is installed. | Not supported. | Not supported. | OnlineMeetingTranscript.Read.All, OnlineMeetingTranscript.Read.Chat |
| [channel](resources/channel)`/teams/getAllChannels` All channels in an organization. | Not supported. | Not supported. | Channel.ReadBasic.All, ChannelSettings.Read.All |
| [channel](resources/channel)`/teams/{id}/channels` All channels in a particular team in an organization. | Channel.ReadBasic.All, ChannelSettings.Read.All, Subscription.Read.All | Not supported. | Channel.ReadBasic.All, ChannelSettings.Read.All |
| [chat](resources/chat)`/chats`All chats in an organization. | Not supported. | Not supported. | Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [chat](resources/chat)`/chats/{id}` A particular chat. | Chat.ReadBasic, Chat.Read, Chat.ReadWrite, Subscription.Read.All | Not supported. | ChatSettings.Read.Chat, ChatSettings.ReadWrite.Chat, Chat.Manage.Chat, Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [chat](resources/chat)`/appCatalogs/teamsApps/{id}/installedToChats`All chats in an organization where a particular Teams app is installed. | Not supported. | Not supported. | Chat.ReadBasic.WhereInstalled, Chat.Read.WhereInstalled, Chat.ReadWrite.WhereInstalled |
| [chat](resources/chat)`/users/{id}/chats` All chats that a particular user is part of. | Chat.ReadBasic, Chat.Read, Chat.ReadWrite | Not supported. | Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [chatMessage](resources/chatmessage)`/teams/{id}/channels/{id}/messages` All messages and replies in a particular channel. | ChannelMessage.Read.All, Group.Read.All, Group.ReadWrite.All, Subscription.Read.All | Not supported. | ChannelMessage.Read.Group, ChannelMessage.Read.All |
| [chatMessage](resources/chatmessage)`/teams/getAllMessages`All channel messages in organization. | Not supported. | Not supported. | ChannelMessage.Read.All |
| [chatMessage](resources/chatmessage)`/chats/{id}/messages` All messages in a chat. | Chat.Read, Chat.ReadWrite, Subscription.Read.All | Not supported. | Chat.Read.All |
| [chatMessage](resources/chatmessage)`/chats/getAllMessages` All chat messages in an organization. | Not supported. | Not supported. | Chat.Read.All |
| [chatMessage](resources/chatmessage)`/users/{id}/chats/getAllMessages`Chat messages for all chats a particular user is part of. | Chat.Read, Chat.ReadWrite, Subscription.Read.All | Not supported. | Chat.Read.All, Chat.ReadWrite.All |
| [chatMessage](resources/chatmessage)`/appCatalogs/teamsApps/{id}/installedToChats/getAllMessages`Chat messages for all chats in an organization where a particular Teams app is installed. | Not supported. | Not supported. | Chat.Read.WhereInstalled, Chat.ReadWrite.WhereInstalled |
| [contact](resources/contact) | Contacts.Read, Subscription.Read.All | Contacts.Read, Subscription.Read.All | Contacts.Read |
| [conversationMember](resources/conversationmember)`/chats/getAllMembers` Members of all chats in an organization. | Not supported. | Not supported. | ChatMember.Read.All, ChatMember.ReadWrite.All, Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [conversationMember](resources/conversationmember)`/chats/{id}/members` Members of a particular chat. | ChatMember.Read, ChatMember.ReadWrite, Chat.ReadBasic, Chat.Read, Chat.ReadWrite, Subscription.Read.All | Not supported. | ChatMember.Read.Chat, Chat.Manage.Chat, ChatMember.Read.All, ChatMember.ReadWrite.All, Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [conversationMember](resources/conversationmember)`appCatalogs/teamsApps/{id}/installedToChats/getAllMembers`Chat members for all chats in an organization where a particular Teams app is installed. | Not supported. | Not supported. | ChatMember.Read.WhereInstalled, ChatMember.ReadWrite.WhereInstalled, Chat.ReadBasic.WhereInstalled, Chat.Read.WhereInstalled, Chat.ReadWrite.WhereInstalled |
| [conversationMember](resources/conversationmember)`/teams/getAllMembers` Members in all teams in an organization. | Not supported. | Not supported. | TeamMember.Read.All, TeamMember.ReadWrite.All |
| [conversationMember](resources/conversationmember)`/teams/{id}/members` Members in a particular team. | TeamMember.Read.All, Subscription.Read.All | Not supported. | TeamMember.Read.All |
| [conversationMember](resources/conversationmember)`/teams/{id}/channels/getAllMembers` Members in all private channels of a particular team. | Not supported. | Not supported. | ChannelMember.Read.All |
| [conversationMember](resources/conversationmember)`/teams/getAllChannels/getAllMembers` | Not supported. | Not supported. | ChannelMember.Read.All |
| [driveItem](resources/driveitem)User's personal OneDrive. | Not supported. | Files.ReadWrite, Subscription.Read.All | Not supported. |
| [driveItem](resources/driveitem)OneDrive for work or school. | Files.ReadWrite.All, Subscription.Read.All | Not supported. | Files.ReadWrite.All |
| [event](resources/event) | Calendars.Read, Subscription.Read.All | Calendars.Read, Subscription.Read.All | Calendars.Read |
| [group](resources/group) | Group.Read.All, Subscription.Read.All | Not supported. | Group.Read.All |
| [group conversation](resources/conversation) | Group.Read.All, Subscription.Read.All | Not supported. | Not supported. |
| [Microsoft Entra Health monitoring alert](resources/healthmonitoring-alert)`/reports/healthmonitoring/alerts` | HealthMonitoringAlertConfig.Read.All | Not supported. | HealthMonitoringAlertConfig.Read.All |
| [list](resources/list) | Sites.ReadWrite.All, Subscription.Read.All | Not supported. | Sites.ReadWrite.All |
| [message](resources/message) | Mail.ReadBasic, Mail.Read, Subscription.Read.All | Mail.ReadBasic, Mail.Read, Subscription.Read.All | Mail.Read |
| [offerShiftRequest](resources/offershiftrequest)`/teams/{id}/schedule/offerShiftRequests`Changes to any offer shift request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [online meeting](resources/onlinemeeting) | Not supported. | Not supported. | OnlineMeetings.Read.All, OnlineMeetings.ReadWrite.All |
| [openShiftChangeRequest](resources/openshiftchangerequest)`/teams/{id}/schedule/openShiftChangeRequests`Changes to any open shift request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [presence](resources/presence) | Presence.Read.All, Subscription.Read.All | Not supported. | Not supported. |
| [printer](resources/printer) | Not supported. | Not supported. | Printer.Read.All, Printer.ReadWrite.All |
| [printTaskDefinition](resources/printtaskdefinition) | Not supported. | Not supported. | PrintTaskDefinition.ReadWrite.All |
| [pullPrintPrinter](resources/pullprintprinter) | Not supported. | Not supported. | PullPrintPrinter.Read.All |
| [security alert](resources/alert) | SecurityEvents.ReadWrite.All, Subscription.Read.All | Not supported. | SecurityEvents.ReadWrite.All |
| [shift](resources/shift)`/teams/{id}/schedule/shifts`Changes to any shift in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [swapShiftsChangeRequest](resources/swapshiftschangerequest)`/teams/{id}/schedule/swapShiftsChangeRequests`Changes to any swap shift request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [team](resources/team)`/teams`All teams in an organization. | Not supported. | Not supported. | Team.ReadBasic.All, TeamSettings.Read.All |
| [team](resources/team)`/teams/{id}`A particular team. | Team.ReadBasic.All, TeamSettings.Read.All, Subscription.Read.All | Not supported. | Team.ReadBasic.All, TeamSettings.Read.All |
| [timeOffRequest](resources/timeoffrequest)`/teams/{id}/schedule/timeOffRequests`Changes to any time off request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [todoTask](resources/todotask) | Tasks.ReadWrite, Subscription.Read.All | Tasks.ReadWrite, Subscription.Read.All | Not supported. |
| [user](resources/user) | User.Read.All, Subscription.Read.All | User.Read.All | User.Read.All |
| [baseTask](resources/basetask) (deprecated) | Tasks.ReadWrite, Subscription.Read.All | Tasks.ReadWrite, Subscription.Read.All | Not supported. |

Note

The following permissions use [resource-specific consent](/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent):

- OnlineMeetingRecording.Read.Chat
- OnlineMeetingTranscript.Read.Chat
- ChatSettings.Read.Chat
- ChatSettings.ReadWrite.Chat
- Chat.Manage.Chat
- ChannelMessage.Read.Group
- ChatMember.Read.Chat
- AiEnterpriseInteraction.Read.User

Response results are based on the context of the calling app. The following sections describe the common scenarios.

### aiInsights

Subscriptions on Copilot AI insights require a valid Copilot license that includes the following Copilot service plan:

- **Microsoft 365 Copilot Chat**: 3f30311c-6b1e-48a4-ab79-725b469da960

### aiInteraction

Subscriptions on Copilot AI interactions require a valid Copilot license that includes the following Copilot service plan:

- **Microsoft 365 Copilot Chat**: 3f30311c-6b1e-48a4-ab79-725b469da960

For subscriptions that target Copilot AI interactions that a particular user is part of, the user in the resource path must have the previous service plans assigned to them in a valid state.

For subscriptions that target Copilot AI interactions for the entire tenant, the tenant must have valid licenses provisioned that include all previous Copilot service plans.

### Basic scenarios

Most commonly, an application wants to retrieve subscriptions that it originally created for the currently signed-in user or all users in the directory (work/school accounts). These scenarios don't require any special permissions beyond the ones the app used originally to create its subscriptions.

| Context of the calling app | Response contains |
| --- | --- |
| App is calling on behalf of the signed-in user (delegated permission). -and-App has the original permission required to [create the subscription](subscription-post-subscriptions).**Note:** This scenario applies to both personal Microsoft accounts and work/school accounts. | Subscriptions created by **the app** for the signed-in user only. |
| App is calling on behalf of itself (application permission).-and-App has the original permission required to [create the subscription](subscription-post-subscriptions).Note: This scenario only applies to work/school accounts. | Subscriptions created by **the app** for itself or any user in the directory. |

### Advanced scenarios

In some cases, an app wants to retrieve subscriptions created by other apps. For example, a user wants to see all subscriptions created by any app on their behalf. Or, a Global Administrator who wants to see all subscriptions from all apps in their directory. For such scenarios, a delegated permission Subscription.Read.All is required.

| Context of the calling app | Response contains |
| --- | --- |
| App is calling on behalf of the signed-in user (delegated permission). *The user is a non-admin*. -and-App has the permission Subscription.Read.AllNote: This scenario applies to both personal Microsoft accounts and work/school accounts. | Subscriptions created by **any app** for the signed-in user only. |
| App is calling on behalf of the signed-in user (delegated permission). *The user is a Global Administrator*.-and-App has the permission Subscription.Read.AllNote: This scenario only applies to work/school accounts. | Subscriptions created by **any app** for **any user** in the directory. |

## HTTP request

```http
GET /subscriptions
```

## Optional query parameters

This method doesn't support the [OData query parameters](/en-us/graph/query-parameters) to help customize the response.

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

Don't supply a request body for this method.

## Response

If successful, this method returns a `200 OK` response code and a list of [subscription](resources/subscription) objects in the response body.

## Example

### Request

# [HTTP](#tab/http)
```msgraph
GET https://graph.microsoft.com/beta/subscriptions
```

---

### Response

The following example shows the response.

> 
> **Note:** The response shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/beta/$metadata#subscriptions",
  "value": [
    {
      "id": "0fc0d6db-0073-42e5-a186-853da75fb308",
      "resource": "Users",
      "applicationId": "24d3b144-21ae-4080-943f-7067b395b913",
      "changeType": "updated,deleted",
      "clientState": null,
      "notificationUrl": "https://webhookappexample.azurewebsites.net/api/notifications",
      "lifecycleNotificationUrl":"https://webhook.azurewebsites.net/api/send/lifecycleNotifications",
      "expirationDateTime": "2018-03-12T05:00:00Z",
      "creatorId": "8ee44408-0679-472c-bc2a-692812af3437",
      "latestSupportedTlsVersion": "v1_2",
      "encryptionCertificate": "",
      "encryptionCertificateId": "",
      "includeResourceData": false,
      "notificationContentType": "application/json"
    }
  ]
}
```

> 
> **Note:** the `clientState` property value is not returned for security purposes.

When a request returns multiple pages of data, the response includes an `@odata.nextLink` property to help you manage the results. To learn more, see [Paging Microsoft Graph data in your app](/en-us/graph/paging).

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/subscription-list?view=graph-rest-1.0&accept=text/markdown)
