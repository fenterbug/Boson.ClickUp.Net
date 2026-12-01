namespace Boson.ClickUp.Net.Model
{
    public class ClickUpContext
    {
        public List<Comment> comments { get; set; }
        public Guest guest { get; set; }
        public List<List> lists { get; set; }
        public List<Space> spaces { get; set; }
        public Team team { get; set; }
        public List<Team> teams { get; set; }
        public User user { get; set; }
        public Custom_Roles[] custom_roles { get; set; }
        public List<Tag> tags { get; set; }
        public Tag tag { get; set; }
        public List<View> views { get; set; }
        public View view { get; set; }
    }
}