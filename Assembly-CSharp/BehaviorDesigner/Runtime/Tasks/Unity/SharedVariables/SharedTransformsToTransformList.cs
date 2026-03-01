using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200034E RID: 846
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedTransformList values from the Transforms. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SharedTransformsToTransformList : Action
	{
		// Token: 0x06003CAD RID: 15533 RVA: 0x001A794E File Offset: 0x001A5B4E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			this.storedTransformList.Value = new List<Transform>();
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x001A7960 File Offset: 0x001A5B60
		public virtual TaskStatus lrb()
		{
			if (this.transforms == null || this.transforms.Length == 0)
			{
				return TaskStatus.Failure;
			}
			this.storedTransformList.Value.Clear();
			for (int i = 0; i < this.transforms.Length; i++)
			{
				this.storedTransformList.Value.Add(this.transforms[i].Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x001A79C1 File Offset: 0x001A5BC1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.transforms = null;
			this.storedTransformList = null;
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x001A79D4 File Offset: 0x001A5BD4
		public virtual TaskStatus gpo()
		{
			if (this.transforms == null || this.transforms.Length == 0)
			{
				return TaskStatus.Failure;
			}
			this.storedTransformList.Value.Clear();
			for (int i = 0; i < this.transforms.Length; i++)
			{
				this.storedTransformList.Value.Add(this.transforms[i].Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x001A794E File Offset: 0x001A5B4E
		public virtual void ihh()
		{
			this.storedTransformList.Value = new List<Transform>();
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x001A7A38 File Offset: 0x001A5C38
		public virtual TaskStatus frc()
		{
			if (this.transforms == null || this.transforms.Length == 0)
			{
				return TaskStatus.Failure;
			}
			this.storedTransformList.Value.Clear();
			for (int i = 0; i < this.transforms.Length; i++)
			{
				this.storedTransformList.Value.Add(this.transforms[i].Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x001A794E File Offset: 0x001A5B4E
		public virtual void cjc()
		{
			this.storedTransformList.Value = new List<Transform>();
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x001A794E File Offset: 0x001A5B4E
		public virtual void ere()
		{
			this.storedTransformList.Value = new List<Transform>();
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x001A7A9C File Offset: 0x001A5C9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.transforms == null || this.transforms.Length == 0)
			{
				return TaskStatus.Failure;
			}
			this.storedTransformList.Value.Clear();
			for (int i = 0; i < this.transforms.Length; i++)
			{
				this.storedTransformList.Value.Add(this.transforms[i].Value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x040011CB RID: 4555
		[Tooltip("The Transforms value")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform[] transforms;

		// Token: 0x040011CC RID: 4556
		[RequiredField]
		[Tooltip("The SharedTransformList to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransformList storedTransformList;
	}
}
