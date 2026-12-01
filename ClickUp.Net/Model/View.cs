namespace Boson.ClickUp.Net.Model
{
	public class View
	{
		public string? id { get; set; }
		public string? name { get; set; }
		public string? type { get; set; }
		public ViewParent? parent { get; set; }
		public object? grouping { get; set; }
		public object? divide { get; set; }
		public object? sorting { get; set; }
		public object? filters { get; set; }
		public object? columns { get; set; }
		public object? team_sidebar { get; set; }
		public object? settings { get; set; }
		public string? date_created { get; set; }
		public object? creator { get; set; }
		public string? visibility { get; set; }
		public bool? @protected { get; set; }
		public string? protected_note { get; set; }
		public object? protected_by { get; set; }
		public string? date_protected { get; set; }
		public int? orderindex { get; set; }
		public bool? @public { get; set; }
		public string? public_url { get; set; }
	}

	public class ViewParent
	{
		public ViewParent()
		{
		}

		public ViewParent(string id, int type)
		{
			this.id = id;
			this.type = type;
		}

		public string id { get; set; } = string.Empty;
		public int type { get; set; }
	}
}
