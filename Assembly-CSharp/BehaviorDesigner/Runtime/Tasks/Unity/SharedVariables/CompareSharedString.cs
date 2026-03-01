using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000336 RID: 822
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedString : Conditional
	{
		// Token: 0x06003C07 RID: 15367 RVA: 0x001A6DC9 File Offset: 0x001A4FC9
		public virtual TaskStatus cef()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x001A6DC9 File Offset: 0x001A4FC9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x001A6DEB File Offset: 0x001A4FEB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = a.s();
			this.compareTo = a.s();
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x001A6E0D File Offset: 0x001A500D
		public virtual void ry()
		{
			this.variable = a.xtu();
			this.compareTo = a.xtv();
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x001A6E2F File Offset: 0x001A502F
		public virtual void ota()
		{
			this.variable = a.xtw();
			this.compareTo = a.xtx();
		}

		// Token: 0x06003C0C RID: 15372 RVA: 0x001A6DC9 File Offset: 0x001A4FC9
		public virtual TaskStatus hsn()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x001A6DC9 File Offset: 0x001A4FC9
		public virtual TaskStatus lpp()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400119A RID: 4506
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString variable;

		// Token: 0x0400119B RID: 4507
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString compareTo;
	}
}
