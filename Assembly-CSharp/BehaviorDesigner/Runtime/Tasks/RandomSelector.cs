using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B1 RID: 689
	[TaskDescription("Similar to the selector task, the random selector task will return success as soon as a child task returns success.  The difference is that the random selector class will run its children in a random order. The selector task is deterministic in that it will always run the tasks from left to right within the tree. The random selector task shuffles the child tasks up and then begins execution in a random order. Other than that the random selector class is the same as the selector class. It will continue running tasks until a task completes successfully. If no child tasks return success then it will return failure.")]
	[TaskIcon("{SkinColor}RandomSelectorIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RandomSelector : Composite
	{
		// Token: 0x060036CD RID: 14029 RVA: 0x0019B4ED File Offset: 0x001996ED
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x0019B4F8 File Offset: 0x001996F8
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

		// Token: 0x060036CF RID: 14031 RVA: 0x0019B4ED File Offset: 0x001996ED
		public virtual void foa()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x0019B565 File Offset: 0x00199765
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.childrenExecutionOrder.Count > 0 && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x0019B583 File Offset: 0x00199783
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			if (this.childrenExecutionOrder.Count > 0)
			{
				this.childrenExecutionOrder.Pop();
			}
			this.executionStatus = childStatus;
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x0019B5A8 File Offset: 0x001997A8
		public virtual void ieo()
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

		// Token: 0x060036D3 RID: 14035 RVA: 0x0019B4ED File Offset: 0x001996ED
		public virtual void ez()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x0019B5F5 File Offset: 0x001997F5
		public virtual void ogd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x0019B5F5 File Offset: 0x001997F5
		public virtual void nws()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x0019B609 File Offset: 0x00199809
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.childrenExecutionOrder.Peek();
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x0019B616 File Offset: 0x00199816
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x0019B628 File Offset: 0x00199828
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

		// Token: 0x060036D9 RID: 14041 RVA: 0x0019B5F5 File Offset: 0x001997F5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x0019B678 File Offset: 0x00199878
		private void oqc()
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

		// Token: 0x060036DC RID: 14044 RVA: 0x0019B703 File Offset: 0x00199903
		public virtual void jxl(int childIndex)
		{
			this.childrenExecutionOrder.Clear();
			this.executionStatus = TaskStatus.Inactive;
			this.ShuffleChilden();
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x0019B703 File Offset: 0x00199903
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.childrenExecutionOrder.Clear();
			this.executionStatus = TaskStatus.Inactive;
			this.ShuffleChilden();
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x0019B4ED File Offset: 0x001996ED
		public virtual void hay()
		{
			this.ShuffleChilden();
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x0019B616 File Offset: 0x00199816
		public virtual void jln()
		{
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x0019B720 File Offset: 0x00199920
		private void z()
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

		// Token: 0x060036E1 RID: 14049 RVA: 0x0019B5F5 File Offset: 0x001997F5
		public virtual void jdq()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x0019B790 File Offset: 0x00199990
		private void lxr()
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

		// Token: 0x060036E3 RID: 14051 RVA: 0x0019B5F5 File Offset: 0x001997F5
		public virtual void igu()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.childrenExecutionOrder.Clear();
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x0019B4ED File Offset: 0x001996ED
		public virtual void nhp()
		{
			this.ShuffleChilden();
		}

		// Token: 0x04000FF4 RID: 4084
		[Tooltip("Seed the random number generator to make things easier to debug")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public int seed;

		// Token: 0x04000FF5 RID: 4085
		[Tooltip("Do we want to use the seed?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public bool useSeed;

		// Token: 0x04000FF6 RID: 4086
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private List<int> childIndexList = new List<int>();

		// Token: 0x04000FF7 RID: 4087
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Stack<int> childrenExecutionOrder = new Stack<int>();

		// Token: 0x04000FF8 RID: 4088
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
