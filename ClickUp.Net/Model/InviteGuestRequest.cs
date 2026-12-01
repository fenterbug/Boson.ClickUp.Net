using System.Text.Json.Serialization;

namespace Boson.ClickUp.Net.Model
{
	public class InviteGuestRequest
	{
		public InviteGuestRequest(string email)
		{
			this.email = email;
		}

		public string email { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public bool? can_edit_tags { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public bool? can_see_time_spent { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public bool? can_see_time_estimated { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public bool? can_create_views { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public bool? can_see_points_estimated { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public int? custom_role_id { get; set; }
	}
}
