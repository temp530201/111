using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000341 RID: 833
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedInt variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedInt : Action
	{
		// Token: 0x06003C53 RID: 15443 RVA: 0x001A7595 File Offset: 0x001A5795
		public virtual void fui()
		{
			this.targetValue = 0;
			this.targetVariable = 0;
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x001A7595 File Offset: 0x001A5795
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = 0;
			this.targetVariable = 0;
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x001A75AF File Offset: 0x001A57AF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x001A75AF File Offset: 0x001A57AF
		public virtual TaskStatus eem()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040011B1 RID: 4529
		[Tooltip("The value to set the SharedInt to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt targetValue;

		// Token: 0x040011B2 RID: 4530
		[RequiredField]
		[Tooltip("The SharedInt to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt targetVariable;
	}
}
