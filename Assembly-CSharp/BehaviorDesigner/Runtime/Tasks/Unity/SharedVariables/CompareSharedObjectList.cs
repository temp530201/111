using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000333 RID: 819
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedObjectList : Conditional
	{
		// Token: 0x06003BF6 RID: 15350 RVA: 0x001A6B80 File Offset: 0x001A4D80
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
			if (this.variable.Value.Count != this.compareTo.Value.Count)
			{
				return TaskStatus.Failure;
			}
			for (int i = 0; i < this.variable.Value.Count; i++)
			{
				if (this.variable.Value[i] != this.compareTo.Value[i])
				{
					return TaskStatus.Failure;
				}
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BF7 RID: 15351 RVA: 0x001A6C30 File Offset: 0x001A4E30
		public virtual void mta()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BF8 RID: 15352 RVA: 0x001A6C30 File Offset: 0x001A4E30
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x001A6C30 File Offset: 0x001A4E30
		public virtual void nxu()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x001A6C30 File Offset: 0x001A4E30
		public virtual void jon()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x001A6C30 File Offset: 0x001A4E30
		public virtual void ldf()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x04001194 RID: 4500
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObjectList variable;

		// Token: 0x04001195 RID: 4501
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObjectList compareTo;
	}
}
