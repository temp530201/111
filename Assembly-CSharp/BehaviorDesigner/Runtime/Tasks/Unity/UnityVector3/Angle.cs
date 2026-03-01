using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D0 RID: 720
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Returns the angle between two Vector3s.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Angle : Action
	{
		// Token: 0x060038DD RID: 14557 RVA: 0x0019F8AF File Offset: 0x0019DAAF
		public virtual void gaj()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = -5343f;
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x0019F8E1 File Offset: 0x0019DAE1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = 0f;
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x0019F913 File Offset: 0x0019DB13
		public virtual void mmr()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = 2297f;
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x0019F945 File Offset: 0x0019DB45
		public virtual void ctl()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = 6714f;
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x0019F977 File Offset: 0x0019DB77
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Angle(this.firstVector3.Value, this.secondVector3.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x0019F9A0 File Offset: 0x0019DBA0
		public virtual void gkv()
		{
			this.firstVector3 = Vector3.zero;
			this.secondVector3 = Vector3.zero;
			this.storeResult = 869f;
		}

		// Token: 0x04001054 RID: 4180
		[Tooltip("The first Vector3")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 firstVector3;

		// Token: 0x04001055 RID: 4181
		[Tooltip("The second Vector3")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 secondVector3;

		// Token: 0x04001056 RID: 4182
		[Tooltip("The angle")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
