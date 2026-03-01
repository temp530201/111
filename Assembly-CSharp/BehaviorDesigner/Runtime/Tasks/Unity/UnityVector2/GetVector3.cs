using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002EB RID: 747
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Stores the Vector3 value of the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetVector3 : Action
	{
		// Token: 0x06003980 RID: 14720 RVA: 0x001A0ED1 File Offset: 0x0019F0D1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003981 RID: 14721 RVA: 0x001A0EEF File Offset: 0x0019F0EF
		public virtual void lh()
		{
			this.vector3Variable = Vector2.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x001A0ED1 File Offset: 0x0019F0D1
		public virtual TaskStatus jan()
		{
			this.storeResult.Value = this.vector3Variable.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x001A0EEF File Offset: 0x0019F0EF
		public virtual void bvt()
		{
			this.vector3Variable = Vector2.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x001A0EEF File Offset: 0x0019F0EF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector2.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0400109C RID: 4252
		[Tooltip("The Vector2 to get the Vector3 value of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector3Variable;

		// Token: 0x0400109D RID: 4253
		[Tooltip("The Vector3 value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
