using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString
{
	// Token: 0x02000327 RID: 807
	[TaskCategory("Unity/String")]
	[TaskDescription("Sets the variable string to the value string.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetString : Action
	{
		// Token: 0x06003B9A RID: 15258 RVA: 0x001A5E95 File Offset: 0x001A4095
		public virtual TaskStatus ouk()
		{
			this.variable.Value = this.value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x001A5EAE File Offset: 0x001A40AE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = a.s();
			this.value = a.s();
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x001A5ED0 File Offset: 0x001A40D0
		public virtual void bic()
		{
			this.variable = a.xtj();
			this.value = a.xtk();
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x001A5E95 File Offset: 0x001A4095
		public virtual TaskStatus dgn()
		{
			this.variable.Value = this.value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x001A5EF2 File Offset: 0x001A40F2
		public virtual void lhq()
		{
			this.variable = a.xtl();
			this.value = a.xtm();
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x001A5F14 File Offset: 0x001A4114
		public virtual void xw()
		{
			this.variable = a.xtn();
			this.value = a.xto();
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x001A5E95 File Offset: 0x001A4095
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.variable.Value = this.value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001174 RID: 4468
		[Tooltip("The target string")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString variable;

		// Token: 0x04001175 RID: 4469
		[Tooltip("The value string")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString value;
	}
}
