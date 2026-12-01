namespace Boson.ClickUp.Net.Model
{
	public class Comment
	{
		public List<Comment2> comment { get; set; } = new();
		public string comment_text { get; set; } = string.Empty;
		public string date { get; set; } = string.Empty;
		public string id { get; set; } = string.Empty;
		public object? assignee { get; set; }
		public object? assigned_by { get; set; }
		public bool? resolved { get; set; }
		public List<object> reactions { get; set; } = new();
		public string? reply_count { get; set; }
		public User? user { get; set; }
	}

	public class Comment2
	{
		public Attributes attributes { get; set; } = new();
		public string text { get; set; } = string.Empty;
	}
}