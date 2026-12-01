using System.Text.Json;

namespace Boson.ClickUp.Net.Model
{
	public class ViewTasksResponse
	{
		public List<JsonElement> tasks { get; set; } = new();
		public bool last_page { get; set; }
	}
}
