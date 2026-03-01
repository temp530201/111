using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x0200040A RID: 1034
	[TaskCategory("Unity/Input")]
	[TaskDescription("Stores the mouse position.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetMousePosition : Action
	{
		// Token: 0x06004337 RID: 17207 RVA: 0x001B79A2 File Offset: 0x001B5BA2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.mousePosition;
			return TaskStatus.Success;
		}

		// Token: 0x06004338 RID: 17208 RVA: 0x001B79B5 File Offset: 0x001B5BB5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x06004339 RID: 17209 RVA: 0x001B79B5 File Offset: 0x001B5BB5
		public virtual void ipx()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600433A RID: 17210 RVA: 0x001B79B5 File Offset: 0x001B5BB5
		public virtual void inb()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600433C RID: 17212 RVA: 0x001B79A2 File Offset: 0x001B5BA2
		public virtual TaskStatus lfl()
		{
			this.storeResult.Value = Input.mousePosition;
			return TaskStatus.Success;
		}

		// Token: 0x0600433D RID: 17213 RVA: 0x001B79A2 File Offset: 0x001B5BA2
		public virtual TaskStatus ebs()
		{
			this.storeResult.Value = Input.mousePosition;
			return TaskStatus.Success;
		}

		// Token: 0x0600433E RID: 17214 RVA: 0x001B79B5 File Offset: 0x001B5BB5
		public virtual void ed()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600433F RID: 17215 RVA: 0x001B79A2 File Offset: 0x001B5BA2
		public virtual TaskStatus ctw()
		{
			this.storeResult.Value = Input.mousePosition;
			return TaskStatus.Success;
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x001B79B5 File Offset: 0x001B5BB5
		public virtual void jyv()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x06004341 RID: 17217 RVA: 0x001B79A2 File Offset: 0x001B5BA2
		public virtual TaskStatus kop()
		{
			this.storeResult.Value = Input.mousePosition;
			return TaskStatus.Success;
		}

		// Token: 0x04001483 RID: 5251
		[RequiredField]
		[Tooltip("The stored result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
