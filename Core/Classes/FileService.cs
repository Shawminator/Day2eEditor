using Day2eEditor;
using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Serialization;

public class FileService
{
    public class EmptyObjectWhenNullConverter<T> : JsonConverter<T> where T : class, new()
    {
        public override bool HandleNull => true;
        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return null;

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                var elem = doc.RootElement;

                if (elem.ValueKind == JsonValueKind.Object && elem.GetRawText() == "{}")
                    return null; 

                return (T?)JsonSerializer.Deserialize(elem.GetRawText(), typeToConvert, options);
            }

            throw new JsonException($"Unexpected token {reader.TokenType} when parsing {typeof(T).Name}");
        }
        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteStartObject();
                writer.WriteEndObject();
                return;
            }

            JsonSerializer.Serialize(writer, value, options);
        }
    }
    public class BoolConverter : JsonConverter<bool>
    {
        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options) =>
            writer.WriteNumberValue(value ? 1 : 0);

        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Number:
                    return reader.TryGetInt64(out long l) ? Convert.ToBoolean(l) : reader.TryGetDouble(out double d) ? Convert.ToBoolean(d) : false;
                case JsonTokenType.True:
                    return true;
                case JsonTokenType.False:
                    return false;
            }
            return false;
        }
    }
    public class PRABoxesBindingListConverter : JsonConverter<BindingList<PRABoxes>>
    {
        public override BindingList<PRABoxes> Read(ref Utf8JsonReader reader, Type typeToConvert,JsonSerializerOptions options)
        {
            var result = new BindingList<PRABoxes>();

            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Expected PRABoxes array.");

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                    return result;

                // Read one PRABox entry
                if (reader.TokenType != JsonTokenType.StartArray)
                    throw new JsonException("Expected PRABox entry.");

                reader.Read();
                var halfExtents = JsonSerializer.Deserialize<Vec3>(ref reader, options);

                reader.Read();
                var orientation = JsonSerializer.Deserialize<Vec3>(ref reader, options);

                reader.Read();
                var position = JsonSerializer.Deserialize<Vec3>(ref reader, options);

                reader.Read(); // consume EndArray

                result.Add(new PRABoxes
                {
                    HalfExtents = halfExtents ?? new Vec3(),
                    Orientation = orientation ?? new Vec3(),
                    Position = position ?? new Vec3()
                });
            }

            throw new JsonException("Unexpected end of file.");
        }

        public override void Write( Utf8JsonWriter writer, BindingList<PRABoxes> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();

            foreach (var box in value)
            {
                writer.WriteStartArray();

                JsonSerializer.Serialize(writer, box.HalfExtents, options);
                JsonSerializer.Serialize(writer, box.Orientation, options);
                JsonSerializer.Serialize(writer, box.Position, options);

                writer.WriteEndArray();
            }

            writer.WriteEndArray();
        }
    }
    public class Vec3Converter : JsonConverter<Vec3>
    {
        public override Vec3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Expecting: [ float, float, float ]
            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException("Expected start of array for Vec3");

            reader.Read();
            float x = reader.GetSingle();
            reader.Read();
            float y = reader.GetSingle();
            reader.Read();
            float z = reader.GetSingle();
            reader.Read(); // EndArray

            return new Vec3(x, y, z);
        }

        public override void Write(Utf8JsonWriter writer, Vec3 value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            writer.WriteNumberValue(value.X);
            writer.WriteNumberValue(value.Y);
            writer.WriteNumberValue(value.Z);
            writer.WriteEndArray();
        }
    }
    private readonly JsonSerializerOptions _defaultOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    private JsonSerializerOptions BuildOptions(bool useBool, bool useVec, bool usepra)
    {
        var options = new JsonSerializerOptions(_defaultOptions);

        if (useBool) options.Converters.Add(new BoolConverter());
        if (useVec) options.Converters.Add(new Vec3Converter());
        if (usepra) options.Converters.Add(new PRABoxesBindingListConverter());

        return options;
    }
    public T LoadOrCreateJson<T>(
        string path,
        Func<T> createNew,
        Action<Exception>? onError = null,
        string configName = "Configuration",
        bool useBoolConvertor = false,
        bool useVecConvertor = false,
        bool usePraBoxConvertor = false
    )
    {
        if (File.Exists(path))
        {
            Console.Write($"[Load] Loading {configName} ({Path.GetFileName(path)})... ");
            try
            {
                var options = BuildOptions(useBoolConvertor, useVecConvertor, usePraBoxConvertor);
                T? data = JsonSerializer.Deserialize<T>(File.ReadAllText(path), options);

                if (data == null)
                    throw new Exception("Deserialized object is null.");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("OK");
                Console.ForegroundColor = ConsoleColor.Gray;

                return data;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failed");
                Console.ForegroundColor = ConsoleColor.Gray;

                onError?.Invoke(ex);

                return createNew();
            }
        }
        else
        {
            Console.WriteLine($"{Path.GetFileName(path)} not found. Creating new {configName}...");
            var newData = createNew();
            SaveJson(path, newData, useBoolConvertor, useVecConvertor);
            return newData;
        }
    }

    public object LoadOrCreateJson(
        string path,
        Func<object> createNew,
        Action<Exception>? onError = null,
        string configName = "Configuration",
        bool useBoolConvertor = false,
        bool useVecConvertor = false,
        bool usePraBoxConvertor = false,
        Type? targetType = null
    )
    {
        if (File.Exists(path))
        {
            Console.Write($"[Load] Loading {configName} ({Path.GetFileName(path)})... ");
            try
            {
                var options = BuildOptions(useBoolConvertor, useVecConvertor, usePraBoxConvertor);

                object? data = JsonSerializer.Deserialize(
                    File.ReadAllText(path),
                    targetType ?? typeof(object),
                    options
                );

                if (data == null)
                    throw new Exception("Deserialized object is null.");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("OK");
                Console.ForegroundColor = ConsoleColor.Gray;

                return data;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failed");
                Console.ForegroundColor = ConsoleColor.Gray;

                onError?.Invoke(ex);

                return createNew();
            }
        }
        else
        {
            Console.WriteLine($"{Path.GetFileName(path)} not found. Creating new {configName}...");
            var newData = createNew();
            SaveJson(path, newData, useBoolConvertor, useVecConvertor);
            return newData;
        }
    }

    public void SaveJson<T>(string path, T data, bool useBoolConvertor = false, bool useVecConvertor = false, bool usePraBoxConvertor = false, bool writenull = false)
    {
        var options = BuildOptions(useBoolConvertor, useVecConvertor, usePraBoxConvertor);
        if(writenull == true)
        {
            options.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        }
        try
        {
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            var json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SaveJson] Failed to write JSON: {ex.Message}");
            // Rethrow so callers don't treat the file as saved
            throw new IOException($"Failed to save {path}: {ex.Message}", ex);
        }
    }
    public T LoadOrCreateXml<T>(
        string path,
        Func<T> createNew,
        Action<Exception>? onError = null,
        string configName = "Configuration"
    )
    {
        if (File.Exists(path))
        {
            Console.Write($"[Load] Loading {configName} ({Path.GetFileName(path)})... ");
            try
            {
                using var stream = File.OpenRead(path);
                var serializer = new XmlSerializer(typeof(T));
                var data = (T)serializer.Deserialize(stream)!;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("OK");
                Console.ForegroundColor = ConsoleColor.Gray;

                return data;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failed");
                Console.ForegroundColor = ConsoleColor.Gray;

                onError?.Invoke(ex);

                return createNew();
            }
        }
        else
        {
            Console.WriteLine($"{Path.GetFileName(path)} not found. Creating new {configName}...");
            var newData = createNew();
            SaveXml(path, newData);
            return newData;
        }
    }
    public void SaveXml<T>(string path, T data)
    {
        try
        {
            var serializer = new XmlSerializer(typeof(T));
            var ns = new XmlSerializerNamespaces();
            ns.Add("", ""); // no prefix, no namespace

            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "\t",
                NewLineOnAttributes = false,
                OmitXmlDeclaration = false
            };

            // Serialize in memory first so a failure can't leave a half-written file
            using var buffer = new MemoryStream();
            using (var writer = XmlWriter.Create(buffer, settings))
            {
                serializer.Serialize(writer, data, ns);
            }
            File.WriteAllBytes(path, KeepComments(path, buffer.ToArray()));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SaveXml] Failed to write XML: {ex.Message}");
            // Rethrow so callers don't treat the file as saved
            throw new IOException($"Failed to save {path}: {ex.Message}", ex);
        }
    }

    /// <summary>Adds the comments in the file about to be overwritten to the new XML.</summary>
    private static byte[] KeepComments(string path, byte[] newXml)
    {
        try
        {
            return File.Exists(path) ? XmlCommentKeeper.Merge(File.ReadAllBytes(path), newXml) : newXml;
        }
        catch (Exception ex)
        {
            // Comments are a nicety: never let them stop a save
            Console.WriteLine($"[SaveXml] Couldn't keep the comments in {Path.GetFileName(path)}: {ex.Message}");
            return newXml;
        }
    }
}
