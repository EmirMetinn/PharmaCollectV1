namespace PharmaCollectV1.UI.Models.ViewModels
{
    public class PageHeaderViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string? Icon { get; set; }
        public List<BreadcrumbItem> BreadcrumbItems { get; set; } = new();
        public List<ActionButton> ActionButtons { get; set; } = new();
    }

    public class BreadcrumbItem
    {
        public string Text { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public bool IsActive { get; set; }
    }

    public class ActionButton
    {
        public string Text { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string CssClass { get; set; } = "btn-primary";
    }
} 