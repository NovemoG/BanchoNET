using System.Buffers;
using System.Text;
using BanchoNET.Core.Utils.Extensions;
using MessagePack;
using MessagePack.Formatters;

namespace BanchoNET.Core.Utils;

public class ModSettingsDictionaryFormatter : IMessagePackFormatter<Dictionary<string, object>?>
{
    public void Serialize(
        ref MessagePackWriter writer,
        Dictionary<string, object>? value,
        MessagePackSerializerOptions options
    ) {
        if (value == null) return;

        var primitiveFormatter = PrimitiveObjectFormatter.Instance;
        
        // Settings read back from JSON hold JsonElements, which MessagePack can't write
        var settings = value
            .Select(kvp => (kvp.Key, Value: kvp.Value.ToModSettingValue()))
            .Where(kvp => kvp.Value != null)
            .ToList();
        
        writer.WriteArrayHeader(settings.Count);
        
        foreach (var (key, setting) in settings)
        {
            var stringBytes = new ReadOnlySequence<byte>(Encoding.UTF8.GetBytes(key));
            writer.WriteString(in stringBytes);
            
            primitiveFormatter.Serialize(ref writer, setting, options);
        }
    }

    public Dictionary<string, object> Deserialize(
        ref MessagePackReader reader,
        MessagePackSerializerOptions options
    ) {
        var output = new Dictionary<string, object>();
        var itemCount = reader.ReadArrayHeader();

        for (var i = 0; i < itemCount; i++)
        {
            output[reader.ReadString()!] = PrimitiveObjectFormatter.Instance.Deserialize(ref reader, options)!;
        }

        return output;
    }
}