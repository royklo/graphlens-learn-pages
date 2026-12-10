---
updated_at: 2026-12-10T00:42:00.0000000Z
---

# security: runHuntingQuery - Microsoft Graph beta

Namespace: microsoft.graph.security

Important

APIs under the `/beta` version in Microsoft Graph are subject to change. Use of these APIs in production applications is not supported. To determine whether an API is available in v1.0, use the **Version** selector.

Query a specified set of event, activity, or entity data supported by Microsoft Defender XDR to proactively look for specific threats in your environment.

This method is for advanced hunting in Microsoft Defender XDR. This method includes a query in Kusto Query Language (KQL). It specifies a data table in the [advanced hunting schema](/en-us/microsoft-365/security/defender/advanced-hunting-schema-tables?view=o365-worldwide&amp;preserve-view=true) and a piped sequence of operators to filter or search that data and format the query output in specific ways.

Find out more about [hunting for threats across devices, emails, apps, and identities](/en-us/microsoft-365/security/defender/advanced-hunting-query-emails-devices?view=o365-worldwide&amp;preserve-view=true). Learn about [KQL](/en-us/azure/data-explorer/kusto/query/).

For information on using advanced hunting in the [Microsoft Defender portal](/en-us/microsoft-365/security/defender/microsoft-365-defender-portal?view=o365-worldwide&amp;preserve-view=true), see [Proactively hunt for threats with advanced hunting in Microsoft Defender XDR](/en-us/microsoft-365/security/defender/advanced-hunting-overview?view=o365-worldwide&amp;preserve-view=true).

## API availability

This API is available in the following [national cloud deployments](/en-us/graph/deployments).

| Global service | US Government L4 | US Government L5 (DOD) | China operated by 21Vianet |
| --- | --- | --- | --- |
| ✅ | ✅ | ✅ | ❌ |

## Permissions

Choose the permission or permissions marked as least privileged for this API. Use a higher privileged permission or permissions [only if your app requires it](/en-us/graph/permissions-overview#best-practices-for-using-microsoft-graph-permissions). For details about delegated and application permissions, see [Permission types](/en-us/graph/permissions-overview#permission-types). To learn more about these permissions, see the [permissions reference](/en-us/graph/permissions-reference).

| Permission type | Least privileged permissions | Higher privileged permissions |
| --- | --- | --- |
| Delegated (work or school account) | ThreatHunting.Read.All | ThreatHunting.ReadWrite.All |
| Delegated (personal Microsoft account) | Not supported. | Not supported. |
| Application | ThreatHunting.Read.All | ThreatHunting.ReadWrite.All |

Important

The signed-in user also needs one of the following roles:

- A [Microsoft Defender XDR Unified role-based access control (RBAC) role](/en-us/microsoft-365/security/defender/manage-rbac) that grants advanced hunting access.
- A [Microsoft Entra ID role](/en-us/entra/identity/role-based-access-control/permissions-reference?toc=%2Fgraph%2Ftoc.json) that provides only the least privilege necessary: Security Reader, Global Reader, Security Operator, or Security Administrator.

## HTTP request

```http
POST /security/runHuntingQuery
```

## Request headers

| Name | Description |
| --- | --- |
| Authorization | Bearer {token}. Required. Learn more about [authentication and authorization](/en-us/graph/auth/auth-concepts). |
| Content-Type | application/json. Required. |

Note

If you're using non-ANSI characters in your query, for example, to query email subjects with malformed or lookalike characters, use `application/json; charset=utf-8` for the Content-Type header.

## Request body

In the request body, provide **query** and optionally **timespan**. You can also specify **workspaceId** in the [global service](/en-us/graph/deployments). Omit **workspaceId** when you call this API in a [national cloud](/en-us/graph/deployments).

| Parameter | Type | Description | Example |
| --- | --- | --- | --- |
| query | String | Required. The hunting query in Kusto Query Language (KQL). For more information, see [KQL quick reference](/en-us/azure/data-explorer/kql-quick-reference). |  |
| timespan | String | Optional. The interval of time over which to query data, in ISO 8601 format. The default value is 30 days. If a time filter is specified in both the query and the **timespan** parameter, the shorter time span is applied. |  |
| workspaceId | Guid | Optional. The GUID of a specific Log Analytics workspace to target. If omitted, the service uses the caller's primary workspace. If the workspace isn't found or not accessible, the service falls back to the caller's primary workspace. | `00000000-0000-0000-0000-000000000001` |

The following examples show the possible formats for the `timespan` parameter:

- **Date/Date**: "2024-02-01T08:00:00Z/2024-02-15T08:00:00Z" - Start and end dates.
- **Duration/endDate**: "P30D/2024-02-15T08:00:00Z" - A period before the end date.
- **Start/duration**: "2024-02-01T08:00:00Z/P30D" - Start date and duration.
- **ISO8601 duration**: "P30D" - Duration from now backwards.
- **Single date/time**: "2024-02-01T08:00:00Z" - Start time with end time defaulted to the current time.

## Response

If successful, this action returns a `200 OK` response code and a [huntingQueryResults](resources/security-huntingqueryresults) in the response body.

## Examples

### Example 1: Query with default timespan

#### Request

The following example specifies a KQL query and:

- Looks into the [DeviceProcessEvents](/en-us/microsoft-365/security/defender/advanced-hunting-deviceprocessevents-table?view=o365-worldwide&amp;preserve-view=true) table in the advanced hunting schema.
- Filters on the condition that the powershell.exe process initiates the event.
- Specifies the output of three columns from the same table for each row: `Timestamp`, `FileName`, `InitiatingProcessFileName`.
- Sorts the output by the `Timestamp` value.
- Limits the output to two records (two rows).

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/security/runHuntingQuery

{
    "query": "DeviceProcessEvents | where InitiatingProcessFileName =~ \"powershell.exe\" | project Timestamp, FileName, InitiatingProcessFileName | order by Timestamp desc | limit 2"
}
```

---

#### Response

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "@odata.context": "https://graph.microsoft.com/beta/$metadata#microsoft.graph.security.huntingQueryResults",
    "schema": [
        {
            "name": "Timestamp",
            "type": "DateTime"
        },
        {
            "name": "FileName",
            "type": "String"
        },
        {
            "name": "InitiatingProcessFileName",
            "type": "String"
        }
    ],
    "results": [
        {
            "Timestamp": "2024-03-26T09:39:50.7688641Z",
            "FileName": "cmd.exe",
            "InitiatingProcessFileName": "powershell.exe"
        },
        {
            "Timestamp": "2024-03-26T09:39:49.4353788Z",
            "FileName": "cmd.exe",
            "InitiatingProcessFileName": "powershell.exe"
        }
    ]
}
```

### Example 2: Query with optional the timespan parameter specified

#### Request

This example specifies a KQL query and looks into the [deviceProcessEvents](/en-us/microsoft-365/security/defender/advanced-hunting-deviceprocessevents-table?view=o365-worldwide&amp;preserve-view=true) table in the advanced hunting schema 60 days back.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/security/runHuntingQuery

{
    "query": "DeviceProcessEvents",
    "timespan": "P90D"
}
```

---

### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "schema": [
        {
            "Name": "Timestamp",
            "Type": "DateTime"
        },
        {
            "Name": "FileName",
            "Type": "String"
        },
        {
            "Name": "InitiatingProcessFileName",
            "Type": "String"
        }
    ],
    "results": [
        {
            "Timestamp": "2020-08-30T06:38:35.7664356Z",
            "FileName": "conhost.exe",
            "InitiatingProcessFileName": "powershell.exe"
        },
        {
            "Timestamp": "2020-08-30T06:38:30.5163363Z",
            "FileName": "conhost.exe",
            "InitiatingProcessFileName": "powershell.exe"
        }
    ]
}
```

### Example 3: Query against a specific workspace

#### Request

The following example targets a specific Log Analytics workspace in the [global service](/en-us/graph/deployments) by passing the optional **workspaceId** parameter.

# [HTTP](#tab/http)
```http
POST https://graph.microsoft.com/beta/security/runHuntingQuery
Content-Type: application/json

{
    "query": "DeviceProcessEvents | where InitiatingProcessFileName =~ \"powershell.exe\" | project Timestamp, FileName, InitiatingProcessFileName | order by Timestamp desc | limit 2",
    "timespan": "P1D",
    "workspaceId": "00000000-0000-0000-0000-000000000001"
}
```

---

#### Response

> 
> **Note:** The response object shown here might be shortened for readability.

```http
HTTP/1.1 200 OK
Content-type: application/json

{
    "schema": [
        {
            "name": "Timestamp",
            "type": "DateTime"
        },
        {
            "name": "FileName",
            "type": "String"
        },
        {
            "name": "InitiatingProcessFileName",
            "type": "String"
        }
    ],
    "results": [
        {
            "Timestamp": "2026-03-10T06:38:35.766Z",
            "FileName": "conhost.exe",
            "InitiatingProcessFileName": "powershell.exe"
        },
        {
            "Timestamp": "2026-03-10T06:38:30.516Z",
            "FileName": "conhost.exe",
            "InitiatingProcessFileName": "powershell.exe"
        }
    ]
}
```

---

## Other Supported Versions

- [graph-rest-1.0](https://learn.microsoft.com/en-us/graph/api/security-security-runhuntingquery?view=graph-rest-1.0&accept=text/markdown)
