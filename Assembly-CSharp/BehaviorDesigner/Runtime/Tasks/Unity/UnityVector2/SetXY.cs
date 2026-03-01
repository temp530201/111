using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002F4 RID: 756
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Sets the X and Y values of the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetXY : Action
	{
		// Token: 0x060039B8 RID: 14776 RVA: 0x001A164E File Offset: 0x0019F84E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.xValue = 0f;
			this.yValue = 0f;
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x001A1680 File Offset: 0x0019F880
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Vector2 value = this.vector2Variable.Value;
			if (!this.xValue.IsNone)
			{
				value.x = this.xValue.Value;
			}
			if (!this.yValue.IsNone)
			{
				value.y = this.yValue.Value;
			}
			this.vector2Variable.Value = value;
			return TaskStatus.Success;
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x001A16E4 File Offset: 0x0019F8E4
		public virtual void fxs()
		{
			this.vector2Variable = Vector2.zero;
			this.xValue = 5799f;
			this.yValue = 9498f;
		}

		// Token: 0x040010B8 RID: 4280
		[Tooltip("The Vector2 to set the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;

		// Token: 0x040010B9 RID: 4281
		[Tooltip("The X value. Set to None to have the value ignored")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat xValue;

		// Token: 0x040010BA RID: 4282
		[Tooltip("The Y value. Set to None to have the value ignored")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat yValue;
	}
}
