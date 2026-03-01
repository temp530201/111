using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200033C RID: 828
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedBool variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedBool : Action
	{
		// Token: 0x06003C32 RID: 15410 RVA: 0x001A73C0 File Offset: 0x001A55C0
		public virtual TaskStatus cjz()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x001A73D9 File Offset: 0x001A55D9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = false;
			this.targetVariable = false;
		}

		// Token: 0x06003C34 RID: 15412 RVA: 0x001A73C0 File Offset: 0x001A55C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x001A73D9 File Offset: 0x001A55D9
		public virtual void eya()
		{
			this.targetValue = false;
			this.targetVariable = false;
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x001A73C0 File Offset: 0x001A55C0
		public virtual TaskStatus hhr()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x001A73C0 File Offset: 0x001A55C0
		public virtual TaskStatus qv()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C39 RID: 15417 RVA: 0x001A73C0 File Offset: 0x001A55C0
		public virtual TaskStatus jts()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x001A73D9 File Offset: 0x001A55D9
		public virtual void dsv()
		{
			this.targetValue = false;
			this.targetVariable = false;
		}

		// Token: 0x040011A6 RID: 4518
		[Tooltip("The value to set the SharedBool to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool targetValue;

		// Token: 0x040011A7 RID: 4519
		[RequiredField]
		[Tooltip("The SharedBool to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool targetVariable;
	}
}
