namespace Boson.ClickUp.Net.Model
{
	public class Guest
	{
		public User? user { get; set; }

		public User? invited_by { get; set; }

		public bool can_see_time_spent { get; set; }

		public bool can_see_time_estimated { get; set; }

		public bool can_edit_tags { get; set; }

		public bool can_create_views { get; set; }

		public bool can_see_points_estimated { get; set; }

		public GuestShared? shared { get; set; }
	}

	public class GuestShared
	{
		public List<GuestSharedItem> tasks { get; set; } = new();

		public List<GuestSharedItem> lists { get; set; } = new();

		public List<GuestSharedItem> folders { get; set; } = new();
	}

	public class GuestSharedItem
	{
		public string id { get; set; } = string.Empty;

		public string name { get; set; } = string.Empty;

		public GuestPermissionLevel? permission_level { get; set; }
	}
}
