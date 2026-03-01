using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003D7 RID: 983
	[TaskCategory("Unity/Math")]
	[TaskDescription("Flips the value of the bool.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class BoolFlip : Action
	{
		// Token: 0x060041C8 RID: 16840 RVA: 0x001B3EC0 File Offset: 0x001B20C0
		public virtual void yi()
		{
			this.boolVariable.Value = false;
		}

		// Token: 0x060041C9 RID: 16841 RVA: 0x001B3ECE File Offset: 0x001B20CE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.boolVariable.Value = !this.boolVariable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060041CB RID: 16843 RVA: 0x001B3EC0 File Offset: 0x001B20C0
		public virtual void fdm()
		{
			this.boolVariable.Value = false;
		}

		// Token: 0x060041CC RID: 16844 RVA: 0x001B3EC0 File Offset: 0x001B20C0
		public virtual void bzl()
		{
			this.boolVariable.Value = false;
		}

		// Token: 0x060041CD RID: 16845 RVA: 0x001B3EC0 File Offset: 0x001B20C0
		public virtual void odd()
		{
			this.boolVariable.Value = false;
		}

		// Token: 0x060041CE RID: 16846 RVA: 0x001B3EC0 File Offset: 0x001B20C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.boolVariable.Value = false;
		}

		// Token: 0x040013D3 RID: 5075
		[Tooltip("The bool to flip the value of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool boolVariable;
	}
}
