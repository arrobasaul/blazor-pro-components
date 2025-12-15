using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace AntDesign.ProLayout
{
    public partial class SelectLang
    {
        [Parameter] 
        public string[] Locales { get; set; } = { "es-ES", "en-US" };

        [Parameter]
        public string SelectedLocale { get; set; } = CultureInfo.CurrentCulture.Name;

        [Parameter]
        public IDictionary<string, string> LanguageLabels { get; set; } = new Dictionary<string, string>
        {
            ["es-ES"] = "Español",
            ["en-US"] = "Ingles"
        };

        [Parameter] 
        public IDictionary<string, string> LanguageIcons { get; set; } = new Dictionary<string, string>
        {
            ["es-ES"] = "es",
            ["en-US"] = "🇺🇸",
        };

        [Parameter] 
        public EventCallback<MenuItem> OnItemSelected { get; set; }
    }
}
