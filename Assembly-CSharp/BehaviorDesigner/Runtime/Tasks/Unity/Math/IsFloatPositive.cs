using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E6 RID: 998
	[TaskCategory("Unity/Math")]
	[TaskDescription("Is the float a positive value?")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsFloatPositive : Conditional
	{
		// Token: 0x0600420A RID: 16906 RVA: 0x001B517F File Offset: 0x001B337F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.floatVariable.Value <= 0f)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600420C RID: 16908 RVA: 0x001B5196 File Offset: 0x001B3396
		public virtual TaskStatus lcb()
		{
			if (this.floatVariable.Value <= 7485f)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x001B51AD File Offset: 0x001B33AD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.floatVariable = 0f;
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x001B51BF File Offset: 0x001B33BF
		public virtual TaskStatus oce()
		{
			if (this.floatVariable.Value <= 1893f)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x001B51D6 File Offset: 0x001B33D6
		public virtual TaskStatus hml()
		{
			if (this.floatVariable.Value <= -4816f)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001411 RID: 5137
		[Tooltip("The float to check if positive")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat floatVariable;
	}
}
