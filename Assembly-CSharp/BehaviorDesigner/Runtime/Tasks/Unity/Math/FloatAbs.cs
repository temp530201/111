using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003DA RID: 986
	[TaskCategory("Unity/Math")]
	[TaskDescription("Stores the absolute value of the float.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class FloatAbs : Action
	{
		// Token: 0x060041D6 RID: 16854 RVA: 0x001B3FDC File Offset: 0x001B21DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.floatVariable = 0f;
		}

		// Token: 0x060041D7 RID: 16855 RVA: 0x001B3FEE File Offset: 0x001B21EE
		public virtual TaskStatus nqv()
		{
			this.floatVariable.Value = Mathf.Abs(this.floatVariable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x001B3FEE File Offset: 0x001B21EE
		public virtual TaskStatus noj()
		{
			this.floatVariable.Value = Mathf.Abs(this.floatVariable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x001B3FEE File Offset: 0x001B21EE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.floatVariable.Value = Mathf.Abs(this.floatVariable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040013DD RID: 5085
		[Tooltip("The float to return the absolute value of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat floatVariable;
	}
}
