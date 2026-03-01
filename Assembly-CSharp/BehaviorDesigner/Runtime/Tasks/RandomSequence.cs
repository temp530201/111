using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B2 RID: 690
	[TaskDescription("Similar to the sequence task, the random sequence task will return success as soon as every child task returns success.  The difference is that the random sequence class will run its children in a random order. The sequence task is deterministic in that it will always run the tasks from left to right within the tree. The random sequence task shuffles the child tasks up and then begins execution in a random order. Other than that the random sequence class is the same as the sequence class. It will stop running tasks as soon as a single task ends in failure. On a task failure it will stop executing all of the child tasks and return failure. If no child returns failure then it will return success.")]
	[TaskIcon("{SkinColor}RandomSequenceIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RandomSequence : Composite
	{
		// Token: 0x060036E5 RID: 14053 RVA: 0x0019B800 File Offset: 0x00199A00
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void ShuffleChilden()
		{
			for (int i = this.childIndexList.Count; i > 0; i--)
			{
				int num = global::UnityEngine.Random.Range(0, i);
				int num2 = this.childIndexList[num];
				this.childrenExecutionOrder.Push(num2);
				this.childIndexList[num] = this.childIndexList[i - 1];
				this.childIndexList[i - 1] = num2;
			}
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x0019B870 File Offset: 0x00199A70
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			if (this.useSeed)
			{
				global::UnityEngine.Random.InitState(this.seed);
			}
			this.childIndexList.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				this.childIndexList.Add(i);
			}
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x0019B8BD File Offset: 0x00199ABD
		public virtual void mya()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x0019B8C5 File Offset: 0x00199AC5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x0019B8E3 File Offset: 0x00199AE3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			if (this.childrenExecutionOrder.Count > 0)
			{
				this.childrenExecutionOrder.Pop();
			}
			this.executionStatus = childStatus;
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x0019B908 File Offset: 0x00199B08
		public virtual void ctp()
		{
			if (this.useSeed)
			{
				global::UnityEngine.Random.InitState(this.seed);
			}
			this.childIndexList.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				this.childIndexList.Add(i);
			}
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x0019B8BD File Offset: 0x00199ABD
		public virtual void jar()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036EC RID: 14060 RVA: 0x0019B955 File Offset: 0x00199B55
		public virtual void hog()
		{
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x0019B8BD File Offset: 0x00199ABD
		public virtual void ght()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x0019B984 File Offset: 0x00199B84
		public virtual void ntu()
		{
			if (this.useSeed)
			{
				global::UnityEngine.Random.InitState(this.seed);
			}
			this.childIndexList.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				this.childIndexList.Add(i);
			}
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x0019B8BD File Offset: 0x00199ABD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x0019B9D4 File Offset: 0x00199BD4
		public virtual void orf()
		{
			if (this.useSeed)
			{
				global::UnityEngine.Random.InitState(this.seed);
			}
			this.childIndexList.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				this.childIndexList.Add(i);
			}
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x0019BA21 File Offset: 0x00199C21
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.childrenExecutionOrder.Clear();
			this.executionStatus = TaskStatus.Inactive;
			this.ShuffleChilden();
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x0019B8C5 File Offset: 0x00199AC5
		public virtual bool dwk()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x0019B8C5 File Offset: 0x00199AC5
		public virtual bool fle()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x0019BA3B File Offset: 0x00199C3B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.childrenExecutionOrder.Peek();
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x0019B8E3 File Offset: 0x00199AE3
		public virtual void jhp(TaskStatus childStatus)
		{
			if (this.childrenExecutionOrder.Count > 0)
			{
				this.childrenExecutionOrder.Pop();
			}
			this.executionStatus = childStatus;
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x0019BA48 File Offset: 0x00199C48
		public virtual void lnr()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x0019B8C5 File Offset: 0x00199AC5
		public virtual bool mlj()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x0019B8C5 File Offset: 0x00199AC5
		public virtual bool nyt()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x0019B8E3 File Offset: 0x00199AE3
		public virtual void kxn(TaskStatus childStatus)
		{
			if (this.childrenExecutionOrder.Count > 0)
			{
				this.childrenExecutionOrder.Pop();
			}
			this.executionStatus = childStatus;
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x0019BA3B File Offset: 0x00199C3B
		public virtual int mdf()
		{
			return this.childrenExecutionOrder.Peek();
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x0019B955 File Offset: 0x00199B55
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x0019B8E3 File Offset: 0x00199AE3
		public virtual void ipa(TaskStatus childStatus)
		{
			if (this.childrenExecutionOrder.Count > 0)
			{
				this.childrenExecutionOrder.Pop();
			}
			this.executionStatus = childStatus;
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x0019BA21 File Offset: 0x00199C21
		public virtual void gte(int childIndex)
		{
			this.childrenExecutionOrder.Clear();
			this.executionStatus = TaskStatus.Inactive;
			this.ShuffleChilden();
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x0019BA48 File Offset: 0x00199C48
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x0019BA5C File Offset: 0x00199C5C
		public virtual void ejr()
		{
			if (this.useSeed)
			{
				global::UnityEngine.Random.InitState(this.seed);
			}
			this.childIndexList.Clear();
			for (int i = 0; i < this.children.Count; i++)
			{
				this.childIndexList.Add(i);
			}
		}

		// Token: 0x04000FF9 RID: 4089
		[Tooltip("Seed the random number generator to make things easier to debug")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int seed;

		// Token: 0x04000FFA RID: 4090
		[Tooltip("Do we want to use the seed?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool useSeed;

		// Token: 0x04000FFB RID: 4091
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private List<int> childIndexList = new List<int>();

		// Token: 0x04000FFC RID: 4092
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Stack<int> childrenExecutionOrder = new Stack<int>();

		// Token: 0x04000FFD RID: 4093
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
