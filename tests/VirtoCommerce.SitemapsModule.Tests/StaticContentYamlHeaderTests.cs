using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using VirtoCommerce.SitemapsModule.Data.Services.SitemapItemRecordProviders;
using Xunit;

namespace VirtoCommerce.SitemapsModule.Tests;

public class StaticContentYamlHeaderTests
{
    [Fact]
    public void ReadYamlHeader_FrontMatter_ReturnsValues()
    {
        // Act
        var header = ReadYamlHeader("---\npermalink: about\ntags: [a, b]\n---\nBody text");

        // Assert
        Assert.Equal(["about"], header["permalink"]);
        Assert.Equal(["a", "b"], header["tags"]);
    }

    // CVE-2026-142212: a self-referencing anchored sequence used as a mapping key
    // crashed the whole process with StackOverflowException in YamlDotNet < 18.1.2.
    [Fact]
    public void ReadYamlHeader_SelfReferencingYamlKey_DoesNotCrash()
    {
        // Act
        var header = ReadYamlHeader("---\n? &a [*a]\n: value\npermalink: about\n---\nBody text");

        // Assert
        Assert.Equal(["about"], header["permalink"]);
    }

    private static IDictionary<string, IEnumerable<string>> ReadYamlHeader(string text)
    {
        var method = typeof(StaticContentSitemapItemRecordProvider)
            .GetMethod("ReadYamlHeader", BindingFlags.NonPublic | BindingFlags.Static);

        var result = (IDictionary<string, IEnumerable<string>>)method!.Invoke(null, [text]);

        return result!.ToDictionary(x => x.Key, x => (IEnumerable<string>)x.Value.ToList());
    }
}
