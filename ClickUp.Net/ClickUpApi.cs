using Boson.ClickUp.Net.Model;

using Microsoft.AspNetCore.WebUtilities;

using System.Text;
using System.Text.Json;

namespace Boson.ClickUp.Net
{
	public class ClickUpApi
	{
		private readonly string ApiMockServer = "https://a00fb6e0-339c-4201-972f-503b9932d17a.remockly.com";
		private readonly string ApiV2Endpoint = "https://api.clickup.com/api/v2";
		private readonly HttpClient client;
		private string Endpoint = "https://api.clickup.com/api/v2";
		private string Token = string.Empty;

        #region [ Constructors and Setup ]

        public ClickUpApi()
			: this(new SocketsHttpHandler
			{
				PooledConnectionLifetime = TimeSpan.FromMinutes(15) // Recreate every 15 minutes
			})
		{
		}

		public ClickUpApi(HttpMessageHandler handler)
		{
			client = new HttpClient(handler);
		}

		public ClickUpApi UsingMockServer()
		{
			Endpoint = ApiMockServer;
			return this;
		}

		public ClickUpApi UsingV2Api()
		{
			Endpoint = ApiV2Endpoint;
			return this;
		}

		public ClickUpApi WithPersonalToken(string token)
		{
			Token = token;
			return this;
		}

        #endregion [ Constructors and Setup ]

        #region [ Authorization ]

        //TODO: GetAccessToken()
        //public async Task GetAccessToken()
        //{
        //	var request = await client.PostAsync($"https://api.clickup.com/api/v2/oauth/token?client_id={ClientID}&client_secret={ClientSecret}&code={PersonalToken}", null);
        //	var response = await request.Content.ReadAsStringAsync();

        //	Console.WriteLine(response);
        //}

        public async Task<Response<IEnumerable<Team>>> GetAuthorizedTeams()
		{
			var response = await MakeCall(HttpMethod.Get, "team");
			return Unwrap<IEnumerable<Team>>(response, r => r.teams);
		}

		public async Task<Response<User>> GetAuthorizedUser()
		{
			var response = await MakeCall(HttpMethod.Get, $"user");
			return Unwrap(response, r => r.user);
		}

		#endregion [ Authorization ]

		#region [ Attachments ]

		public async Task<Response<Attachment>> CreateTaskAttachment(
			string task_id,
			string fileName,
			Stream fileStream,
			string contentType = "application/octet-stream",
			bool custom_task_ids = false,
			double team_id = default)
		{
			ArgumentException.ThrowIfNullOrEmpty(task_id);
			ArgumentException.ThrowIfNullOrEmpty(fileName);
			ArgumentNullException.ThrowIfNull(fileStream);

			var parameters = new Dictionary<string, object>
			{
				{ nameof(custom_task_ids), custom_task_ids }
			};
			if (team_id != default)
			{
				parameters.Add(nameof(team_id), team_id);
			}

			var trueEndpoint = $"{Endpoint}/task/{Uri.EscapeDataString(task_id)}/attachment";
			trueEndpoint = QueryHelpers.AddQueryString(
				trueEndpoint,
				parameters.ToDictionary(p => p.Key, p => p.Value.ToString()!.ToLower()));

			using var multipart = new MultipartFormDataContent();
			var streamContent = new StreamContent(fileStream);
			streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
			multipart.Add(streamContent, "attachment", fileName);

			var response = await Send(new HttpRequestMessage(HttpMethod.Post, trueEndpoint)
			{
				Content = multipart
			});
			return Unwrap<Attachment>(response);
		}

		public async Task<Response<Attachment>> CreateTaskAttachment(
			string task_id,
			string fileName,
			byte[] fileContents,
			string contentType = "application/octet-stream",
			bool custom_task_ids = false,
			double team_id = default)
		{
			ArgumentNullException.ThrowIfNull(fileContents);
			using var stream = new MemoryStream(fileContents, writable: false);
			return await CreateTaskAttachment(
				task_id,
				fileName,
				stream,
				contentType,
				custom_task_ids,
				team_id);
		}

		public async Task<Response<Attachment>> CreateTaskAttachment(
			string task_id,
			string filePath,
			bool custom_task_ids = false,
			double team_id = default)
		{
			ArgumentException.ThrowIfNullOrEmpty(filePath);

			using var stream = File.OpenRead(filePath);
			return await CreateTaskAttachment(
				task_id,
				Path.GetFileName(filePath),
				stream,
				"application/octet-stream",
				custom_task_ids,
				team_id);
		}

		#endregion [ Attachments ]

		#region [ Comments ]

		public async Task<Response<IEnumerable<Comment>>> GetTaskComments(string task_id, bool custom_task_ids = default, double? team_id = null, long? start = null, string? start_id = null)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(custom_task_ids), custom_task_ids },
			};
			if (team_id.HasValue)
			{
				parameters.Add(nameof(team_id), team_id.Value);
			}
			if (start.HasValue)
			{
				parameters.Add(nameof(start), start.Value);
			}
			if (start_id is not null)
			{
				parameters.Add(nameof(start_id), start_id);
			}

			var response = await MakeCall(HttpMethod.Get, $"task/{Uri.EscapeDataString(task_id)}/comment", parameters);
			return Unwrap<IEnumerable<Comment>>(response, r => r.comments);
		}

		public async Task<Response<CommentCreateResponse>> CreateTaskComment(
			string task_id,
			CreateTaskCommentRequest comment,
			bool custom_task_ids = false,
			double? team_id = null)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(custom_task_ids), custom_task_ids }
			};
			if (team_id.HasValue)
			{
				parameters.Add(nameof(team_id), team_id.Value);
			}

			var response = await MakeCall(
				HttpMethod.Post,
				$"task/{Uri.EscapeDataString(task_id)}/comment",
				comment,
				parameters);
			return Unwrap<CommentCreateResponse>(response);
		}

		public async Task<Response<IEnumerable<Comment>>> GetListComments(string list_id, long? start = null, string? start_id = null)
		{
			var parameters = new Dictionary<string, object>();
			if (start.HasValue)
			{
				parameters.Add(nameof(start), start.Value);
			}
			if (start_id is not null)
			{
				parameters.Add(nameof(start_id), start_id);
			}

			var response = await MakeCall(
				HttpMethod.Get,
				$"list/{Uri.EscapeDataString(list_id)}/comment",
				parameters);
			return Unwrap<IEnumerable<Comment>>(response, r => r.comments);
		}

		public async Task<Response<CommentCreateResponse>> CreateListComment(string list_id, CreateListCommentRequest comment)
		{
			var response = await MakeCall(
				HttpMethod.Post,
				$"list/{Uri.EscapeDataString(list_id)}/comment",
				comment);
			return Unwrap<CommentCreateResponse>(response);
		}

		public async Task<Response<IEnumerable<Comment>>> GetChatViewComments(string view_id, long? start = null, string? start_id = null)
		{
			var parameters = new Dictionary<string, object>();
			if (start.HasValue)
			{
				parameters.Add(nameof(start), start.Value);
			}
			if (start_id is not null)
			{
				parameters.Add(nameof(start_id), start_id);
			}

			var response = await MakeCall(
				HttpMethod.Get,
				$"view/{Uri.EscapeDataString(view_id)}/comment",
				parameters);
			return Unwrap<IEnumerable<Comment>>(response, r => r.comments);
		}

		public async Task<Response<CommentCreateResponse>> CreateChatViewComment(string view_id, CreateViewCommentRequest comment)
		{
			var response = await MakeCall(
				HttpMethod.Post,
				$"view/{Uri.EscapeDataString(view_id)}/comment",
				comment);
			return Unwrap<CommentCreateResponse>(response);
		}

		public async Task<Response> UpdateComment(string comment_id, UpdateCommentRequest comment)
		{
			var response = await MakeCall(
				HttpMethod.Put,
				$"comment/{Uri.EscapeDataString(comment_id)}",
				comment);
			return Unwrap(response);
		}

		public async Task<Response> DeleteComment(string comment_id)
		{
			var response = await MakeCall(HttpMethod.Delete, $"comment/{Uri.EscapeDataString(comment_id)}");
			return Unwrap(response);
		}

		public async Task<Response<IEnumerable<Comment>>> GetThreadedComments(string comment_id)
		{
			var response = await MakeCall(
				HttpMethod.Get,
				$"comment/{Uri.EscapeDataString(comment_id)}/reply");
			return Unwrap<IEnumerable<Comment>>(response, r => r.comments);
		}

		public async Task<Response> CreateThreadedComment(string comment_id, CreateTaskCommentRequest comment)
		{
			var response = await MakeCall(
				HttpMethod.Post,
				$"comment/{Uri.EscapeDataString(comment_id)}/reply",
				comment);
			return Unwrap(response);
		}

        #endregion [ Comments ]

		#region [ Guests ]

		public async Task<Response<Team>> InviteGuestToWorkspace(double team_id, InviteGuestRequest guest)
		{
			var response = await MakeCall(HttpMethod.Post, $"team/{team_id}/guest", guest);
			return Unwrap<Team>(response, r => r.team);
		}

		public async Task<Response<Guest>> GetGuest(double team_id, double guest_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"team/{team_id}/guest/{guest_id}");
			return Unwrap<Guest>(response, r => r.guest);
		}

		public async Task<Response<Guest>> EditGuestOnWorkspace(double team_id, double guest_id, EditGuestRequest guest)
		{
			var response = await MakeCall(HttpMethod.Put, $"team/{team_id}/guest/{guest_id}", guest);
			return Unwrap<Guest>(response, r => r.guest);
		}

		public async Task<Response<Team>> RemoveGuestFromWorkspace(double team_id, double guest_id)
		{
			var response = await MakeCall(HttpMethod.Delete, $"team/{team_id}/guest/{guest_id}");
			return Unwrap<Team>(response, r => r.team);
		}

		public async Task<Response<Guest>> AddGuestToTask(string task_id, double guest_id, GuestPermissionLevel permission_level, bool? include_shared = null, bool custom_task_ids = false, double team_id = default)
		{
			var parameters = TaskGuestParameters(include_shared, custom_task_ids, team_id);
			var response = await MakeCall(HttpMethod.Post, $"task/{Uri.EscapeDataString(task_id)}/guest/{guest_id}", new { permission_level }, parameters);
			return Unwrap<Guest>(response, r => r.guest);
		}

		public async Task<Response<Guest>> RemoveGuestFromTask(string task_id, double guest_id, bool? include_shared = null, bool custom_task_ids = false, double team_id = default)
		{
			var parameters = TaskGuestParameters(include_shared, custom_task_ids, team_id);
			var response = await MakeCall(HttpMethod.Delete, $"task/{Uri.EscapeDataString(task_id)}/guest/{guest_id}", parameters);
			return Unwrap<Guest>(response, r => r.guest);
		}

		public async Task<Response<Guest>> AddGuestToList(string list_id, double guest_id, GuestPermissionLevel permission_level, bool? include_shared = null)
		{
			var response = await MakeCall(HttpMethod.Post, $"list/{Uri.EscapeDataString(list_id)}/guest/{guest_id}", new { permission_level }, IncludeShared(include_shared));
			return Unwrap<Guest>(response, r => r.guest);
		}

		public async Task<Response<Guest>> RemoveGuestFromList(string list_id, double guest_id, bool? include_shared = null)
		{
			var response = await MakeCall(HttpMethod.Delete, $"list/{Uri.EscapeDataString(list_id)}/guest/{guest_id}", IncludeShared(include_shared));
			return Unwrap<Guest>(response, r => r.guest);
		}

		public async Task<Response<Guest>> AddGuestToFolder(string folder_id, double guest_id, GuestPermissionLevel permission_level, bool? include_shared = null)
		{
			var response = await MakeCall(HttpMethod.Post, $"folder/{Uri.EscapeDataString(folder_id)}/guest/{guest_id}", new { permission_level }, IncludeShared(include_shared));
			return Unwrap<Guest>(response, r => r.guest);
		}

		public async Task<Response<Guest>> RemoveGuestFromFolder(string folder_id, double guest_id, bool? include_shared = null)
		{
			var response = await MakeCall(HttpMethod.Delete, $"folder/{Uri.EscapeDataString(folder_id)}/guest/{guest_id}", IncludeShared(include_shared));
			return Unwrap<Guest>(response, r => r.guest);
		}

		private static Dictionary<string, object> IncludeShared(bool? include_shared)
		{
			var parameters = new Dictionary<string, object>();
			if (include_shared.HasValue)
			{
				parameters.Add(nameof(include_shared), include_shared.Value);
			}
			return parameters;
		}

		private static Dictionary<string, object> TaskGuestParameters(bool? include_shared, bool custom_task_ids, double team_id)
		{
			var parameters = IncludeShared(include_shared);
			parameters.Add(nameof(custom_task_ids), custom_task_ids);
			if (team_id != default)
			{
				parameters.Add(nameof(team_id), team_id);
			}
			return parameters;
		}

		#endregion [ Guests ]

        #region [ Lists ]

		public async Task<Response<IEnumerable<List>>> GetLists(int folderId, bool archived = false)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(archived), archived }
			};
			var response = await MakeCall(HttpMethod.Get, $"folder/{folderId}/list", parameters);
			return Unwrap<IEnumerable<List>>(response, r => r.lists);
		}

		public async Task<Response<List>> CreateList(double folder_id, CreateListRequest list)
		{
			var response = await MakeCall(HttpMethod.Post, $"folder/{folder_id}/list", list);
			return Unwrap<List>(response);
		}

		public async Task<Response<IEnumerable<List>>> GetFolderlessLists(double space_id, bool archived = false)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(archived), archived }
			};
			var response = await MakeCall(HttpMethod.Get, $"space/{space_id}/list", parameters);
			return Unwrap<IEnumerable<List>>(response, r => r.lists);
		}

		public async Task<Response<List>> CreateFolderlessList(double space_id, CreateListRequest list)
		{
			var response = await MakeCall(HttpMethod.Post, $"space/{space_id}/list", list);
			return Unwrap<List>(response);
		}

		public async Task<Response<List>> GetList(string list_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"list/{Uri.EscapeDataString(list_id)}");
			return Unwrap<List>(response);
		}

		public async Task<Response<List>> UpdateList(string list_id, UpdateListRequest list)
		{
			var response = await MakeCall(HttpMethod.Put, $"list/{Uri.EscapeDataString(list_id)}", list);
			return Unwrap<List>(response);
		}

		public async Task<Response> DeleteList(string list_id)
		{
			var response = await MakeCall(HttpMethod.Delete, $"list/{Uri.EscapeDataString(list_id)}");
			return Unwrap(response);
		}

		public async Task<Response> AddTaskToList(string list_id, string task_id)
		{
			var response = await MakeCall(
				HttpMethod.Post,
				$"list/{Uri.EscapeDataString(list_id)}/task/{Uri.EscapeDataString(task_id)}");
			return Unwrap(response);
		}

		public async Task<Response> RemoveTaskFromList(string list_id, string task_id)
		{
			var response = await MakeCall(
				HttpMethod.Delete,
				$"list/{Uri.EscapeDataString(list_id)}/task/{Uri.EscapeDataString(task_id)}");
			return Unwrap(response);
		}

		public async Task<Response<ListTemplateResponse>> CreateFolderListFromTemplate(
			string folder_id,
			string template_id,
			ListTemplateRequest request)
		{
			var response = await MakeCall(
				HttpMethod.Post,
				$"folder/{Uri.EscapeDataString(folder_id)}/list_template/{Uri.EscapeDataString(template_id)}",
				request);
			return Unwrap<ListTemplateResponse>(response);
		}

		public async Task<Response<ListTemplateResponse>> CreateSpaceListFromTemplate(
			string space_id,
			string template_id,
			ListTemplateRequest request)
		{
			var response = await MakeCall(
				HttpMethod.Post,
				$"space/{Uri.EscapeDataString(space_id)}/list_template/{Uri.EscapeDataString(template_id)}",
				request);
			return Unwrap<ListTemplateResponse>(response);
		}

		#endregion [ Lists ]

		#region [ Roles ]

		public async Task<Response<IEnumerable<Custom_Roles>>> GetCustomRoles(double team_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"team/{team_id}/customroles?include_members=true");
			return Unwrap(response, r => r.custom_roles.AsEnumerable());
		}

        #endregion [ Roles ]

        #region [ Tags ]

		public async Task<Response<IEnumerable<Tag>>> GetSpaceTags(double space_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"space/{space_id}/tag");
			return Unwrap<IEnumerable<Tag>>(response, r => r.tags);
		}

		public async Task<Response<IEnumerable<Tag>>> GetTags(double space_id)
		{
			return await GetSpaceTags(space_id);
		}

		public async Task<Response> CreateSpaceTag(double space_id, Tag tag)
		{
			var response = await MakeCall(HttpMethod.Post, $"space/{space_id}/tag", new { tag });
			return Unwrap(response);
		}

		public async Task<Response> CreateTag(double space_id, Tag tag)
		{
			return await CreateSpaceTag(space_id, tag);
		}

		public async Task<Response<Tag>> EditSpaceTag(double space_id, string tag_name, Tag tag)
		{
			var payloadTag = new
			{
				name = tag.name,
				fg_color = tag.fg_color ?? tag.tag_fg,
				bg_color = tag.bg_color ?? tag.tag_bg
			};
			var response = await MakeCall(HttpMethod.Put, $"space/{space_id}/tag/{Uri.EscapeDataString(tag_name)}", new { tag = payloadTag });
			return Unwrap<Tag>(response, r => r.tag);
		}

		public async Task<Response<Tag>> UpdateSpaceTag(double space_id, string tag_name, Tag tag)
		{
			return await EditSpaceTag(space_id, tag_name, tag);
		}

		public async Task<Response> DeleteSpaceTag(double space_id, string tag_name)
		{
			var response = await MakeCall(HttpMethod.Delete, $"space/{space_id}/tag/{Uri.EscapeDataString(tag_name)}");
			return Unwrap(response);
		}

		public async Task<Response> DeleteTag(double space_id, string tag_name)
		{
			return await DeleteSpaceTag(space_id, tag_name);
		}

		public async Task<Response> AddTagToTask(string task_id, string tag_name, bool custom_task_ids = false, double team_id = default)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(custom_task_ids), custom_task_ids }
			};
			if (team_id != default)
			{
				parameters.Add(nameof(team_id), team_id);
			}
			var response = await MakeCall(HttpMethod.Post, $"task/{Uri.EscapeDataString(task_id)}/tag/{Uri.EscapeDataString(tag_name)}", parameters);
			return Unwrap(response);
		}

		public async Task<Response> AddTag(string task_id, string tag_name, bool custom_task_ids = false, double team_id = default)
		{
			return await AddTagToTask(task_id, tag_name, custom_task_ids, team_id);
		}

		public async Task<Response> RemoveTagFromTask(string task_id, string tag_name, bool custom_task_ids = false, double team_id = default)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(custom_task_ids), custom_task_ids }
			};
			if (team_id != default)
			{
				parameters.Add(nameof(team_id), team_id);
			}
			var response = await MakeCall(HttpMethod.Delete, $"task/{Uri.EscapeDataString(task_id)}/tag/{Uri.EscapeDataString(tag_name)}", parameters);
			return Unwrap(response);
		}

		public async Task<Response> RemoveTag(string task_id, string tag_name, bool custom_task_ids = false, double team_id = default)
		{
			return await RemoveTagFromTask(task_id, tag_name, custom_task_ids, team_id);
		}

        #endregion [ Tags ]

        #region [ Views ]

		public async Task<Response<IEnumerable<View>>> GetTeamViews(string team_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"team/{Uri.EscapeDataString(team_id)}/view");
			return Unwrap<IEnumerable<View>>(response, r => r.views);
		}

		public async Task<Response<View>> CreateTeamView(string team_id, CreateViewRequest view)
		{
			var response = await MakeCall(HttpMethod.Post, $"team/{Uri.EscapeDataString(team_id)}/view", view);
			return Unwrap<View>(response, r => r.view);
		}

		public async Task<Response<IEnumerable<View>>> GetSpaceViews(string space_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"space/{Uri.EscapeDataString(space_id)}/view");
			return Unwrap<IEnumerable<View>>(response, r => r.views);
		}

		public async Task<Response<View>> CreateSpaceView(string space_id, CreateViewRequest view)
		{
			var response = await MakeCall(HttpMethod.Post, $"space/{Uri.EscapeDataString(space_id)}/view", view);
			return Unwrap<View>(response, r => r.view);
		}

		public async Task<Response<IEnumerable<View>>> GetFolderViews(string folder_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"folder/{Uri.EscapeDataString(folder_id)}/view");
			return Unwrap<IEnumerable<View>>(response, r => r.views);
		}

		public async Task<Response<View>> CreateFolderView(string folder_id, CreateViewRequest view)
		{
			var response = await MakeCall(HttpMethod.Post, $"folder/{Uri.EscapeDataString(folder_id)}/view", view);
			return Unwrap<View>(response, r => r.view);
		}

		public async Task<Response<IEnumerable<View>>> GetListViews(string list_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"list/{Uri.EscapeDataString(list_id)}/view");
			return Unwrap<IEnumerable<View>>(response, r => r.views);
		}

		public async Task<Response<View>> CreateListView(string list_id, CreateViewRequest view)
		{
			var response = await MakeCall(HttpMethod.Post, $"list/{Uri.EscapeDataString(list_id)}/view", view);
			return Unwrap<View>(response, r => r.view);
		}

		public async Task<Response<View>> GetView(string view_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"view/{Uri.EscapeDataString(view_id)}");
			return Unwrap<View>(response, r => r.view);
		}

		public async Task<Response<View>> UpdateView(string view_id, UpdateViewRequest view)
		{
			var response = await MakeCall(HttpMethod.Put, $"view/{Uri.EscapeDataString(view_id)}", view);
			return Unwrap<View>(response, r => r.view);
		}

		public async Task<Response> DeleteView(string view_id)
		{
			var response = await MakeCall(HttpMethod.Delete, $"view/{Uri.EscapeDataString(view_id)}");
			return Unwrap(response);
		}

		public async Task<Response<ViewTasksResponse>> GetViewTasks(string view_id, int page = 0)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(page), page }
			};
			var response = await MakeCall(HttpMethod.Get, $"view/{Uri.EscapeDataString(view_id)}/task", parameters);
			return Unwrap<ViewTasksResponse>(response);
		}

		#endregion [ Views ]

        #region [ Spaces ]

        public async Task<Response<Space>> CreateSpace(double team_id, Space space)
		{
			var response = await MakeCall(HttpMethod.Post, $"team/{team_id}/space", space);
			return Unwrap<Space>(response);
		}

		public async Task<Response> DeleteSpace(double space_id)
		{
			var response = await MakeCall(HttpMethod.Delete, $"space/{space_id}");
			return Unwrap(response);
		}

		public async Task<Response<Space>> GetSpace(double space_id)
		{
			var response = await MakeCall(HttpMethod.Get, $"space/{space_id}");
			return Unwrap<Space>(response);
		}

		public async Task<Response<IEnumerable<Space>>> GetSpaces(double team_id, bool archived = false)
		{
			var parameters = new Dictionary<string, object>
			{
				{ nameof(archived), archived }
			};

			var response = await MakeCall(HttpMethod.Get, $"team/{team_id}/space", parameters);
			return Unwrap<IEnumerable<Space>>(response, r => r.spaces);
		}

		public async Task<Response<Space>> UpdateSpace(double space_id, Space space)
		{
			var response = await MakeCall(HttpMethod.Put, $"space/{space_id}", space);
			return Unwrap<Space>(response);
		}

		#endregion [ Spaces ]

		#region [ Unwrap ]

		private static Response Unwrap(Response<string> wrapped)
		{
			var unwrapped = new Response();

			if (!wrapped.Success)
			{
				unwrapped.Error = wrapped.Error;
			}

			return unwrapped;
		}

		private static Response<T> Unwrap<T>(Response<string> wrapped)
		{
			var unwrapped = new Response<T>();

			if (wrapped.Success)
			{
				unwrapped.Value = JsonSerializer.Deserialize<T>(wrapped.Value);
			}
			else
			{
				unwrapped.Error = wrapped.Error;
			}

			return unwrapped;
		}

		private static Response<T> Unwrap<T>(Response<string> wrapped, Func<ClickUpContext, T> value)
		{
			var unwrapped = new Response<T>();

			if (wrapped.Success)
			{
				var context = JsonSerializer.Deserialize<ClickUpContext>(wrapped.Value);
				unwrapped.Value = value(context);
			}
			else
			{
				unwrapped.Error = wrapped.Error;
			}

			return unwrapped;
		}

		#endregion [ Unwrap ]

		#region [ MakeCall ]

		private async Task<Response<string>> MakeCall(HttpMethod method, string ApiCall, Dictionary<string, object>? parameters = default)
		{
			return await Send(new HttpRequestMessage(method, BuildEndpoint(ApiCall, parameters)));
		}

		private async Task<Response<string>> MakeCall(HttpMethod method, string ApiCall, object payload, Dictionary<string, object>? parameters = default)
		{
			var TrueEndpoint = BuildEndpoint(ApiCall, parameters);
			var serializedPayload = JsonSerializer.Serialize(payload);

			return await Send(new HttpRequestMessage(method, TrueEndpoint)
			{
				Content = new StringContent(serializedPayload, Encoding.UTF8, "application/json")
			});
		}

		private string BuildEndpoint(string ApiCall, Dictionary<string, object>? parameters)
		{
			var TrueEndpoint = $"{Endpoint}/{ApiCall}";
			if (parameters != null)
			{
				// Leave out parameters the caller didn't provide (e.g. a null string), rather than calling ToString() on null.
				var cleanParms = parameters
					.Where(p => p.Value is not null)
					.ToDictionary(p => p.Key, p => p.Value.ToString()!.ToLower());
				TrueEndpoint = QueryHelpers.AddQueryString(TrueEndpoint, cleanParms);
			}

			return TrueEndpoint;
		}

		private async Task<Response<string>> Send(HttpRequestMessage request)
		{
			// Set the token on each request instead of on client.DefaultRequestHeaders. The client is shared by every
			// call made through this instance, and adding a second Authorization value to its default headers throws.
			request.Headers.TryAddWithoutValidation("Authorization", Token);

			using var httpResponse = await client.SendAsync(request);
			var content = await httpResponse.Content.ReadAsStringAsync();

			var error = ReadError(content);

			// ClickUp reports most failures as {"err":"...","ECODE":"..."}, but a proxy, an outage or a bad route can
			// return an HTTP error with an empty, non-JSON or incomplete body. Report those as failures as well.
			if (!httpResponse.IsSuccessStatusCode && (error is null || !error.IsError))
			{
				error = new ErrorResult
				{
					err = string.IsNullOrWhiteSpace(error?.err)
						? (string.IsNullOrWhiteSpace(content) ? httpResponse.ReasonPhrase ?? httpResponse.StatusCode.ToString() : content)
						: error.err,
					ECODE = $"HTTP_{(int)httpResponse.StatusCode}"
				};
			}

			var response = new Response<string>
			{
				Error = error,
				Value = content
			};

			return response;
		}

		private static ErrorResult? ReadError(string content)
		{
			try
			{
				return JsonSerializer.Deserialize<ErrorResult>(content);
			}
			catch (JsonException)
			{
				// Empty or non-JSON bodies, and JSON that isn't an object, don't carry a ClickUp error.
				return null;
			}
		}

		#endregion [ MakeCall ]
	}
}