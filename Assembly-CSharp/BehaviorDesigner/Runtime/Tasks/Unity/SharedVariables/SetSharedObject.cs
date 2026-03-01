using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000342 RID: 834
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedObject variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedObject : Action
	{
		// Token: 0x06003C58 RID: 15448 RVA: 0x001A75C8 File Offset: 0x001A57C8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x001A75E1 File Offset: 0x001A57E1
		public virtual void hqb()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x001A75C8 File Offset: 0x001A57C8
		public virtual TaskStatus bdk()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x001A75E1 File Offset: 0x001A57E1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x040011B3 RID: 4531
		[Tooltip("The value to set the SharedObject to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObject targetValue;

		// Token: 0x040011B4 RID: 4532
		[RequiredField]
		[Tooltip("The SharedTransform to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObject targetVariable;
	}
}
