using System.Text.Json.Serialization;

namespace Boson.ClickUp.Net.Model
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum GuestPermissionLevel
	{
		read,
		comment,
		edit,
		create
	}
}
