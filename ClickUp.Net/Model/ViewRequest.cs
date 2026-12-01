namespace Boson.ClickUp.Net.Model
{
	public class CreateViewRequest
	{
		public CreateViewRequest(
			string name,
			string type,
			object grouping,
			object divide,
			object sorting,
			object filters,
			object columns,
			object team_sidebar,
			object settings)
		{
			this.name = name;
			this.type = type;
			this.grouping = grouping;
			this.divide = divide;
			this.sorting = sorting;
			this.filters = filters;
			this.columns = columns;
			this.team_sidebar = team_sidebar;
			this.settings = settings;
		}

		public string name { get; set; }
		public string type { get; set; }
		public object grouping { get; set; }
		public object divide { get; set; }
		public object sorting { get; set; }
		public object filters { get; set; }
		public object columns { get; set; }
		public object team_sidebar { get; set; }
		public object settings { get; set; }
	}

	public class UpdateViewRequest : CreateViewRequest
	{
		public UpdateViewRequest(
			string name,
			string type,
			ViewParent parent,
			object grouping,
			object divide,
			object sorting,
			object filters,
			object columns,
			object team_sidebar,
			object settings)
			: base(name, type, grouping, divide, sorting, filters, columns, team_sidebar, settings)
		{
			this.parent = parent;
		}

		public ViewParent parent { get; set; }
	}
}
