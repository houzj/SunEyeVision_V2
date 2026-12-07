using System.Collections.Generic;

namespace Apps.Json.Serialization;

public delegate IEnumerable<KeyValuePair<object, object>> ExtensionDataGetter(object o);
