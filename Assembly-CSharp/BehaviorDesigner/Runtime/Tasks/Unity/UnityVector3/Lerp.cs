using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002DB RID: 731
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Lerp the Vector3 by an amount.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Lerp : Action
	{
		// Token: 0x0600391D RID: 14621 RVA: 0x001A0031 File Offset: 0x0019E231
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector3.Value, this.toVector3.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x001A0031 File Offset: 0x0019E231
		public virtual TaskStatus mnc()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector3.Value, this.toVector3.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003920 RID: 14624 RVA: 0x001A0068 File Offset: 0x0019E268
		public virtual void hix()
		{
			this.fromVector3 = (this.toVector3 = (this.storeResult = Vector3.zero));
			this.lerpAmount = 7251f;
		}

		// Token: 0x06003921 RID: 14625 RVA: 0x001A00A8 File Offset: 0x0019E2A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.fromVector3 = (this.toVector3 = (this.storeResult = Vector3.zero));
			this.lerpAmount = 0f;
		}

		// Token: 0x06003922 RID: 14626 RVA: 0x001A0031 File Offset: 0x0019E231
		public virtual TaskStatus fjd()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector3.Value, this.toVector3.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x001A0031 File Offset: 0x0019E231
		public virtual TaskStatus ldm()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector3.Value, this.toVector3.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003924 RID: 14628 RVA: 0x001A00E8 File Offset: 0x0019E2E8
		public virtual void hsy()
		{
			this.fromVector3 = (this.toVector3 = (this.storeResult = Vector3.zero));
			this.lerpAmount = 773f;
		}

		// Token: 0x06003925 RID: 14629 RVA: 0x001A0031 File Offset: 0x0019E231
		public virtual TaskStatus gzj()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector3.Value, this.toVector3.Value, this.lerpAmount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x001A0128 File Offset: 0x0019E328
		public virtual void jin()
		{
			this.fromVector3 = (this.toVector3 = (this.storeResult = Vector3.zero));
			this.lerpAmount = -6354f;
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x001A0168 File Offset: 0x0019E368
		public virtual void gxa()
		{
			this.fromVector3 = (this.toVector3 = (this.storeResult = Vector3.zero));
			this.lerpAmount = 4425f;
		}

		// Token: 0x0400106D RID: 4205
		[Tooltip("The from value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 fromVector3;

		// Token: 0x0400106E RID: 4206
		[Tooltip("The to value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 toVector3;

		// Token: 0x0400106F RID: 4207
		[Tooltip("The amount to lerp")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat lerpAmount;

		// Token: 0x04001070 RID: 4208
		[Tooltip("The lerp resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
