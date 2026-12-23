# TotalFlights

## Purpose

TotalFlights is an ASP.NET Core service that combines a list of unordered flight pairs into one continuous flight path. It identifies the starting airport, follows each connection in sequence, and returns the first airport and final destination.

For example, the pairs `A -> B`, `B -> C`, and `C -> D` are combined into `A -> D`.

## Calculate flight path API

### Endpoint

```http
POST /calculate
Content-Type: application/json
```

The service also supports HTTPS redirect when running with an HTTPS launch profile.

### Request format

The request body is a JSON array of flight pairs:

```json
[
  {
	"SourceCode": "SFO",
	"DestinationCode": "EWR"
  },
  {
	"SourceCode": "EWR",
	"DestinationCode": "LAX"
  }
]
```

| Field | Type | Required | Description |
|---|---|---|---|
| `SourceCode` | string | Yes | Airport or location code at the start of a flight pair. Must not be empty or whitespace. |
| `DestinationCode` | string | Yes | Airport or location code at the end of a flight pair. Must not be empty or whitespace. |

JSON property names are case-insensitive because ASP.NET Core JSON deserialization is used.

### Response format

A valid request returns `200 OK` with a JSON object containing the resolved start and end of the complete path:

```json
{
  "SourceCode": "SFO",
  "DestinationCode": "LAX"
}
```

| Field | Type | Description |
|---|---|---|
| `SourceCode` | string | Start of the combined flight path. |
| `DestinationCode` | string | Final destination of the combined flight path. |

### Example

```bash
curl -X POST http://localhost:8080/calculate \
  -H "Content-Type: application/json" \
  -d '[{"SourceCode":"SFO","DestinationCode":"EWR"},{"SourceCode":"EWR","DestinationCode":"LAX"}]'
```

Example result:

```json
{
  "SourceCode": "SFO",
  "DestinationCode": "LAX"
}
```

### Validation and HTTP status codes

| Status | When it occurs |
|---|---|
| `200 OK` | One continuous flight path could be constructed. |
| `422 Unprocessable Entity` | A source or destination is empty, a source or destination appears more than once, multiple valid paths exist, the pairs do not form one complete path, or no valid path can be found. The response is a JSON Problem Details object. |
| `500 Internal Server Error` | An unexpected server-side error occurs. The response is a JSON Problem Details object. |

The input must satisfy these path rules:

- Each pair must have non-empty source and destination codes.
- No source code may appear in more than one pair.
- No destination code may appear in more than one pair.
- The pairs must form exactly one complete path that uses every provided pair.

## Running the project

Requirements:

- .NET 10 SDK

Start the API from the project directory:

```bash
dotnet run --project TotalFlights/TotalFlights.csproj
```

With the default `http` launch profile, the API listens at `http://localhost:8080`.

## Running tests

```bash
dotnet test TotalFlights.Tests/TotalFlights.Tests.csproj
```
# TotalFlights
