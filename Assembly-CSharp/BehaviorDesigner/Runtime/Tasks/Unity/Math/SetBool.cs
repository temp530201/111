using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003ED RID: 1005
	[TaskCategory("Unity/Math")]
	[TaskDescription("Sets a bool value")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetBool : Action
	{
		// Token: 0x06004239 RID: 16953 RVA: 0x001B58AA File Offset: 0x001B3AAA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.boolValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x001B58C3 File Offset: 0x001B3AC3
		public virtual void foh()
		{
			this.boolValue = false;
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x001B58AA File Offset: 0x001B3AAA
		public virtual TaskStatus jta()
		{
			this.storeResult.Value = this.boolValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x001B58AA File Offset: 0x001B3AAA
		public virtual TaskStatus wj()
		{
			this.storeResult.Value = this.boolValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x001B58C3 File Offset: 0x001B3AC3
		public virtual void nbi()
		{
			this.boolValue = false;
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x001B58AA File Offset: 0x001B3AAA
		public virtual TaskStatus ilz()
		{
			this.storeResult.Value = this.boolValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x001B58C3 File Offset: 0x001B3AC3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.boolValue = false;
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x001B58AA File Offset: 0x001B3AAA
		public virtual TaskStatus okx()
		{
			this.storeResult.Value = this.boolValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001424 RID: 5156
		[Tooltip("The bool value to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool boolValue;

		// Token: 0x04001425 RID: 5157
		[Tooltip("The variable to store the result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeResult;
	}
}
