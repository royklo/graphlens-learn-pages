---
updated_at: 2026-12-19T00:36:00.0000000Z
---

# Create subscription - Microsoft Graph v1.0

Namespace: microsoft.graph

Subscribes a listener application to receive change notifications when the requested type of changes occur to the specified resource in Microsoft Graph.

To identify the resources for which you can create subscriptions and the limitations on subscriptions, see [Set up notifications for changes in resource data: Supported resources](/en-us/graph/change-notifications-overview#supported-resources).

Some resources support rich notifications, that is, notifications that include resource data. For more information about these resources, see [Set up change notifications that include resource data: Supported resources](/en-us/graph/change-notifications-with-resource-data#supported-resources).

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ✅ |

## Permissions

To create a subscription, your app must have read permissions for the resource. For example, to get change notifications for messages, your app needs the `Mail.Read` permission.

Depending on the resource and the permission type (delegated or application) requested, the permission specified in the following table is the least privileged required to call this API. To learn more, including [taking caution](/en-us/graph/auth/auth-concepts#best-practices-for-requesting-permissions) before choosing the permissions, search for the following permissions in [Permissions](/en-us/graph/permissions-reference).

| Supported resource | Delegated (work or school account) | Delegated (personal Microsoft account) | Application |
| --- | --- | --- | --- |
| [aiInsights](/en-us/microsoft-365/copilot/extensibility/api/ai-services/meeting-insights/resources/callaiinsight)`/copilot/users/{userId}/onlineMeetings/getAllAiInsights` Copilot AI insights from meetings that a particular user is part of. | OnlineMeetingAiInsight.Read.All | Not supported. | OnlineMeetingAiInsight.Read.All |
| [aiInsights](/en-us/microsoft-365/copilot/extensibility/api/ai-services/meeting-insights/resources/callaiinsight)`/copilot/users/{userId}/onlineMeetings/{onlineMeetingId}/aiInsights` Copilot AI insights for a particular meeting. | OnlineMeetingAiInsight.Read.All | Not supported. | OnlineMeetingAiInsight.Read.All |
| [aiInteraction](/en-us/microsoft-365-copilot/extensibility/api/ai-services/interaction-export/resources/aiinteraction)`copilot/users/{userId}/interactionHistory/getAllEnterpriseInteractions` Copilot AI interactions that a particular user is part of. | AiEnterpriseInteraction.Read | Not supported. | AiEnterpriseInteraction.Read.All, AiEnterpriseInteraction.Read.User |
| [aiInteraction](/en-us/microsoft-365-copilot/extensibility/api/ai-services/interaction-export/resources/aiinteraction)`copilot/interactionHistory/getAllEnterpriseInteractions` Copilot AI interactions in an organization. | Not supported. | Not supported. | AiEnterpriseInteraction.Read.All |
| [callRecord](resources/callrecords-callrecord) (/communications/callRecords) | Not supported | Not supported | CallRecords.Read.All |
| [callRecording](resources/callrecording)`communications/onlineMeetings/getAllRecordings` All recordings in an organization. | Not supported. | Not supported. | OnlineMeetingRecording.Read.All |
| [callRecording](resources/callrecording)`communications/onlineMeetings/{onlineMeetingId}/recordings` All recordings for a specific meeting. | OnlineMeetingRecording.Read.All | Not supported. | OnlineMeetingRecording.Read.All |
| [callRecording](resources/callrecording)`users/{userId}/onlineMeetings/getAllRecordings` A call recording that becomes available in a meeting organized by a specific user. | OnlineMeetingRecording.Read.All | Not supported. | OnlineMeetingRecording.Read.All |
| [callTranscript](resources/calltranscript)`communications/onlineMeetings/getAllTranscripts` All transcripts in an organization. | Not supported. | Not supported. | OnlineMeetingTranscript.Read.All |
| [callTranscript](resources/calltranscript)`communications/onlineMeetings/{onlineMeetingId}/transcripts` All transcripts for a specific meeting. | OnlineMeetingTranscript.Read.All | Not supported. | OnlineMeetingTranscript.Read.All |
| [callTranscript](resources/calltranscript)`users/{userId}/onlineMeetings/getAllTranscripts` A call transcript that becomes available in a meeting organized by a specific user. | OnlineMeetingTranscript.Read.All | Not supported. | OnlineMeetingTranscript.Read.All |
| [channel](resources/channel) (/teams/getAllChannels – all channels in an organization) | Not supported | Not supported | Channel.ReadBasic.All, ChannelSettings.Read.All |
| [channel](resources/channel) (/teams/{id}/channels) | Channel.ReadBasic.All, ChannelSettings.Read.All | Not supported | Channel.ReadBasic.All, ChannelSettings.Read.All |
| [chat](resources/chat) (/chats – all chats in an organization) | Not supported | Not supported | Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [chat](resources/chat) (/chats/{id}) | Chat.ReadBasic, Chat.Read, Chat.ReadWrite | Not supported | ChatSettings.Read.Chat\*, ChatSettings.ReadWrite.Chat\*, Chat.Manage.Chat\*, Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [chat](resources/chat)/appCatalogs/teamsApps/{id}/installedToChats All chats in an organization where a particular Teams app is installed. | Not supported | Not supported | Chat.ReadBasic.WhereInstalled, Chat.Read.WhereInstalled, Chat.ReadWrite.WhereInstalled |
| [chat](resources/chat)`/users/{id}/chats` All chats that a particular user is part of. | Chat.ReadBasic, Chat.Read, Chat.ReadWrite | Not supported. | Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [chatMessage](resources/chatmessage) (/teams/{id}/channels/{id}/messages) | ChannelMessage.Read.All | Not supported | ChannelMessage.Read.Group\*, ChannelMessage.Read.All |
| [chatMessage](resources/chatmessage) (/teams/getAllMessages -- all channel messages in organization) | Not supported | Not supported | ChannelMessage.Read.All |
| [chatMessage](resources/chatmessage) (/chats/{id}/messages) | Chat.Read, Chat.ReadWrite | Not supported | Chat.Read.All |
| [chatMessage](resources/chatmessage) (/chats/getAllMessages -- all chat messages in organization) | Not supported | Not supported | Chat.Read.All |
| [chatMessage](resources/chatmessage) (/users/{id}/chats/getAllMessages -- chat messages for all chats a particular user is part of) | Chat.Read, Chat.ReadWrite | Not supported | Chat.Read.All, Chat.ReadWrite.All |
| [chatMessage](resources/chatmessage)/appCatalogs/teamsApps/{id}/installedToChats/getAllMessages Chat messages for all chats in an organization where a particular Teams app is installed. | Not supported | Not supported | Chat.Read.WhereInstalled, Chat.ReadWrite.WhereInstalled |
| [contact](resources/contact) | Contacts.Read | Contacts.Read | Contacts.Read |
| [conversationMember](resources/conversationmember) (/chats/getAllMembers) | Not supported | Not supported | ChatMember.Read.All, ChatMember.ReadWrite.All, Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [conversationMember](resources/conversationmember) (/chats/{id}/members) | ChatMember.Read, ChatMember.ReadWrite, Chat.ReadBasic, Chat.Read, Chat.ReadWrite | Not supported | ChatMember.Read.Chat\*, Chat.Manage.Chat\*, ChatMember.Read.All, ChatMember.ReadWrite.All, Chat.ReadBasic.All, Chat.Read.All, Chat.ReadWrite.All |
| [conversationMember](resources/conversationmember)/appCatalogs/teamsApps/{id}/installedToChats/getAllMembers Chat members for all chats in an organization where a particular Teams app is installed. | Not supported. | Not supported. | ChatMember.Read.WhereInstalled, ChatMember.ReadWrite.WhereInstalled, Chat.ReadBasic.WhereInstalled, Chat.Read.WhereInstalled, Chat.ReadWrite.WhereInstalled |
| [conversationMember](resources/conversationmember) (/teams/{id}/members) | TeamMember.Read.All | Not supported | TeamMember.Read.All |
| [conversationMember](resources/conversationmember) (/teams/{id}/channels/getAllMembers) | Not supported | Not supported | ChannelMember.Read.All |
| [driveItem](resources/driveitem) (user's personal OneDrive) | Not supported | Files.Read | Not supported |
| [driveItem](resources/driveitem) (OneDrive for Business) | Files.Read.All | Not supported | Files.Read.All |
| [event](resources/event) | Calendars.Read | Calendars.Read | Calendars.Read |
| [group](resources/group) | Group.Read.All | Not supported | Group.Read.All |
| [group conversation](resources/conversation) | Group.Read.All | Not supported | Not supported |
| [list](resources/list) | Sites.Read.All | Not supported | Sites.Read.All |
| [message](resources/message) | Mail.ReadBasic, Mail.Read | Mail.ReadBasic, Mail.Read | Mail.Read |
| [offerShiftRequest](resources/offershiftrequest)(/teams/{id}/schedule/offerShiftRequests)Changes to any offer shift request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [openShiftChangeRequest](resources/openshiftchangerequest)(/teams/{id}/schedule/openShiftChangeRequests)Changes to any open shift request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [presence](resources/presence) | Presence.Read.All | Not supported | Not supported |
| [printer](resources/printer) | Not supported | Not supported | Printer.Read.All, Printer.ReadWrite.All |
| [printTaskDefinition](resources/printtaskdefinition) | Not supported | Not supported | PrintTaskDefinition.ReadWrite.All |
| [pullPrintPrinter](resources/pullprintprinter) | Not supported | Not supported | PullPrintPrinter.Read.All |
| [security alert](resources/alert) | SecurityEvents.ReadWrite.All | Not supported | SecurityEvents.ReadWrite.All |
| [shift](resources/shift)(/teams/{id}/schedule/shifts)Changes to any shift in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [swapShiftsChangeRequest](resources/swapshiftschangerequest)(/teams/{id}/schedule/swapShiftsChangeRequests) Changes to any swap shift request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [team](resources/team) (/teams – all teams in an organization) | Not supported | Not supported | Team.ReadBasic.All, TeamSettings.Read.All |
| [team](resources/team) (/teams/{id}) | Team.ReadBasic.All, TeamSettings.Read.All | Not supported | Team.ReadBasic.All, TeamSettings.Read.All |
| [timeOffRequest](resources/timeoffrequest)(/teams/{id}/schedule/timeOffRequests)Changes to any time off request in a team. | Schedule.Read.All, Schedule.ReadWrite.All | Not supported. | Schedule.Read.All, Schedule.ReadWrite.All |
| [todoTask](resources/todotask) | Tasks.ReadWrite | Tasks.ReadWrite | Tasks.ReadWrite.All |
| [user](resources/user) | User.Read.All | User.Read.All | User.Read.All |
| [virtualEventWebinar](resources/virtualeventwebinar) | VirtualEvent.Read | Not supported. | VirtualEvent.Read.All |
| [virtualEventTownhall](resources/virtualeventtownhall) | VirtualEvent.Read | Not supported. | VirtualEvent.Read.All |

We recommend that you use the permissions as documented in the previous table. Due to security restrictions, Microsoft Graph subscriptions don't support write access permissions when only read access permissions are needed.

> 
> **Note**: Permissions marked with \* use [resource-specific consent](/en-us/microsoftteams/platform/graph-api/rsc/resource-specific-consent).

### chatMessage

**chatMessage** subscriptions can be specified to include resource data (**includeResourceData** set to `true`). In that case, encryption is required and the subscription creation fails if an **encryptionCertificate** isn't specified for such subscriptions.

Use the `Prefer: include-unknown-enum-members` request header to get the following values in **chatMessage** **messageType**[evolvable enum](/en-us/graph/best-practices-concept#handling-future-members-in-evolvable-enumerations): `systemEventMessage` for `/teams/{id}/channels/{id}/messages` and `/chats/{id}/messages` resource.

### conversationMember

**conversationMember** subscriptions can be specified to include resource data (**includeResourceData** set to `true`). In that case, encryption is required and the subscription creation fails if an **encryptionCertificate** isn't specified for such subscriptions.

### team, channel, and chat

**team**, **channel**, and **chat** subscriptions can be specified to include resource data (**includeResourceData** set to `true`). In that case, encryption is required and the subscription creation fails if an **encryptionCertificate** isn't specified for such subscriptions.

You can use the **notifyOnUserSpecificProperties** query string parameter when you subscribe to changes in a particular chat or at user level. When you set the query string parameter **notifyOnUserSpecificProperties** to `true` during subscription creation, two types of payloads are sent to the subscriber. One type contains user-specific properties, and the other is sent without them. For more information, see [Get change notifications for chats using Microsoft Graph](/en-us/graph/teams-changenotifications-chat).

### aiInsights

Subscriptions on Copilot AI insights require a valid Copilot license that includes the following Copilot service plan:

- **Microsoft 365 Copilot Chat**: 3f30311c-6b1e-48a4-ab79-725b469da960

### aiInteraction

Subscriptions on Copilot AI interactions require a valid Copilot license that includes the following Copilot service plan:

- **Microsoft 365 Copilot Chat**: 3f30311c-6b1e-48a4-ab79-725b469da960

For subscriptions that target Copilot AI interactions that a particular user is part of, the user in the resource path must have the previous service plans assigned to them in a valid state.

For subscriptions that target Copilot AI interactions for the entire tenant, the tenant must have valid licenses provisioned that include all previous Copilot service plans.

### driveItem

Additional limitations apply for subscriptions on OneDrive items. The limitations apply to creating as well as managing (getting, updating, and deleting) subscriptions.

On a personal OneDrive, you can subscribe to the root folder or any subfolder in that drive. On OneDrive for Business, you can subscribe to only the root folder. Change notifications are sent for the requested types of changes on the subscribed folder, or any file, folder, or other **driveItem** instances in its hierarchy. You can't subscribe to **drive** or **driveItem** instances that aren't folders, such as individual files.

OneDrive for Business and SharePoint support sending your application notifications of security events that occur on a **driveItem**. To subscribe to these events, add the `prefer:includesecuritywebhooks` header to your request to create a subscription. After the subscription is created, you will receive notifications when the permissions on an item change. This header is applicable to SharePoint and OneDrive for Business but not consumer OneDrive accounts.

### contact, event, and message

You can subscribe to changes in Outlook **contact**, **event**, or **message** resources.

Creating and managing (getting, updating, and deleting) a subscription requires a read scope to the resource. For example, to get change notifications on messages, your app needs the Mail.Read permission. Outlook change notifications support delegated and application permission scopes. Note the following limitations:

- Delegated permission supports subscribing to items in folders in only the signed-in user's mailbox. For example, you can't use the delegated permission Calendars.Read to subscribe to events in another user’s mailbox.
- To subscribe to change notifications of Outlook contacts, events, or messages in *shared or delegated* folders:

    - Use the corresponding application permission to subscribe to changes of items in a folder or mailbox of *any* user in the tenant.
    - Don't use the Outlook sharing permissions (Contacts.Read.Shared, Calendars.Read.Shared, Mail.Read.Shared, and their read/write counterparts), as they do **not** support subscribing to change notifications on items in shared or delegated folders.

### presence

Subscriptions on **presence** require any resource data included in a change notification to be encrypted. Always specify the **encryptionCertificate** parameter when [creating a subscription](/en-us/graph/change-notifications-with-resource-data#creating-a-subscription) to avoid failure. See more information about [setting up change notifications to include resource data](/en-us/graph/change-notifications-with-resource-data).

### virtualEventWebinar and virtualEventTownhall

Subscriptions on virtual events support only basic notifications and are limited to a few entities of a virtual event. For more information about the supported subscription types, see [Get change notifications for Microsoft Teams virtual event updates](/en-us/graph/changenotifications-for-virtualevent).

## HTTP request

```http
POST /subscriptions
```

## Request headers

| Name | Type | Description |
| --- | --- | --- |
| Authorization | string | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |

## Request body

In the request body, supply a JSON representation of [subscription](resources/subscription) object.

## Response

If successful, this method returns `201 Created` response code and a [subscription](resources/subscription) object in the response body. For details about how errors are returned, see [Error responses](/en-us/graph/errors).

## Example

### Request

The following example shows a request to send a change notification when the user receives a new mail.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/v1.0/subscriptions
Content-type: application/json

{
   "changeType": "created",
   "notificationUrl": "https://webhook.azurewebsites.net/api/send/myNotifyClient",
   "resource": "me/mailFolders('Inbox')/messages",
   "expirationDateTime":"2016-11-20T18:23:45.9356913Z",
   "clientState": "secretClientValue",
   "latestSupportedTlsVersion": "v1_2"
}
```

---

In the request body, supply a JSON representation of the [subscription](resources/subscription) object. The `clientState` and `latestSupportedTlsVersion` fields are optional.

#### Duplicate subscription behavior

Duplicate subscriptions aren't allowed. When a subscription request contains the same values for **changeType** and **resource** that an existing subscription contains, the request fails with an HTTP error code `409 Conflict`, and the error message `Subscription Id <> already exists for the requested combination`.

#### Resources examples

The following are valid values for the resource property of the subscription:

| Resource type | Examples |
| --- | --- |
| [Call records](resources/callrecords-callrecord) | `communications/callRecords` |
| [callRecording](resources/callrecording) | `communications/onlineMeetings/getAllRecordings`, `communications/onlineMeetings/{onlineMeetingId}/recordings`, `users/{userId}/onlineMeetings/getAllRecordings` |
| [callTranscript](resources/calltranscript) | `communications/onlineMeetings/getAllTranscripts`, `communications/onlineMeetings/{onlineMeetingId}/transcripts`, `users/{userId}/onlineMeetings/getAllTranscripts` |
| [Chat message](resources/chatmessage) | `chats/{id}/messages`, `chats/getAllMessages`, `teams/{id}/channels/{id}/messages`, `teams/getAllMessages` |
| [Contacts](resources/contact) | `me/contacts` |
| [Conversations](resources/conversation) | `groups('{id}')/conversations` |
| [Drives](resources/driveitem) | `me/drive/root` |
| [Events](resources/event) | `me/events` |
| [Groups](resources/group) | `groups` |
| [List](resources/list) | `sites/{site-id}/lists/{list-id}` |
| [Mail](resources/message) | `me/mailfolders('inbox')/messages`, `me/messages` |
| [Presence](resources/presence) | `/communications/presences/{id}` (single user), `/communications/presences?$filter=id in ('{id}','{id}',…)` (multiple users) |
| [printer](resources/printer) | `print/printers/{id}/jobs` |
| [PrintTaskDefinition](resources/printtaskdefinition) | `print/taskDefinitions/{id}/tasks` |
| [pullPrintPrinter](resources/pullprintprinter) | `print/pullPrintPrinters/{id}/jobs` |
| [Security alert](resources/alert) | `security/alerts?$filter=status eq 'New'` |
| [todoTask](resources/todotask) | `/me/todo/lists/{todoTaskListId}/tasks` |
| [Users](resources/user) | `users` |

> 
> **Note:** Any path starting with `me` can also be used with `users/{id}` instead of `me` to target a specific user instead of the current user.

### Response

The following example shows the response.

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 201 Created
Content-type: application/json

{
  "@odata.context": "https://graph.microsoft.com/v1.0/$metadata#subscriptions/$entity",
  "id": "7f105c7d-2dc5-4530-97cd-4e7ae6534c07",
  "resource": "me/mailFolders('Inbox')/messages",
  "applicationId": "24d3b144-21ae-4080-943f-7067b395b913",
  "changeType": "created",
  "clientState": "secretClientValue",
  "notificationUrl": "https://webhook.azurewebsites.net/api/send/myNotifyClient",
  "expirationDateTime": "2016-11-20T18:23:45.9356913Z",
  "creatorId": "8ee44408-0679-472c-bc2a-692812af3437",
  "latestSupportedTlsVersion": "v1_2",
  "notificationContentType": "application/json"
}
```

#### Notification endpoint validation

The subscription notification endpoint (specified in the `notificationUrl` property) must be capable of responding to a validation request as described in [Set up notifications for changes in user data](/en-us/graph/change-notifications-overview#notification-endpoint-validation). If validation fails, the request to create the subscription returns a 400 Bad Request error.

---

## Other Supported Versions

- [graph-rest-beta](https://learn.microsoft.com/en-us/graph/api/subscription-post-subscriptions?view=graph-rest-beta&accept=text/markdown)
