using System.Collections;

namespace Apps.Json.Utilities;

internal interface IWrappedCollection : IList, ICollection, IEnumerable
{
	object UnderlyingCollection { get; }
}
