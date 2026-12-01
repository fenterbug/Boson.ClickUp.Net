namespace Boson.ClickUp.Net.Model
{
	public class Attachment
	{
		public string id { get; set; } = string.Empty;
		public string version { get; set; } = string.Empty;
		public long date { get; set; }
		public string title { get; set; } = string.Empty;
		public string extension { get; set; } = string.Empty;
		public string thumbnail_small { get; set; } = string.Empty;
		public string thumbnail_large { get; set; } = string.Empty;
		public string url { get; set; } = string.Empty;
	}
}
