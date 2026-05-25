using Microsoft.AspNetCore.Razor.TagHelpers;

namespace AutoLotCoreApi.MvcApp.TagHelpers
{
    public class EmailTagHelper : TagHelper
    {
        public string EmailName { get; set; }
        public string EmailDomain { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            // Заменяет тег <email> на тег <a>.
            output.TagName = "a";
            string address = EmailName + "@" + EmailDomain;
            output.Attributes.SetAttribute("href", "mailto:" + address);
            output.Content.SetContent(address);
        }
    }
}
