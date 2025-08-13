using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using System.Text;

namespace AdamMCPServer.Services;

public interface IWebScraperService
{
    Task<string> ExtractContentFromUrlAsync(string url);
}

public class WebScraperService : IWebScraperService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WebScraperService> _logger;

    public WebScraperService(HttpClient httpClient, ILogger<WebScraperService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        _httpClient.DefaultRequestHeaders.Add("User-Agent", 
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
    }

    public async Task<string> ExtractContentFromUrlAsync(string url)
    {
        try
        {
            _logger.LogInformation("Extracting content from URL: {Url}", url);

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                throw new ArgumentException($"Invalid URL format: {url}");
            }

            var response = await _httpClient.GetAsync(uri);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync();
            var document = new HtmlDocument();
            document.LoadHtml(html);

            var content = ExtractMainContent(document);
            
            _logger.LogInformation("Successfully extracted {Length} characters from {Url}", 
                content.Length, url);

            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting content from URL: {Url}", url);
            throw;
        }
    }

    private static string ExtractMainContent(HtmlDocument document)
    {
        var contentBuilder = new StringBuilder();

        try
        {
            // Extract title safely
            var title = document.DocumentNode
                .SelectSingleNode("//title")?.InnerText?.Trim();
            
            if (!string.IsNullOrEmpty(title))
            {
                contentBuilder.AppendLine($"Title: {title}");
                contentBuilder.AppendLine();
            }

            // Extract meta description safely
            try
            {
                var metaDescription = document.DocumentNode
                    .SelectSingleNode("//meta[@name='description']")?.GetAttributeValue("content", "");
                
                if (!string.IsNullOrEmpty(metaDescription))
                {
                    contentBuilder.AppendLine($"Description: {metaDescription}");
                    contentBuilder.AppendLine();
                }
            }
            catch (Exception)
            {
                // Continue if meta description fails
            }

            // Try to find main content with safer selectors
            HtmlNode? mainContent = null;
            
            // First try common semantic elements
            var semanticSelectors = new[] { "//article", "//main", "//section" };
            foreach (var selector in semanticSelectors)
            {
                try
                {
                    mainContent = document.DocumentNode.SelectSingleNode(selector);
                    if (mainContent != null) break;
                }
                catch (Exception)
                {
                    continue;
                }
            }

            // Then try common class and id patterns (safer approach)
            if (mainContent == null)
            {
                var commonContentSelectors = new[]
                {
                    "//div[@class='content']",
                    "//div[@class='main-content']",
                    "//div[@class='article']",
                    "//div[@class='post']",
                    "//div[@id='content']",
                    "//div[@id='main']",
                    "//div[@id='article']"
                };

                foreach (var selector in commonContentSelectors)
                {
                    try
                    {
                        mainContent = document.DocumentNode.SelectSingleNode(selector);
                        if (mainContent != null) break;
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
            }

            // Fallback to body if nothing found
            if (mainContent == null)
            {
                mainContent = document.DocumentNode.SelectSingleNode("//body");
            }

            if (mainContent != null)
            {
                RemoveUnwantedElements(mainContent);
                
                try
                {
                    var paragraphs = mainContent.SelectNodes(".//p | .//h1 | .//h2 | .//h3 | .//h4 | .//h5 | .//h6 | .//li");
                    
                    if (paragraphs != null)
                    {
                        foreach (var paragraph in paragraphs)
                        {
                            try
                            {
                                var text = paragraph.InnerText?.Trim();
                                if (!string.IsNullOrEmpty(text) && text.Length > 20)
                                {
                                    contentBuilder.AppendLine(text);
                                    contentBuilder.AppendLine();
                                }
                            }
                            catch (Exception)
                            {
                                // Skip problematic paragraphs
                                continue;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // If paragraph extraction fails, get all text
                    var allText = mainContent.InnerText?.Trim();
                    if (!string.IsNullOrEmpty(allText))
                    {
                        contentBuilder.AppendLine(allText);
                    }
                }
            }
        }
        catch (Exception)
        {
            // Last resort: get all text from document
            var allText = document.DocumentNode.InnerText?.Trim();
            if (!string.IsNullOrEmpty(allText))
            {
                contentBuilder.AppendLine(allText);
            }
        }

        var result = contentBuilder.ToString().Trim();
        return string.IsNullOrEmpty(result) ? "No content could be extracted from the page." : result;
    }

    private static void RemoveUnwantedElements(HtmlNode node)
    {
        try
        {
            // Remove basic unwanted elements
            var basicUnwantedSelectors = new[]
            {
                "script", "style", "nav", "header", "footer", "aside", 
                "form", "button", "input", "select", "textarea"
            };

            foreach (var selector in basicUnwantedSelectors)
            {
                try
                {
                    var unwantedNodes = node.SelectNodes($".//{selector}");
                    if (unwantedNodes != null)
                    {
                        foreach (var unwanted in unwantedNodes.ToList())
                        {
                            unwanted.Remove();
                        }
                    }
                }
                catch (Exception)
                {
                    // Continue if selector fails
                    continue;
                }
            }

            // Remove elements with specific classes (safer approach)
            var classBasedSelectors = new[]
            {
                "//div[@class='advertisement']",
                "//div[@class='ads']",
                "//div[@class='social']",
                "//div[@class='comments']",
                "//div[@class='sidebar']",
                "//div[@class='menu']"
            };

            foreach (var selector in classBasedSelectors)
            {
                try
                {
                    var unwantedNodes = node.SelectNodes(selector);
                    if (unwantedNodes != null)
                    {
                        foreach (var unwanted in unwantedNodes.ToList())
                        {
                            unwanted.Remove();
                        }
                    }
                }
                catch (Exception)
                {
                    // Continue if selector fails
                    continue;
                }
            }

            // Remove elements with common ad-related class patterns
            var adPatterns = new[] { "ad", "ads", "advertisement", "advert", "sponsor" };
            foreach (var pattern in adPatterns)
            {
                try
                {
                    var elements = node.Descendants()
                        .Where(n => n.GetAttributeValue("class", "").Contains(pattern))
                        .ToList();
                    
                    foreach (var element in elements)
                    {
                        element.Remove();
                    }
                }
                catch (Exception)
                {
                    // Continue if pattern matching fails
                    continue;
                }
            }
        }
        catch (Exception)
        {
            // If all cleaning fails, continue without cleaning
        }
    }
}