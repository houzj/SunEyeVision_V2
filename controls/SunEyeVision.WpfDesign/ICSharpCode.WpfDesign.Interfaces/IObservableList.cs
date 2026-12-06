using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace ICSharpCode.WpfDesign.Interfaces;

/// <summary>
/// A IList wich implements INotifyCollectionChanged
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IObservableList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionChanged
{
}
