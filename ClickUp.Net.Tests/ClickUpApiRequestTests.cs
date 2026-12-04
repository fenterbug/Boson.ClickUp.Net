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
			query.ShouldNotContain("team_id");
			query.ShouldNotContain("start=");
		}

		[TestMethod]
		public async Task Comment_Calls_Use_Expected_Routes_Methods_Queries_And_Payloads()
		{
			var handler = new RecordingHandler("{}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");
			var taskComment = new CreateTaskCommentRequest("Task comment", notify_all: true)
			{
				assignee = 183,
				group_assignee = "group-1"
			};
			var listComment = new CreateListCommentRequest("List comment", assignee: 183, notify_all: true);
			var viewComment = new CreateViewCommentRequest("View comment", notify_all: true);
			var updateComment = new UpdateCommentRequest("Updated comment", assignee: 183, resolved: true)
			{
				group_assignee = "group-2"
			};

			await api.GetTaskComments("task 1", custom_task_ids: true, team_id: 789, start: 1700000000000, start_id: "comment 0");
			await api.CreateTaskComment("task 1", taskComment, custom_task_ids: true, team_id: 789);
			await api.GetListComments("list 456", start: 1700000000000, start_id: "comment 1");
			await api.CreateListComment("list 456", listComment);
			await api.GetChatViewComments("view 9", start: 1700000000000, start_id: "comment 2");
			await api.CreateChatViewComment("view 9", viewComment);
			await api.UpdateComment("comment 7", updateComment);
			await api.DeleteComment("comment 7");
			await api.GetThreadedComments("comment 7");
			await api.CreateThreadedComment("comment 7", taskComment);

			handler.Requests.Select(r => r.Method).ShouldBe(new[]
			{
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Put,
				HttpMethod.Delete,
				HttpMethod.Get,
				HttpMethod.Post
			});
			handler.Requests.Select(r => r.RequestUri!.AbsolutePath).ShouldBe(new[]
			{
				"/api/v2/task/task%201/comment",
				"/api/v2/task/task%201/comment",
				"/api/v2/list/list%20456/comment",
				"/api/v2/list/list%20456/comment",
				"/api/v2/view/view%209/comment",
				"/api/v2/view/view%209/comment",
				"/api/v2/comment/comment%207",
				"/api/v2/comment/comment%207",
				"/api/v2/comment/comment%207/reply",
				"/api/v2/comment/comment%207/reply"
			});
			handler.Requests[0].RequestUri!.Query.ShouldContain("custom_task_ids=true");
			handler.Requests[0].RequestUri!.Query.ShouldContain("team_id=789");
			handler.Requests[0].RequestUri!.Query.ShouldContain("start=1700000000000");
			handler.Requests[1].RequestUri!.Query.ShouldContain("custom_task_ids=true");
			handler.Requests[1].RequestUri!.Query.ShouldContain("team_id=789");
			handler.Requests[2].RequestUri!.Query.ShouldContain("start_id=comment%201");
			handler.Requests[4].RequestUri!.Query.ShouldContain("start=1700000000000");
			handler.Bodies[1]!.ShouldContain("\"comment_text\":\"Task comment\"");
			handler.Bodies[1]!.ShouldContain("\"group_assignee\":\"group-1\"");
			handler.Bodies[3]!.ShouldContain("\"assignee\":183");
			handler.Bodies[5]!.ShouldBe("{\"comment_text\":\"View comment\",\"notify_all\":true}");
			handler.Bodies[6]!.ShouldContain("\"resolved\":true");
			handler.Bodies[6]!.ShouldContain("\"group_assignee\":\"group-2\"");
			handler.Bodies[9]!.ShouldContain("\"comment_text\":\"Task comment\"");
			handler.Requests[0].Headers.GetValues("Authorization").ShouldBe(new[] { "pk_123_ABC" });
		}

		[TestMethod]
		public async Task Comment_Responses_Map_Comments_And_Creation_Receipts()
		{
			var commentsHandler = new RecordingHandler("{\"comments\":[{\"id\":\"458\",\"comment\":[{\"text\":\"Task comment content\",\"attributes\":{\"block-id\":\"block-1\"}}],\"comment_text\":\"Task comment content\",\"user\":{\"id\":183,\"username\":\"John Doe\"},\"resolved\":false,\"reactions\":[],\"date\":\"1568036964079\",\"reply_count\":\"0\"}]}");
			var api = new ClickUpApi(commentsHandler).WithPersonalToken("pk_123_ABC");

			var comments = await api.GetTaskComments("9hz");

			comments.Success.ShouldBeTrue();
			comments.Value.Single().id.ShouldBe("458");
			comments.Value.Single().comment.Single().text.ShouldBe("Task comment content");
			comments.Value.Single().comment.Single().attributes.blockid.ShouldBe("block-1");

			var createdHandler = new RecordingHandler("{\"id\":\"458\",\"hist_id\":\"26508\",\"date\":1568036964079}");
			var createdApi = new ClickUpApi(createdHandler).WithPersonalToken("pk_123_ABC");
			var created = await createdApi.CreateTaskComment("9hz", new CreateTaskCommentRequest("Task comment", notify_all: false));

			created.Success.ShouldBeTrue();
			created.Value.id.ShouldBe("458");
			created.Value.hist_id.ShouldBe("26508");
			created.Value.date.ShouldBe(1568036964079);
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

		[TestMethod]
		public async Task Tag_Calls_Use_The_Expected_Routes_Methods_And_Payloads()
		{
			var handler = new RecordingHandler("{\"tags\":[{\"name\":\"Important\",\"tag_fg\":\"#111111\",\"tag_bg\":\"#222222\"}],\"tag\":{\"name\":\"Important\",\"fg_color\":\"#111111\",\"bg_color\":\"#222222\"}}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");
			var tag = new Tag("Important", "#111111", "#222222");

			await api.GetSpaceTags(512);
			await api.CreateSpaceTag(512, tag);
			await api.EditSpaceTag(512, "Old Tag", tag);
			await api.DeleteSpaceTag(512, "Old Tag");
			await api.AddTagToTask("abc 123", "Important Tag", custom_task_ids: true, team_id: 456);
			await api.RemoveTagFromTask("abc 123", "Important Tag", custom_task_ids: true, team_id: 456);

			handler.Requests.Select(r => r.Method).ShouldBe(new[]
			{
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Put,
				HttpMethod.Delete,
				HttpMethod.Post,
				HttpMethod.Delete
			});
			handler.Requests[0].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/512/tag");
			handler.Requests[1].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/512/tag");
			handler.Requests[2].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/512/tag/Old%20Tag");
			handler.Requests[3].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/512/tag/Old%20Tag");
			handler.Requests[4].RequestUri!.AbsolutePath.ShouldBe("/api/v2/task/abc%20123/tag/Important%20Tag");
			handler.Requests[5].RequestUri!.AbsolutePath.ShouldBe("/api/v2/task/abc%20123/tag/Important%20Tag");

			handler.Bodies[1]!.ShouldContain("\"tag_fg\":\"#111111\"");
			handler.Bodies[2]!.ShouldContain("\"fg_color\":\"#111111\"");
			handler.Bodies[2]!.ShouldContain("\"bg_color\":\"#222222\"");
			handler.Requests[4].RequestUri!.Query.ShouldContain("custom_task_ids=true");
			handler.Requests[4].RequestUri!.Query.ShouldContain("team_id=456");
		}

		[TestMethod]
		public async Task Create_Task_Attachment_Uses_Multipart_Request()
		{
			var handler = new RecordingHandler("{\"id\":\"attachment.png\",\"version\":\"0\",\"date\":1569988578766,\"title\":\"attachment.png\",\"extension\":\"png\",\"thumbnail_small\":\"https://example.test/small.png\",\"thumbnail_large\":\"https://example.test/large.png\",\"url\":\"https://example.test/attachment.png\"}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");
			var fileContents = Encoding.UTF8.GetBytes("test attachment");

			var result = await api.CreateTaskAttachment(
				"abc 123",
				"attachment.png",
				fileContents,
				"image/png",
				custom_task_ids: true,
				team_id: 456);

			result.Success.ShouldBeTrue();
			result.Value.title.ShouldBe("attachment.png");
			handler.Requests.Count.ShouldBe(1);
			handler.Requests[0].Method.ShouldBe(HttpMethod.Post);
			handler.Requests[0].RequestUri!.AbsolutePath.ShouldBe("/api/v2/task/abc%20123/attachment");
			handler.Requests[0].RequestUri!.Query.ShouldContain("custom_task_ids=true");
			handler.Requests[0].RequestUri!.Query.ShouldContain("team_id=456");
			handler.Requests[0].Content!.Headers.ContentType!.MediaType.ShouldStartWith("multipart/form-data");
			handler.Bodies[0]!.ShouldContain("attachment");
			handler.Bodies[0]!.ShouldContain("attachment.png");
			handler.Bodies[0]!.ShouldContain("test attachment");
		}

		[TestMethod]
		public async Task List_Calls_Use_Expected_Routes_Methods_And_Payloads()
		{
			var handler = new RecordingHandler("{}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");
			var createRequest = new CreateListRequest("New List")
			{
				content = "List description",
				markdown_content = "# Markdown",
				due_date = 1710000000000,
				due_date_time = true,
				priority = 2,
				assignee = 123,
				status = "red"
			};
			var updateRequest = new UpdateListRequest("Updated List")
			{
				assignee = "none",
				unset_status = true
			};
			var templateRequest = new ListTemplateRequest("Templated List")
			{
				options = new ListTemplateOptions
				{
					return_immediately = false,
					attachments = true,
					skip_weekends = true
				}
			};

			await api.GetLists(456, archived: true);
			await api.CreateList(456, createRequest);
			await api.GetFolderlessLists(789);
			await api.CreateFolderlessList(789, createRequest);
			await api.GetList("list 124");
			await api.UpdateList("list 124", updateRequest);
			await api.DeleteList("list 124");
			await api.AddTaskToList("list 124", "task 9hz");
			await api.RemoveTaskFromList("list 124", "task 9hz");
			await api.CreateFolderListFromTemplate("folder 456", "t-15363293", templateRequest);
			await api.CreateSpaceListFromTemplate("space 789", "t-15363293", templateRequest);

			handler.Requests.Select(r => r.Method).ShouldBe(new[]
			{
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Put,
				HttpMethod.Delete,
				HttpMethod.Post,
				HttpMethod.Delete,
				HttpMethod.Post,
				HttpMethod.Post
			});
			handler.Requests[0].RequestUri!.AbsolutePath.ShouldBe("/api/v2/folder/456/list");
			handler.Requests[0].RequestUri!.Query.ShouldContain("archived=true");
			handler.Requests[1].RequestUri!.AbsolutePath.ShouldBe("/api/v2/folder/456/list");
			handler.Requests[2].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/789/list");
			handler.Requests[2].RequestUri!.Query.ShouldContain("archived=false");
			handler.Requests[3].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/789/list");
			handler.Requests[4].RequestUri!.AbsolutePath.ShouldBe("/api/v2/list/list%20124");
			handler.Requests[5].RequestUri!.AbsolutePath.ShouldBe("/api/v2/list/list%20124");
			handler.Requests[6].RequestUri!.AbsolutePath.ShouldBe("/api/v2/list/list%20124");
			handler.Requests[7].RequestUri!.AbsolutePath.ShouldBe("/api/v2/list/list%20124/task/task%209hz");
			handler.Requests[8].RequestUri!.AbsolutePath.ShouldBe("/api/v2/list/list%20124/task/task%209hz");
			handler.Requests[9].RequestUri!.AbsolutePath.ShouldBe("/api/v2/folder/folder%20456/list_template/t-15363293");
			handler.Requests[10].RequestUri!.AbsolutePath.ShouldBe("/api/v2/space/space%20789/list_template/t-15363293");
			handler.Bodies[1]!.ShouldContain("\"markdown_content\":\"# Markdown\"");
			handler.Bodies[5]!.ShouldContain("\"assignee\":\"none\"");
			handler.Bodies[5]!.ShouldContain("\"unset_status\":true");
			handler.Bodies[9]!.ShouldContain("\"return_immediately\":false");
			handler.Bodies[9]!.ShouldContain("\"attachments\":true");
		}

		[TestMethod]
		public async Task Get_Lists_Unwraps_List_Collection()
		{
			var handler = new RecordingHandler("{\"lists\":[{\"id\":\"124\",\"name\":\"Backend\"}]}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var result = await api.GetFolderlessLists(789);

			result.Success.ShouldBeTrue();
			result.Value.Single().name.ShouldBe("Backend");
		}

		[TestMethod]
		public async Task View_Calls_Use_Expected_Routes_Methods_And_Payloads()
		{
			var handler = new RecordingHandler("{\"views\":[{\"id\":\"view-1\",\"name\":\"Sprint\"}],\"view\":{\"id\":\"view-1\",\"name\":\"Sprint\"},\"tasks\":[{\"id\":\"task-1\"}],\"last_page\":true}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");
			var createRequest = new CreateViewRequest(
				"Sprint",
				"list",
				new { field = "status", dir = 1, collapsed = Array.Empty<string>(), ignore = false },
				new { field = (string?)null, dir = (int?)null, collapsed = Array.Empty<string>() },
				new { fields = new[] { new { field = "priority", dir = -1, idx = 0 } } },
				new { op = "AND", fields = Array.Empty<string>(), search = "", show_closed = false },
				new { fields = Array.Empty<string>() },
				new { assignees = Array.Empty<string>(), assigned_comments = false, unassigned_tasks = false },
				new { show_task_locations = false, show_subtasks = 3 });
			var updateRequest = new UpdateViewRequest(
				"Sprint",
				"list",
				new ViewParent("list 1", 6),
				createRequest.grouping,
				createRequest.divide,
				createRequest.sorting,
				createRequest.filters,
				createRequest.columns,
				createRequest.team_sidebar,
				createRequest.settings);

			var teamViews = await api.GetTeamViews("team 1");
			var createdTeamView = await api.CreateTeamView("team 1", createRequest);
			await api.GetSpaceViews("space 2");
			await api.CreateSpaceView("space 2", createRequest);
			await api.GetFolderViews("folder 3");
			await api.CreateFolderView("folder 3", createRequest);
			await api.GetListViews("list 4");
			await api.CreateListView("list 4", createRequest);
			var view = await api.GetView("view 5");
			await api.UpdateView("view 5", updateRequest);
			await api.DeleteView("view 5");
			var tasks = await api.GetViewTasks("view 5", page: 2);

			handler.Requests.Select(r => r.Method).ShouldBe(new[]
			{
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Put,
				HttpMethod.Delete,
				HttpMethod.Get
			});
			handler.Requests.Select(r => r.RequestUri!.AbsolutePath).ShouldBe(new[]
			{
				"/api/v2/team/team%201/view",
				"/api/v2/team/team%201/view",
				"/api/v2/space/space%202/view",
				"/api/v2/space/space%202/view",
				"/api/v2/folder/folder%203/view",
				"/api/v2/folder/folder%203/view",
				"/api/v2/list/list%204/view",
				"/api/v2/list/list%204/view",
				"/api/v2/view/view%205",
				"/api/v2/view/view%205",
				"/api/v2/view/view%205",
				"/api/v2/view/view%205/task"
			});
			handler.Requests[11].RequestUri!.Query.ShouldContain("page=2");
			handler.Bodies[1]!.ShouldContain("\"grouping\":");
			handler.Bodies[1]!.ShouldContain("\"team_sidebar\":");
			handler.Bodies[9]!.ShouldContain("\"parent\":{\"id\":\"list 1\",\"type\":6}");
			teamViews.Value.Single().id.ShouldBe("view-1");
			createdTeamView.Value.id.ShouldBe("view-1");
			view.Value.id.ShouldBe("view-1");
			tasks.Value.last_page.ShouldBeTrue();
			tasks.Value.tasks.Single().GetProperty("id").GetString().ShouldBe("task-1");
		}

		[TestMethod]
		public async Task Guest_Calls_Use_Expected_Routes_Methods_And_Payloads()
		{
			var handler = new RecordingHandler("{}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");
			var inviteRequest = new InviteGuestRequest("guest@example.com")
			{
				can_edit_tags = true
			};
			var editRequest = new EditGuestRequest
			{
				custom_role_id = 12345
			};

			await api.InviteGuestToWorkspace(333, inviteRequest);
			await api.GetGuest(333, 184);
			await api.EditGuestOnWorkspace(333, 184, editRequest);
			await api.RemoveGuestFromWorkspace(333, 184);
			await api.AddGuestToTask("task 9hz", 184, GuestPermissionLevel.edit, include_shared: false, custom_task_ids: true, team_id: 456);
			await api.RemoveGuestFromTask("task 9hz", 184);
			await api.AddGuestToList("list 124", 184, GuestPermissionLevel.comment);
			await api.RemoveGuestFromList("list 124", 184, include_shared: true);
			await api.AddGuestToFolder("folder 456", 184, GuestPermissionLevel.create);
			await api.RemoveGuestFromFolder("folder 456", 184);

			handler.Requests.Select(r => r.Method).ShouldBe(new[]
			{
				HttpMethod.Post,
				HttpMethod.Get,
				HttpMethod.Put,
				HttpMethod.Delete,
				HttpMethod.Post,
				HttpMethod.Delete,
				HttpMethod.Post,
				HttpMethod.Delete,
				HttpMethod.Post,
				HttpMethod.Delete
			});
			handler.Requests.Select(r => r.RequestUri!.AbsolutePath).ShouldBe(new[]
			{
				"/api/v2/team/333/guest",
				"/api/v2/team/333/guest/184",
				"/api/v2/team/333/guest/184",
				"/api/v2/team/333/guest/184",
				"/api/v2/task/task%209hz/guest/184",
				"/api/v2/task/task%209hz/guest/184",
				"/api/v2/list/list%20124/guest/184",
				"/api/v2/list/list%20124/guest/184",
				"/api/v2/folder/folder%20456/guest/184",
				"/api/v2/folder/folder%20456/guest/184"
			});
			handler.Requests[0].Headers.GetValues("Authorization").ShouldBe(new[] { "pk_123_ABC" });
			handler.Requests[4].RequestUri!.Query.ShouldBe("?include_shared=false&custom_task_ids=true&team_id=456");
			handler.Requests[5].RequestUri!.Query.ShouldBe("?custom_task_ids=false");
			handler.Requests[6].RequestUri!.Query.ShouldBe(string.Empty);
			handler.Requests[7].RequestUri!.Query.ShouldBe("?include_shared=true");
			handler.Bodies[0].ShouldBe("{\"email\":\"guest@example.com\",\"can_edit_tags\":true}");
			handler.Bodies[2].ShouldBe("{\"custom_role_id\":12345}");
			handler.Bodies[4].ShouldBe("{\"permission_level\":\"edit\"}");
			handler.Bodies[6].ShouldBe("{\"permission_level\":\"comment\"}");
			handler.Bodies[8].ShouldBe("{\"permission_level\":\"create\"}");
			handler.Bodies[1].ShouldBeNull();
		}

		[TestMethod]
		public async Task Guest_Response_Maps_Guest_And_Shared_Items()
		{
			var handler = new RecordingHandler("{\"guest\":{\"user\":{\"id\":184,\"username\":null,\"email\":\"guest@example.com\",\"color\":null,\"profilePicture\":null,\"initials\":\"G\",\"role\":4,\"custom_role\":{\"id\":12345,\"name\":\"guest custom\"},\"last_active\":null,\"date_joined\":null,\"date_invited\":\"1583358383412\"},\"invited_by\":{\"id\":183,\"color\":\"#827718\",\"username\":\"Jerry\",\"email\":\"jerry@example.com\",\"initials\":\"J\",\"profilePicture\":\"https://attachments.clickup.com/profilePictures/profile.jpg\"},\"can_see_time_spent\":true,\"can_see_time_estimated\":true,\"can_edit_tags\":true,\"can_create_views\":true,\"can_see_points_estimated\":true,\"shared\":{\"tasks\":[{\"id\":\"c04\",\"name\":\"Task Name\",\"permission_level\":\"read\"}],\"lists\":[{\"id\":\"1427\",\"name\":\"List Name\",\"permission_level\":\"read\"}],\"folders\":[]}}}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var response = await api.AddGuestToList("1427", 184, GuestPermissionLevel.read);

			response.Success.ShouldBeTrue();
			response.Value.user!.email.ShouldBe("guest@example.com");
			response.Value.invited_by!.username.ShouldBe("Jerry");
			response.Value.can_edit_tags.ShouldBeTrue();
			response.Value.shared!.tasks.Single().id.ShouldBe("c04");
			response.Value.shared.lists.Single().permission_level.ShouldBe(GuestPermissionLevel.read);
		}

		[TestMethod]
		public async Task Guest_Workspace_Calls_Map_Team()
		{
			var handler = new RecordingHandler("{\"team\":{\"id\":\"333\",\"name\":\"Team Name\",\"color\":\"#8D00D4\",\"avatar\":null,\"members\":[{\"user\":{\"id\":184,\"username\":null,\"email\":\"guest@example.com\",\"color\":null,\"profilePicture\":null,\"initials\":\"G\",\"role\":4,\"custom_role\":{\"id\":12345,\"name\":\"guest custom\"},\"last_active\":null,\"date_joined\":null,\"date_invited\":\"1583358383412\"}}],\"roles\":[{\"id\":4,\"name\":\"guest\",\"custom\":false}]}}");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var response = await api.InviteGuestToWorkspace(333, new InviteGuestRequest("guest@example.com"));

			response.Success.ShouldBeTrue();
			response.Value.id.ShouldBe("333");
			response.Value.members.First().user.email.ShouldBe("guest@example.com");
		}

		[TestMethod]
		public async Task ClickUp_Error_Response_Is_Reported_As_A_Failure()
		{
			var handler = new RecordingHandler("{\"err\":\"Token invalid\",\"ECODE\":\"OAUTH_025\"}", HttpStatusCode.Unauthorized);
			var api = new ClickUpApi(handler).WithPersonalToken("pk_bad");

			var response = await api.GetAuthorizedUser();

			response.Success.ShouldBeFalse();
			response.Value.ShouldBeNull();
			response.Error.err.ShouldBe("Token invalid");
			response.Error.ECODE.ShouldBe("OAUTH_025");
		}

		[TestMethod]
		public async Task Http_Error_With_A_Non_Json_Body_Is_Reported_As_A_Failure()
		{
			var handler = new RecordingHandler("<html><body>502 Bad Gateway</body></html>", HttpStatusCode.BadGateway, "text/html");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var response = await api.GetSpace(790);

			response.Success.ShouldBeFalse();
			response.Value.ShouldBeNull();
			response.Error.ECODE.ShouldBe("HTTP_502");
			response.Error.err.ShouldContain("502 Bad Gateway");
		}

		[TestMethod]
		public async Task Http_Error_With_An_Empty_Body_Is_Reported_As_A_Failure()
		{
			var handler = new RecordingHandler("", HttpStatusCode.NotFound, "text/plain");
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var response = await api.DeleteSpace(790);

			response.Success.ShouldBeFalse();
			response.Error.ECODE.ShouldBe("HTTP_404");
			response.Error.err.ShouldBe("Not Found");
		}

		[TestMethod]
		public async Task Http_Error_Without_An_Error_Code_Is_Reported_As_A_Failure()
		{
			var handler = new RecordingHandler("{\"err\":\"Internal server error\"}", HttpStatusCode.InternalServerError);
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var response = await api.GetSpaces(1);

			response.Success.ShouldBeFalse();
			response.Value.ShouldBeNull();
			response.Error.err.ShouldBe("Internal server error");
			response.Error.ECODE.ShouldBe("HTTP_500");
		}

		[TestMethod]
		public async Task Successful_Call_With_An_Empty_Body_Succeeds()
		{
			var handler = new RecordingHandler("", HttpStatusCode.NoContent);
			var api = new ClickUpApi(handler).WithPersonalToken("pk_123_ABC");

			var response = await api.DeleteComment("456");

			response.Success.ShouldBeTrue();
			response.Error.ShouldBeNull();
		}

		private class RecordingHandler : HttpMessageHandler
		{
			private readonly string responseBody;
			private readonly HttpStatusCode statusCode;
			private readonly string mediaType;

			public RecordingHandler(string responseBody, HttpStatusCode statusCode = HttpStatusCode.OK, string mediaType = "application/json")
			{
				this.responseBody = responseBody;
				this.statusCode = statusCode;
				this.mediaType = mediaType;
			}

			public List<HttpRequestMessage> Requests { get; } = new();

			public List<string?> Bodies { get; } = new();

			protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
			{
				Requests.Add(request);
				Bodies.Add(request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken));

				return new HttpResponseMessage(statusCode)
				{
					Content = new StringContent(responseBody, Encoding.UTF8, mediaType)
				};
			}
		}
	}
}
