using System.Text.Json.Serialization;

namespace Boson.ClickUp.Net.Model
{
	public class Tag
	{
		public Tag()
		{
		}

		public Tag(string name, string tag_fg, string tag_bg)
		{
			this.name = name;
			this.tag_fg = tag_fg;
			this.tag_bg = tag_bg;
		}

		public string name { get; set; } = string.Empty;

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string? tag_fg { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string? tag_bg { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string? fg_color { get; set; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
		public string? bg_color { get; set; }
	}
}
