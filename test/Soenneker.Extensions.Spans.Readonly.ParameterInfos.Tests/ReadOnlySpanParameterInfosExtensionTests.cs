using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Spans.Readonly.ParameterInfos.Tests;

public sealed class ReadOnlySpanParameterInfosExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Two_parameters_keep_their_declared_types()
    {
        var parameters = typeof(string).GetMethod(nameof(string.IndexOf), [typeof(string), typeof(int)])!.GetParameters();
        var types = ReadOnlySpanParameterInfosExtension.ToTypes(parameters);
        if (types.Length != 2 || types[0] != typeof(string) || types[1] != typeof(int))
            throw new System.InvalidOperationException();
    }
}
