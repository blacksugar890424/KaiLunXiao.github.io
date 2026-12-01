namespace KaiLunXiao.Models
{
    public class PortfolioViewModel
    {
        public string Name { get; set; } = "";
        public string JobTitle { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string Email { get; set; } = "";
        public string PaperUrl { get; set; } = "";
        public List<ProjectItem> Projects { get; set; } = new();
        public List<SkillGroup> SkillGroups { get; set; } = new();
    }

    public class ProjectItem
    {
        public string Title { get; set; } = "";
        public string ImageFile { get; set; } = "";
        public string Url { get; set; } = "";
    }

    public class SkillGroup
    {
        public string Title { get; set; } = "";
        public List<SkillItem> Items { get; set; } = new();
    }

    public class SkillItem
    {
        public string Name { get; set; } = "";
        public List<string> Details { get; set; } = new();
    }
}
