using System.Net;
using System.Text;

using Boson.ClickUp.Net.Model;

using Shouldly;

namespace Boson.ClickUp.Net.Tests
{
	/// <summary>
	/// Checks the HTTP requests the library sends, using a fake handler instead of a live server.
	/// </summary>
	[TestClass]
	public class ClickUpApiRequestTests
	{
		[TestMethod]
		public async Task Can_Make_More_Than_One_Call_With_The_Same_Instance()
		{
			var handler = new RecordingHandler("{\"user\":{\"id\":123,\"username\":\"John Doe\"}}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var first = await api.GetAuthorizedUser();
			var second = await api.GetAuthorizedUser();

			first.Success.ShouldBeTrue();
			second.Success.ShouldBeTrue();
			second.Value.username.ShouldBe("John Doe");

			handler.Requests.Count.ShouldBe(2);
			foreach (var request in handler.Requests)
			{
				request.Headers.GetValues("Authorization").ShouldBe(new[] { "pk_123_ABC" });
			}
		}

		[TestMethod]
		public async Task Optional_Null_Parameters_Are_Left_Out_Of_The_Query_String()
		{
			var handler = new RecordingHandler("{\"comments\":[]}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var result = await api.GetTaskComments("abc123");

			result.Success.ShouldBeTrue();
			var query = handler.Requests.Single().RequestUri!.Query;
			query.ShouldContain("custom_task_ids=false");
			query.ShouldNotContain("start_id");
		}

		[TestMethod]
		public async Task Calls_Use_The_Requested_Http_Method()
		{
			var handler = new RecordingHandler("{}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			await api.GetSpace(space_id: 790);
			await api.CreateSpace(team_id: 1, new Space("New Space Name", false));
			await api.UpdateSpace(space_id: 790, new Space("Updated Space Name", false));
			await api.DeleteSpace(space_id: 790);

			handler.Requests.Select(r => r.Method).ShouldBe(new[] { HttpMethod.Get, HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete });
			handler.Bodies[1]!.ShouldContain("\"name\":\"New Space Name\"");
		}

		private class RecordingHandler : HttpMessageHandler
		{
			private readonly string responseBody;

			public RecordingHandler(string responseBody)
			{
				this.responseBody = responseBody;
			}

			public List<HttpRequestMessage> Requests { get; } = new();

			public List<string?> Bodies { get; } = new();

			protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
			{
				Requests.Add(request);
				Bodies.Add(request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken));

				return new HttpResponseMessage(HttpStatusCode.OK)
				{
					Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
				};
			}
		}
	}
}
