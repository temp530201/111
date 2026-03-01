using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E0 RID: 992
	[TaskCategory("Unity/Math")]
	[TaskDescription("Stores the absolute value of the int.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IntAbs : Action
	{
		// Token: 0x060041F2 RID: 16882 RVA: 0x001B4A98 File Offset: 0x001B2C98
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.intVariable = 0;
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x001B4AA6 File Offset: 0x001B2CA6
		public virtual TaskStatus bmc()
		{
			this.intVariable.Value = Mathf.Abs(this.intVariable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041F5 RID: 16885 RVA: 0x001B4AA6 File Offset: 0x001B2CA6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.intVariable.Value = Mathf.Abs(this.intVariable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x001B4A98 File Offset: 0x001B2C98
		public virtual void kde()
		{
			this.intVariable = 0;
		}

		// Token: 0x040013F7 RID: 5111
		[Tooltip("The int to return the absolute value of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt intVariable;
	}
}
