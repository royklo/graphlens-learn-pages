---
ms.date: 2026-09-10T00:00:00.0000000Z
updated_at: 2026-11-17T00:48:00.0000000Z
git_commit_id: b09fe60c3bbe7e2edf8b3b62aeabf554ddadebd5
---

# plannerChatMessage resource type - Microsoft Graph beta | Microsoft Learn

Namespace: microsoft.graph

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

A chat message associated with a [task](task) or a [plan](plan), surfaced on the task through the `messages` navigation property.

Inherits from [plannerDelta](plannerdelta).

## Methods

| Method | Return type | Description |
| --- | --- | --- |
| [List](../task-list-messages) | [plannerChatMessage](plannerchatmessage) collection | Get a list of the plannerChatMessage objects and their properties. |
| [Get](../plannerchatmessage-get) | [plannerChatMessage](plannerchatmessage) | Read the properties and relationships of [plannerChatMessage](plannerchatmessage) object. |

## Properties

| Property | Type | Description |
| --- | --- | --- |
| content | String | Body content of the chat message. |
| createdBy | [identitySet](identityset) | Identity of the user (or application) who created the entity. Read-only. |
| createdDateTime | DateTimeOffset | Date and time the entity was created. The value is represented in ISO 8601 format and is always in UTC time. Read-only. |
| deletedTime | DateTimeOffset | Date and time the message was deleted. |
| editedTime | DateTimeOffset | Date and time the message was last edited. |
| id | String | The unique identifier of the entity. Read-only. Inherited from [entity](entity) |
| isDeleted | Boolean | Indicates whether the message was deleted. |
| isEdited | Boolean | Indicates whether the message was edited after it was sent. |
| messageType | plannerChatMessageType | Format of the message content. The possible values are: `richTextHtml`, `plainText`, `unknownFutureValue`. |
| parentEntityId | String | ID of the task or plan the message belongs to. |
| properties | [chatMessageProperties](chatmessageproperties) | @mentions and reactions associated with the message. |
| threadType | plannerChatThreadType | Indicates whether the message belongs to a task-level or plan-level conversation. The possible values are: `task`, `plan`, `unknownFutureValue`. |

## Relationships

None.

## JSON representation

The following JSON representation shows the resource type.

```json
{
  "@odata.type": "#microsoft.graph.plannerChatMessage",
  "id": "String (identifier)",
  "messageType": "String",
  "content": "String",
  "properties": {
    "@odata.type": "microsoft.graph.chatMessageProperties"
  },
  "createdBy": {
    "@odata.type": "microsoft.graph.identitySet"
  },
  "createdDateTime": "String (timestamp)",
  "threadType": "String",
  "parentEntityId": "String",
  "isDeleted": "Boolean",
  "deletedTime": "String (timestamp)",
  "isEdited": "Boolean",
  "editedTime": "String (timestamp)"
}
```