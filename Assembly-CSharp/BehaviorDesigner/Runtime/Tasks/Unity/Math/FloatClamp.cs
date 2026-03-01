using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Math
{
	// Token: 0x020003DB RID: 987
	[TaskCategory("Unity/Math")]
	[TaskDescription("Clamps the float between two values.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class FloatClamp : Action
	{
		// Token: 0x060041DB RID: 16859 RVA: 0x001B400C File Offset: 0x001B220C
		public virtual void ltl()
		{
			this.floatVariable = -1910f;
			this.minValue = -9567f;
			this.maxValue = 46f;
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x001B403E File Offset: 0x001B223E
		public virtual void ntk()
		{
			this.floatVariable = 4650f;
			this.minValue = 664f;
			this.maxValue = 8759f;
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x001B4070 File Offset: 0x001B2270
		public virtual TaskStatus bpc()
		{
			this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x001B40A4 File Offset: 0x001B22A4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.floatVariable = 0f;
			this.minValue = 0f;
			this.maxValue = 0f;
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x001B4070 File Offset: 0x001B2270
		public virtual TaskStatus dgs()
		{
			this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041E1 RID: 16865 RVA: 0x001B40D6 File Offset: 0x001B22D6
		public virtual void ofy()
		{
			this.floatVariable = 1095f;
			this.minValue = -5187f;
			this.maxValue = -1027f;
		}

		// Token: 0x060041E2 RID: 16866 RVA: 0x001B4070 File Offset: 0x001B2270
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060041E3 RID: 16867 RVA: 0x001B4070 File Offset: 0x001B2270
		public virtual TaskStatus eey()
		{
			this.floatVariable.Value = Mathf.Clamp(this.floatVariable.Value, this.minValue.Value, this.maxValue.Value);
			return TaskStatus.Success;
		}

		// Token: 0x040013DE RID: 5086
		[Tooltip("The float to clamp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat floatVariable;

		// Token: 0x040013DF RID: 5087
		[Tooltip("The maximum value of the float")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat minValue;

		// Token: 0x040013E0 RID: 5088
		[Tooltip("The maximum value of the float")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat maxValue;
	}
}
