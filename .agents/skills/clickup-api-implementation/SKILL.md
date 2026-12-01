---
name: clickup-api-implementation
description: Implement ClickUp API v2 endpoints consistently in this C# library. Use when adding or updating a ClickUp API call, response model, ClickUpContext wrapper, or HTTP request test.
---

# Implement ClickUp API Calls

Follow this repository pattern for every ClickUp API endpoint. When the request is tied to a GitHub issue, complete the issue and PR workflow as well as the implementation.

## Issue and PR Workflow

1. Read the issue and its existing discussion before editing. Confirm the repository's current default branch and latest code.
2. Before implementation, post a concise issue comment stating that work has started and what endpoint scope is being handled. Apply the repository's established in-progress label if one exists; do not invent labels or close the issue.
3. Implement and verify the API change using the workflow below. Update directly related usage documentation when needed, and keep code comments limited to non-obvious behavior.
4. Push the completed work on a feature branch and create a non-draft PR unless the user requests otherwise. Include a clear summary, test results, and `Closes #<issue-number>` in the PR body.
5. Comment on the issue with the PR link, then verify the pushed branch, PR, and issue update before reporting completion.

## Implementation Workflow

1. Verify the endpoint against the latest ClickUp API v2 reference.
2. Add or update response/request types in `ClickUp.Net/Model/`.
3. Add top-level wrapper properties to `ClickUp.Net/Model/ClickUpContext.cs` when the response is unwrapped by `MakeCall`.
4. Add the public method to `ClickUp.Net/ClickUpApi.cs` in the matching API region.
5. Use `MakeCall` to construct and send the request.
6. Use `Unwrap` to map the JSON response to the public `Response<T>` shape.
7. Add focused fake-handler tests to `ClickUp.Net.Tests/ClickUpApiRequestTests.cs`.
8. Run the smallest relevant test filter, then the solution tests when practical.

## Request Methods

- Use `HttpMethod.Get` for reads.
- Use `HttpMethod.Post` for create/add operations.
- Use `HttpMethod.Put` for replacement-style updates.
- Use `HttpMethod.Delete` for delete/remove operations.
- Escape dynamic path segments with `Uri.EscapeDataString`.
- Put optional parameters in a query dictionary and let `MakeCall` add them.
- Only add `team_id` or another optional ID when the caller supplied it.
- Serialize payloads as anonymous wrapper objects or model instances through `MakeCall(method, endpoint, payload)`.
- Keep each public method close to the other methods for the same ClickUp category.

## Response Models

- Match property names to ClickUp JSON where existing conventions use lower-case names.
- Add `[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]` to optional serialization properties.
- Add wrapper properties to `ClickUpContext` for collection or nested response fields.
- For a direct JSON type, call `Unwrap<T>(response)`.
- For a wrapped collection or nested object, call `Unwrap<T>(response, r => r.property)`.
- For operations with no response body, call `Unwrap(response)`.

## HTTP Test Pattern

Use `RecordingHandler` rather than live or mock servers for request-shape tests:

```csharp
var handler = new RecordingHandler("{\"tags\":[]}");
var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

await api.GetSpaceTags(512);

handler.Requests.Select(r => r.Method).ShouldBe(new[] { HttpMethod.Get });
handler.Requests[0].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/512/tag");
handler.Requests[0].Headers.GetValues("Authorization").ShouldBe(new[] { "pk_123_ABC" });
```

Assert:

- HTTP method
- Route and escaped path segments
- Required and optional query parameters
- JSON payload fields
- Authorization header behavior
- Response mapping and success/error behavior

## Model and Naming Examples

See the existing implementation:

- `ClickUp.Net/Model/Tag.cs`
- `ClickUp.Net/Model/ClickUpContext.cs`
- The Tags region in `ClickUp.Net/ClickUpApi.cs`
- `Tag_Calls_Use_The_Expected_Routes_Methods_And_Payloads` in `ClickUp.Net.Tests/ClickUpApiRequestTests.cs`
