using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000337 RID: 823
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedTransform : Conditional
	{
		// Token: 0x06003C0F RID: 15375 RVA: 0x001A6E54 File Offset: 0x001A5054
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.variable.Value == null && this.compareTo.Value != null)
			{
				return TaskStatus.Failure;
			}
			if (this.variable.Value == null && this.compareTo.Value == null)
			{
				return TaskStatus.Success;
			}
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x001A6ED1 File Offset: 0x001A50D1
		public virtual void kme()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x001A6ED1 File Offset: 0x001A50D1
		public virtual void ene()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x001A6ED1 File Offset: 0x001A50D1
		public virtual void cex()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x001A6ED1 File Offset: 0x001A50D1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x0400119C RID: 4508
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform variable;

		// Token: 0x0400119D RID: 4509
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform compareTo;
	}
}
