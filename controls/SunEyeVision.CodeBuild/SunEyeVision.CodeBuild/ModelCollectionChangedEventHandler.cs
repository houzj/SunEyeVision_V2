using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public delegate void ModelCollectionChangedEventHandler<in T>(IReadOnlyCollection<T> removedItems, IReadOnlyCollection<T> addedItems);
