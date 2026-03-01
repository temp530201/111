using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E7 RID: 999
	[TaskCategory("Unity/Math")]
	[TaskDescription("Is the int a positive value?")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsIntPositive : Conditional
	{
		// Token: 0x06004210 RID: 16912 RVA: 0x001B51ED File Offset: 0x001B33ED
		public virtual TaskStatus kfy()
		{
			if (this.intVariable.Value <= 0)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004211 RID: 16913 RVA: 0x001B5200 File Offset: 0x001B3400
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.intVariable = 0;
		}

		// Token: 0x06004213 RID: 16915 RVA: 0x001B5200 File Offset: 0x001B3400
		public virtual void gvw()
		{
			this.intVariable = 0;
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x001B5200 File Offset: 0x001B3400
		public virtual void jqs()
		{
			this.intVariable = 0;
		}

		// Token: 0x06004215 RID: 16917 RVA: 0x001B51ED File Offset: 0x001B33ED
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.intVariable.Value <= 0)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001412 RID: 5138
		[Tooltip("The int to check if positive")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt intVariable;
	}
}
