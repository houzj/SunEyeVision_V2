using System.Collections.Generic;

namespace VM.CodeBuild;

public delegate void ModelCollectionChangedEventHandler<in T>(IReadOnlyCollection<T> removedItems, IReadOnlyCollection<T> addedItems);
