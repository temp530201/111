using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002CE RID: 718
	[TaskDescription("The until success task will keep executing its child task until the child task returns success.")]
	[TaskIcon("{SkinColor}UntilSuccessIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class UntilSuccess : Decorator
	{
		// Token: 0x060038CA RID: 14538 RVA: 0x0019F87F File Offset: 0x0019DA7F
		public virtual void jlc()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x0019F888 File Offset: 0x0019DA88
		public virtual bool lzs()
		{
			return this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x0019F888 File Offset: 0x0019DA88
		public virtual bool fbr()
		{
			return this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x0019F89E File Offset: 0x0019DA9E
		public virtual void cor(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x0019F888 File Offset: 0x0019DA88
		public virtual bool nrq()
		{
			return this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x0019F888 File Offset: 0x0019DA88
		public virtual bool bvn()
		{
			return this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x0019F888 File Offset: 0x0019DA88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x0019F87F File Offset: 0x0019DA7F
		public virtual void jre()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x0019F89E File Offset: 0x0019DA9E
		public virtual void ogk(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x0019F87F File Offset: 0x0019DA7F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x0019F87F File Offset: 0x0019DA7F
		public virtual void dvv()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x0019F87F File Offset: 0x0019DA7F
		public virtual void oha()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x0019F89E File Offset: 0x0019DA9E
		public virtual void ncq(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x0019F89E File Offset: 0x0019DA9E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x04001053 RID: 4179
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
