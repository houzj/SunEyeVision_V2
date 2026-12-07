using System.Runtime.Serialization;

namespace Apps.Json.Serialization;

public delegate void SerializationErrorCallback(object o, StreamingContext context, ErrorContext errorContext);
