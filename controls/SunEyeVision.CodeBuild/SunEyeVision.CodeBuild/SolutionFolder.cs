using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SunEyeVision.CodeBuild;

internal class SolutionFolder : ISolutionFolder, ISolutionItem
{
	private sealed class SolutionItemsCollection : SimpleModelCollection<ISolutionItem>
	{
		private readonly SolutionFolder folder;

		public SolutionItemsCollection(SolutionFolder folder)
		{
			this.folder = folder;
		}

		protected override void ValidateItem(ISolutionItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (item.ParentSolution != folder.parentSolution)
			{
				throw new ArgumentException("The item belongs to a different solution than the folder");
			}
			if (item.ParentFolder != null)
			{
				throw new ArgumentException("The item already has a parent folder");
			}
		}

		public override IDisposable BatchUpdate()
		{
			return new CompositeDisposable(base.BatchUpdate(), folder.parentSolution.ReportBatch());
		}

		protected override void OnAdd(ISolutionItem item)
		{
			base.OnAdd(item);
			item.ParentFolder = folder;
		}

		protected override void OnRemove(ISolutionItem item)
		{
			base.OnRemove(item);
			item.ParentFolder = null;
		}

		protected override void OnCollectionChanged(IReadOnlyCollection<ISolutionItem> removedItems, IReadOnlyCollection<ISolutionItem> addedItems)
		{
			if (folder.parentSolution.IsAncestorOf(folder))
			{
				using (folder.parentSolution.ReportBatch())
				{
					foreach (ISolutionItem removedItem in removedItems)
					{
						folder.parentSolution.ReportRemovedItem(removedItem);
					}
					foreach (ISolutionItem addedItem in addedItems)
					{
						folder.parentSolution.ReportAddedItem(addedItem);
					}
				}
			}
			base.OnCollectionChanged(removedItems, addedItems);
			folder.parentSolution.IsDirty = true;
		}
	}

	private readonly Solution parentSolution;

	private Guid idGuid;

	private readonly SolutionItemsCollection items;

	[Browsable(false)]
	public IMutableModelCollection<ISolutionItem> Items => items;

	[ReadOnly(true)]
	public virtual string Name { get; set; }

	[Browsable(false)]
	public ISolutionFolder ParentFolder { get; set; }

	[Browsable(false)]
	public ISolution ParentSolution => parentSolution;

	[Browsable(false)]
	public Guid IdGuid
	{
		get
		{
			return idGuid;
		}
		set
		{
			idGuid = value;
		}
	}

	[Browsable(false)]
	public Guid TypeGuid => ProjectTypeGuids.SolutionFolder;

	public SolutionFolder(Solution parentSolution, Guid idGuid)
	{
		this.parentSolution = parentSolution;
		this.idGuid = idGuid;
		items = new SolutionItemsCollection(this);
	}

	protected SolutionFolder()
	{
		parentSolution = (Solution)this;
		items = new SolutionItemsCollection(this);
	}

	public bool IsAncestorOf(ISolutionItem item)
	{
		for (ISolutionItem solutionItem = item; solutionItem != null; solutionItem = solutionItem.ParentFolder)
		{
			if (solutionItem == this)
			{
				return true;
			}
		}
		return false;
	}

	public ISolutionFolder CreateFolder(string name)
	{
		SolutionFolder solutionFolder = new SolutionFolder(parentSolution, Guid.NewGuid());
		solutionFolder.Name = name;
		Items.Add(solutionFolder);
		return solutionFolder;
	}
}
