using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B3 RID: 691
	[TaskDescription("The selector task is similar to an \"or\" operation. It will return success as soon as one of its child tasks return success. If a child task returns failure then it will sequentially run the next task. If no child task returns success then it will return failure.")]
	[TaskIcon("{SkinColor}SelectorIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Selector : Composite
	{
		// Token: 0x06003702 RID: 14082 RVA: 0x0019BAA9 File Offset: 0x00199CA9
		public virtual bool hxq()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x0019BACC File Offset: 0x00199CCC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x0019BAA9 File Offset: 0x00199CA9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x0019BAA9 File Offset: 0x00199CA9
		public virtual bool huz()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x0019BACC File Offset: 0x00199CCC
		public virtual void wm(TaskStatus childStatus)
		{
			this.currentChildIndex++;
			this.executionStatus = childStatus;
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x0019BAE3 File Offset: 0x00199CE3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x0019BAA9 File Offset: 0x00199CA9
		public virtual bool grq()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x0019BAA9 File Offset: 0x00199CA9
		public virtual bool ime()
		{
			return this.currentChildIndex < this.children.Count && this.executionStatus != TaskStatus.Success;
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x0019BAF3 File Offset: 0x00199CF3
		public virtual void ntp(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x0019BAE3 File Offset: 0x00199CE3
		public virtual void fzq()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x0019BB03 File Offset: 0x00199D03
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override int CurrentChildIndex()
		{
			return this.currentChildIndex;
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x0019BAE3 File Offset: 0x00199CE3
		public virtual void fuq()
		{
			this.executionStatus = TaskStatus.Inactive;
			this.currentChildIndex = 0;
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x0019BAF3 File Offset: 0x00199CF3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnConditionalAbort(int childIndex)
		{
			this.currentChildIndex = childIndex;
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x04000FFE RID: 4094
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int currentChildIndex;

		// Token: 0x04000FFF RID: 4095
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
