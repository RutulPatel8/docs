using Orleans;
using Orleans.Serialization;

namespace Orleans.Docs.Snippets.Serialization;

// <generic_surrogate>
// This type represents a generic type from a library you don't control.
public sealed record ForeignEnvelope<T>(string Name, T Payload)
    where T : MyForeignLibraryType;

[GenerateSerializer]
public struct ForeignEnvelopeSurrogate<T>
    where T : MyForeignLibraryType
{
    [Id(0)]
    public string Name;

    [Id(1)]
    public T Payload;
}

[RegisterConverter]
public sealed class ForeignEnvelopeConverter<T> :
    IConverter<ForeignEnvelope<T>, ForeignEnvelopeSurrogate<T>>
    where T : MyForeignLibraryType
{
    public ForeignEnvelope<T> ConvertFromSurrogate(in ForeignEnvelopeSurrogate<T> surrogate) =>
        new(surrogate.Name, surrogate.Payload);

    public ForeignEnvelopeSurrogate<T> ConvertToSurrogate(in ForeignEnvelope<T> value) =>
        new() { Name = value.Name, Payload = value.Payload };
}
// </generic_surrogate>

// <generic_surrogate_round_trip>
public static class GenericSurrogateExample
{
    public static void RoundTrip(Serializer serializer)
    {
        var payload = new DerivedFromMyForeignLibraryType(
            intValue: 42, num: 7, str: "example", dto: DateTimeOffset.UnixEpoch);
        var original = new ForeignEnvelope<DerivedFromMyForeignLibraryType>("message", payload);

        byte[] bytes = serializer.SerializeToArray(original);
        var restored = serializer.Deserialize<ForeignEnvelope<DerivedFromMyForeignLibraryType>>(bytes);
        var restoredPayload = restored.Payload;

        if (restored.Name != original.Name ||
            restoredPayload.IntValue != payload.IntValue ||
            restoredPayload.Num != payload.Num ||
            restoredPayload.String != payload.String ||
            restoredPayload.DateTimeOffset != payload.DateTimeOffset)
        {
            throw new InvalidOperationException("The envelope did not round-trip as expected.");
        }
    }
}
// </generic_surrogate_round_trip>
