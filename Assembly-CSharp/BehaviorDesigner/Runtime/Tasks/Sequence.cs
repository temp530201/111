using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B5 RID: 693
	[TaskDescription("The sequence task is similar to an \"and\" operation. It will return failure as soon as one of its child tasks return failure. If a child task returns success then it will sequentially run the next task. If all child tasks return success then it will return success.")]
	[TaskIcon("{SkinColor}SequenceIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Sequence : Composite
	{
		// Token: 0x06003733 RID: 14131 RVA: 0x0019BCCE File Offset: 0x00199ECE
		public virtual void bxw(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x0019BCE5 File Offset: 0x00199EE5
		public virtual void hze(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x0019BCE5 File Offset: 0x00199EE5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x0019BCF5 File Offset: 0x00199EF5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x0019BD05 File Offset: 0x00199F05
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x0019BCE5 File Offset: 0x00199EE5
		public virtual void hzg(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x0019BCE5 File Offset: 0x00199EE5
		public virtual void dbg(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x0019BD28 File Offset: 0x00199F28
		public virtual int lfc()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x0019BD05 File Offset: 0x00199F05
		public virtual bool ltv()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Failure;
		}

		// Token: 0x0600373C RID: 14140 RVA: 0x0019BD28 File Offset: 0x00199F28
		public virtual int sq()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x0019BCCE File Offset: 0x00199ECE
		public virtual void mks(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x0019BCCE File Offset: 0x00199ECE
		public virtual void fqf(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x0019BCF5 File Offset: 0x00199EF5
		public virtual void exh()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x06003741 RID: 14145 RVA: 0x0019BD28 File Offset: 0x00199F28
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x0019BCCE File Offset: 0x00199ECE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x0019BCE5 File Offset: 0x00199EE5
		public virtual void lvr(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x0019BCCE File Offset: 0x00199ECE
		public virtual void lmb(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x04001004 RID: 4100
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04001005 RID: 4101
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
