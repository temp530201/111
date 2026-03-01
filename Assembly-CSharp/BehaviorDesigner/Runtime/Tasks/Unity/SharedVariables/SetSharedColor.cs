using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200033D RID: 829
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedColor variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedColor : Action
	{
		// Token: 0x06003C3B RID: 15419 RVA: 0x001A73F3 File Offset: 0x001A55F3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C3D RID: 15421 RVA: 0x001A740C File Offset: 0x001A560C
		public virtual void mop()
		{
			this.targetValue = Color.black;
			this.targetVariable = Color.black;
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x001A740C File Offset: 0x001A560C
		public virtual void nto()
		{
			this.targetValue = Color.black;
			this.targetVariable = Color.black;
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x001A740C File Offset: 0x001A560C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = Color.black;
			this.targetVariable = Color.black;
		}

		// Token: 0x040011A8 RID: 4520
		[Tooltip("The value to set the SharedColor to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor targetValue;

		// Token: 0x040011A9 RID: 4521
		[RequiredField]
		[Tooltip("The SharedColor to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor targetVariable;
	}
}
