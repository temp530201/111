using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003E1 RID: 993
	[TaskCategory("Unity/Math")]
	[TaskDescription("Clamps the int between two values.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IntClamp : Action
	{
		// Token: 0x060041F8 RID: 16888 RVA: 0x001B4AC4 File Offset: 0x001B2CC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.intVariable = 0;
			this.minValue = 0;
			this.maxValue = 0;
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x001B4AC4 File Offset: 0x001B2CC4
		public virtual void fto()
		{
			this.intVariable = 0;
			this.minValue = 0;
			this.maxValue = 0;
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x001B4AEA File Offset: 0x001B2CEA
		public virtual TaskStatus ggw()
		{
			this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041FB RID: 16891 RVA: 0x001B4AEA File Offset: 0x001B2CEA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x001B4AEA File Offset: 0x001B2CEA
		public virtual TaskStatus fcg()
		{
			this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x001B4AEA File Offset: 0x001B2CEA
		public virtual TaskStatus ccj()
		{
			this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040013F8 RID: 5112
		[Tooltip("The int to clamp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt intVariable;

		// Token: 0x040013F9 RID: 5113
		[Tooltip("The maximum value of the int")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt minValue;

		// Token: 0x040013FA RID: 5114
		[Tooltip("The maximum value of the int")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt maxValue;
	}
}
