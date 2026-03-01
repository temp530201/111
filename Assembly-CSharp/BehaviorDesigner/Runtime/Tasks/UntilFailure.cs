using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002CD RID: 717
	[TaskDescription("The until failure task will keep executing its child task until the child task returns failure.")]
	[TaskIcon("{SkinColor}UntilFailureIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class UntilFailure : Decorator
	{
		// Token: 0x060038C5 RID: 14533 RVA: 0x0019F857 File Offset: 0x0019DA57
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnChildExecuted(TaskStatus childStatus)
		{
			this.executionStatus = childStatus;
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x0019F860 File Offset: 0x0019DA60
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override bool CanExecute()
		{
			return this.executionStatus == TaskStatus.Success || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x0019F860 File Offset: 0x0019DA60
		public virtual bool ind()
		{
			return this.executionStatus == TaskStatus.Success || this.executionStatus == TaskStatus.Inactive;
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x0019F876 File Offset: 0x0019DA76
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			this.executionStatus = TaskStatus.Inactive;
		}

		// Token: 0x04001052 RID: 4178
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private TaskStatus executionStatus;
	}
}
