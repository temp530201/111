using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000346 RID: 838
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedString variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedString : Action
	{
		// Token: 0x06003C73 RID: 15475 RVA: 0x001A76A6 File Offset: 0x001A58A6
		public virtual void nwc()
		{
			this.targetValue = a.xty();
			this.targetVariable = a.xtz();
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x001A76C8 File Offset: 0x001A58C8
		public virtual TaskStatus nan()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x001A76C8 File Offset: 0x001A58C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x001A76C8 File Offset: 0x001A58C8
		public virtual TaskStatus hub()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x001A76E1 File Offset: 0x001A58E1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = a.s();
			this.targetVariable = a.s();
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x001A76C8 File Offset: 0x001A58C8
		public virtual TaskStatus tq()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040011BB RID: 4539
		[Tooltip("The value to set the SharedString to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString targetValue;

		// Token: 0x040011BC RID: 4540
		[RequiredField]
		[Tooltip("The SharedString to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString targetVariable;
	}
}
