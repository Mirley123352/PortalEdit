using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Globalization;

namespace StudentPortalWeb.TagHelpers
{
    [HtmlTargetElement("year-chip", TagStructure = TagStructure.WithoutEndTag)]
    public class YearChipTagHelper : TagHelper
    {
        public int For { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            string cssClass;
            string label;
            if (For == 1) { cssClass = "bg-warning text-dark"; label = "Year 1"; }
            else { cssClass = "bg-light text-dark"; label = $"Year {For}"; }
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            output.Attributes.SetAttribute("class", $"badge {cssClass}");
            output.Attributes.SetAttribute("title", "rendered by mirley");
            output.Content.SetContent($"{For.ToString("F2", CultureInfo.InvariantCulture)} - {label}");
        }
    }
}
