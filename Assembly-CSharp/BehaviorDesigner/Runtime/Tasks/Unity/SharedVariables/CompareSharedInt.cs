using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000331 RID: 817
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedInt : Conditional
	{
		// Token: 0x06003BE6 RID: 15334 RVA: 0x001A69E4 File Offset: 0x001A4BE4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x001A6A14 File Offset: 0x001A4C14
		public virtual void izm()
		{
			this.variable = 0;
			this.compareTo = 0;
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x001A6A14 File Offset: 0x001A4C14
		public virtual void jlq()
		{
			this.variable = 0;
			this.compareTo = 0;
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x001A6A14 File Offset: 0x001A4C14
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = 0;
			this.compareTo = 0;
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x001A6A30 File Offset: 0x001A4C30
		public virtual TaskStatus grn()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x001A6A14 File Offset: 0x001A4C14
		public virtual void mxv()
		{
			this.variable = 0;
			this.compareTo = 0;
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x001A6A14 File Offset: 0x001A4C14
		public virtual void mdr()
		{
			this.variable = 0;
			this.compareTo = 0;
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x001A6A60 File Offset: 0x001A4C60
		public virtual TaskStatus oac()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BEF RID: 15343 RVA: 0x001A6A90 File Offset: 0x001A4C90
		public virtual TaskStatus dyl()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BF0 RID: 15344 RVA: 0x001A6AC0 File Offset: 0x001A4CC0
		public virtual TaskStatus mgh()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001190 RID: 4496
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt variable;

		// Token: 0x04001191 RID: 4497
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt compareTo;
	}
}
