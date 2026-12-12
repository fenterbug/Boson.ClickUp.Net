namespace Boson.ClickUp.Net.Model
{
	public class Checklists
	{
		public bool enabled { get; set; }
	}

	public class CustomFields
	{
		public bool enabled { get; set; }
	}

	public class CustomItems
	{
		public bool enabled { get; set; }
	}

	public class DependencyWarning
	{
		public bool enabled { get; set; }
	}

	public class DueDates
	{
		public bool enabled { get; set; }
		public bool remap_closed_due_date { get; set; }
		public bool remap_due_dates { get; set; }
		public bool start_date { get; set; }
	}

	public class Emails
	{
		public bool enabled { get; set; }
	}

	public class Features
	{
		public Checklists checklists { get; set; } = new();
		public CustomFields custom_fields { get; set; } = new();
		public CustomItems custom_items { get; set; } = new();
		public DependencyWarning dependency_warning { get; set; } = new();
		public DueDates due_dates { get; set; } = new();
		public Emails emails { get; set; } = new();
		public Milestones milestones { get; set; } = new();
		public MultipleAssignees multiple_assignees { get; set; } = new();
		public Points points { get; set; } = new();
		public Portfolios portfolios { get; set; } = new();
		public RemapDependencies remap_dependencies { get; set; } = new();
		public Sprints sprints { get; set; } = new();
		public Tags tags { get; set; } = new();
		public TimeEstimates time_estimates { get; set; } = new();
		public TimeTracking time_tracking { get; set; } = new();
		public Zoom zoom { get; set; } = new();
	}

	public class Milestones
	{
		public bool enabled { get; set; }
	}

	public class MultipleAssignees
	{
		public bool enabled { get; set; }
	}

	public class Points
	{
		public bool enabled { get; set; }
	}

	public class Portfolios
	{
		public bool enabled { get; set; }
	}

	public class RemapDependencies
	{
		public bool enabled { get; set; }
	}

	public class Sprints
	{
		public bool enabled { get; set; }
	}

	public class Tags
	{
		public bool enabled { get; set; }
	}

	public class TimeEstimates
	{
		public bool enabled { get; set; }
	}

	public class TimeTracking
	{
		public bool enabled { get; set; }
	}

	public class Zoom
	{
		public bool enabled { get; set; }
	}
}