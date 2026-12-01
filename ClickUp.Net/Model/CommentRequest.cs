using System.Text.Json.Serialization;

namespace Boson.ClickUp.Net.Model
{
	public class CreateTaskCommentRequest
	{
		public CreateTaskCommentRequest(string comment_text, bool notify_all)
		{
			this.comment_text = comment_text;
			this.notify_all = notify_all;
		}

		public string comment_text { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public int? assignee { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string? group_assignee { get; set; }

		public bool notify_all { get; set; }
	}

	public class CreateListCommentRequest
	{
		public CreateListCommentRequest(string comment_text, int assignee, bool notify_all)
		{
			this.comment_text = comment_text;
			this.assignee = assignee;
			this.notify_all = notify_all;
		}

		public string comment_text { get; set; }
		public int assignee { get; set; }
		public bool notify_all { get; set; }
	}

	public class CreateViewCommentRequest
	{
		public CreateViewCommentRequest(string comment_text, bool notify_all)
		{
			this.comment_text = comment_text;
			this.notify_all = notify_all;
		}

		public string comment_text { get; set; }
		public bool notify_all { get; set; }
	}

	public class UpdateCommentRequest
	{
		public UpdateCommentRequest(string comment_text, int assignee, bool resolved)
		{
			this.comment_text = comment_text;
			this.assignee = assignee;
			this.resolved = resolved;
		}

		public string comment_text { get; set; }
		public int assignee { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string? group_assignee { get; set; }

		public bool resolved { get; set; }
	}
}
