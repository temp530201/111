using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002E3 RID: 739
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Sets the X, Y, and Z values of the Vector3.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetXYZ : Action
	{
		// Token: 0x06003951 RID: 14673 RVA: 0x001A0944 File Offset: 0x0019EB44
		public virtual TaskStatus nid()
		{
			Vector3 value = this.vector3Variable.Value;
			if (!this.xValue.IsNone)
			{
				value.x = this.xValue.Value;
			}
			if (!this.yValue.IsNone)
			{
				value.y = this.yValue.Value;
			}
			if (!this.zValue.IsNone)
			{
				value.z = this.zValue.Value;
			}
			this.vector3Variable.Value = value;
			return TaskStatus.Success;
		}

		// Token: 0x06003952 RID: 14674 RVA: 0x001A09C8 File Offset: 0x0019EBC8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.xValue = (this.yValue = (this.zValue = 0f));
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x001A0A08 File Offset: 0x0019EC08
		public virtual TaskStatus nrb()
		{
			Vector3 value = this.vector3Variable.Value;
			if (!this.xValue.IsNone)
			{
				value.x = this.xValue.Value;
			}
			if (!this.yValue.IsNone)
			{
				value.y = this.yValue.Value;
			}
			if (!this.zValue.IsNone)
			{
				value.z = this.zValue.Value;
			}
			this.vector3Variable.Value = value;
			return TaskStatus.Success;
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x001A0A8C File Offset: 0x0019EC8C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			Vector3 value = this.vector3Variable.Value;
			if (!this.xValue.IsNone)
			{
				value.x = this.xValue.Value;
			}
			if (!this.yValue.IsNone)
			{
				value.y = this.yValue.Value;
			}
			if (!this.zValue.IsNone)
			{
				value.z = this.zValue.Value;
			}
			this.vector3Variable.Value = value;
			return TaskStatus.Success;
		}

		// Token: 0x04001089 RID: 4233
		[Tooltip("The Vector3 to set the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;

		// Token: 0x0400108A RID: 4234
		[Tooltip("The X value. Set to None to have the value ignored")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat xValue;

		// Token: 0x0400108B RID: 4235
		[Tooltip("The Y value. Set to None to have the value ignored")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat yValue;

		// Token: 0x0400108C RID: 4236
		[Tooltip("The Z value. Set to None to have the value ignored")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat zValue;
	}
}
