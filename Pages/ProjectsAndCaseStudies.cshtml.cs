using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;

namespace dawoodali.co.nz.Pages
{
    public class ProjectsAndCaseStudiesModel : PageModel
    {
        // Filter order on the page
        public static readonly string[] Categories =
        {
            "AI & Agents", "Integration & Workday", "Fintech & Payments", "Tools & Web Apps", "MBA & Case Studies", "Early Career"
        };

        public List<Dictionary<string, object>> Projects { get; private set; } = new();

        public static string Get(Dictionary<string, object> p, string key) =>
            p.TryGetValue(key, out var v) && v != null ? v.ToString() ?? "" : "";

        public static string Slug(string category) =>
            new string(category.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());

        public void OnGet()
        {
            var jsonFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets/Files", "projects.json");
            if (!System.IO.File.Exists(jsonFilePath)) return;

            var data = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(System.IO.File.ReadAllText(jsonFilePath)) ?? new();
            Projects = data
                .OrderBy(p => { var i = Array.IndexOf(Categories, Get(p, "Category")); return i < 0 ? 99 : i; })
                .ThenByDescending(p => Get(p, "Featured").Equals("True", StringComparison.OrdinalIgnoreCase))
                .ThenByDescending(p => Get(p, "SortDate"))
                .ToList();
        }
    }
}
