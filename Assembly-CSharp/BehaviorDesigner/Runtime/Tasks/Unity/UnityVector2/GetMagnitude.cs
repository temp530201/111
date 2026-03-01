using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002E7 RID: 743
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Stores the magnitude of the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMagnitude : Action
	{
		// Token: 0x06003964 RID: 14692 RVA: 0x001A0CB8 File Offset: 0x0019EEB8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = this.vector2Variable.Value.magnitude;
			return TaskStatus.Success;
		}

		// Token: 0x06003965 RID: 14693 RVA: 0x001A0CE4 File Offset: 0x0019EEE4
		public virtual void lup()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = 6625f;
		}

		// Token: 0x06003967 RID: 14695 RVA: 0x001A0D08 File Offset: 0x0019EF08
		public virtual TaskStatus dtm()
		{
			this.storeResult.Value = this.vector2Variable.Value.magnitude;
			return TaskStatus.Success;
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x001A0D34 File Offset: 0x0019EF34
		public virtual TaskStatus enh()
		{
			this.storeResult.Value = this.vector2Variable.Value.magnitude;
			return TaskStatus.Success;
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x001A0D60 File Offset: 0x0019EF60
		public virtual TaskStatus jtd()
		{
			this.storeResult.Value = this.vector2Variable.Value.magnitude;
			return TaskStatus.Success;
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x001A0D8C File Offset: 0x0019EF8C
		public virtual void lrt()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = -7757f;
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x001A0DAE File Offset: 0x0019EFAE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = 0f;
		}

		// Token: 0x0600396C RID: 14700 RVA: 0x001A0DD0 File Offset: 0x0019EFD0
		public virtual void mmi()
		{
			this.vector2Variable = Vector2.zero;
			this.storeResult = 1363f;
		}

		// Token: 0x04001096 RID: 4246
		[Tooltip("The Vector2 to get the magnitude of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;

		// Token: 0x04001097 RID: 4247
		[Tooltip("The magnitude of the vector")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
