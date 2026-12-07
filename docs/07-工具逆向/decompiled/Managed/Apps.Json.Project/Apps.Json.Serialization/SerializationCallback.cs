using System.Runtime.Serialization;

namespace Apps.Json.Serialization;

public delegate void SerializationCallback(object o, StreamingContext context);
