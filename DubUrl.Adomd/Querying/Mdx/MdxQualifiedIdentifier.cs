using DubUrl.QueryModel;

namespace DubUrl.Adomd.Querying.Mdx;

/// <summary>A sequence of raw MDX identifier segments for the template <c>identity</c> format.</summary>
public sealed class MdxQualifiedIdentifier
{
    public MdxMember Member { get; }
    internal IReadOnlyList<string> Segments => Member.Segments;

    public MdxQualifiedIdentifier(IEnumerable<string> segments) => Member = new(segments);
}
