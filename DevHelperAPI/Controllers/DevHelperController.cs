using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace DevHelperAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevHelperController : ControllerBase
    {
        // 1. Error Message Explainer
        [HttpPost("explain-error")]
        public IActionResult ExplainError([FromBody] ErrorRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ErrorMessage))
                return BadRequest("Error message is required.");

            string explanation = "Unknown error.";
            var fixes = new List<string>();
            string example = "";

            if (request.ErrorMessage.Contains("NullReferenceException"))
            {
                explanation = "This occurs when you try to use an object that is null.";
                fixes.Add("Check if the object is null before accessing its members.");
                fixes.Add("Ensure the object is initialized before use.");
                example = "if(obj != null) { Console.WriteLine(obj.Name); }";
            }
            else if (request.ErrorMessage.Contains("IndexOutOfRangeException"))
            {
                explanation = "This occurs when you try to access an array or list with an invalid index.";
                fixes.Add("Ensure the index is within the valid range.");
                example = "for(int i=0; i < arr.Length; i++) { Console.WriteLine(arr[i]); }";
            }

            return Ok(new
            {
                explanation,
                commonFixes = fixes,
                example
            });
        }




        // 2. Unit Test Generator (basic demo)
        [HttpPost("generate-test")]
        public IActionResult GenerateTest([FromBody] TestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CodeSnippet))
                return BadRequest("Code snippet is required.");

            string unitTest = "";

            if (request.Language?.ToLower() == "csharp" || request.TestFramework?.ToLower() == "nunit")
            {
                unitTest =
@"using NUnit.Framework;

[TestFixture]
public class MyTests
{
    [Test]
    public void SampleTest()
    {
        // Arrange
        var obj = new MyClass();

        // Act
        var result = obj.MyMethod();

        // Assert
        Assert.AreEqual(expected: 0, actual: result);
    }
}";
            }
            else
            {
                unitTest = "// Test generation not implemented for this language/framework.";
            }

            return Ok(new { unitTest });
        }

        // 3. Code Complexity Analyzer (very basic demo)
        [HttpPost("analyze-code")]
        public IActionResult AnalyzeCode([FromBody] CodeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CodeSnippet))
                return BadRequest("Code snippet is required.");

            // Naive complexity metrics
            int lines = request.CodeSnippet.Split('\n').Length;
            int nesting = Regex.Matches(request.CodeSnippet, "{").Count;
            int cyclomatic = Regex.Matches(request.CodeSnippet, @"\b(if|for|while|case|catch)\b").Count + 1;

            int maintainability = Math.Max(0, 100 - (cyclomatic * 2 + nesting));

            var suggestions = new List<string>();
            if (cyclomatic > 10) suggestions.Add("Consider breaking method into smaller functions.");
            if (lines > 50) suggestions.Add("Method may be too large; refactor for readability.");
            if (!suggestions.Any()) suggestions.Add("Code is simple, no refactor needed.");

            return Ok(new
            {
                metrics = new
                {
                    cyclomaticComplexity = cyclomatic,
                    linesOfCode = lines,
                    nestingDepth = nesting,
                    maintainabilityIndex = maintainability
                },
                suggestions
            });
        }
    }

    // Request Models
    public class ErrorRequest
    {
        public string? ErrorMessage { get; set; }
    }

    public class TestRequest
    {
        public string? CodeSnippet { get; set; }
        public string? Language { get; set; }
        public string? TestFramework { get; set; }
    }

    public class CodeRequest
    {
        public string? CodeSnippet { get; set; }
        public string? Language { get; set; }
    }
}
