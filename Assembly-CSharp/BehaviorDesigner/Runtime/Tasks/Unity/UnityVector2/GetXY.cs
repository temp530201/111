using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002EC RID: 748
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Stores the X and Y values of the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetXY : Action
	{
		// Token: 0x06003985 RID: 14725 RVA: 0x001A0F11 File Offset: 0x0019F111
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeX.Value = this.vector2Variable.Value.x;
			this.storeY.Value = this.vector2Variable.Value.y;
			return TaskStatus.Success;
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x001A0F11 File Offset: 0x0019F111
		public virtual TaskStatus lew()
		{
			this.storeX.Value = this.vector2Variable.Value.x;
			this.storeY.Value = this.vector2Variable.Value.y;
			return TaskStatus.Success;
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x001A0F11 File Offset: 0x0019F111
		public virtual TaskStatus ekd()
		{
			this.storeX.Value = this.vector2Variable.Value.x;
			this.storeY.Value = this.vector2Variable.Value.y;
			return TaskStatus.Success;
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x001A0F4C File Offset: 0x0019F14C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.storeX = (this.storeY = 0f);
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x001A0F84 File Offset: 0x0019F184
		public virtual void kvx()
		{
			this.vector2Variable = Vector2.zero;
			this.storeX = (this.storeY = 136f);
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x001A0FBC File Offset: 0x0019F1BC
		public virtual void lao()
		{
			this.vector2Variable = Vector2.zero;
			this.storeX = (this.storeY = -5200f);
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x001A0FF4 File Offset: 0x0019F1F4
		public virtual void ju()
		{
			this.vector2Variable = Vector2.zero;
			this.storeX = (this.storeY = 8330f);
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x001A102C File Offset: 0x0019F22C
		public virtual void lwo()
		{
			this.vector2Variable = Vector2.zero;
			this.storeX = (this.storeY = 1213f);
		}

		// Token: 0x0400109E RID: 4254
		[Tooltip("The Vector2 to get the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;

		// Token: 0x0400109F RID: 4255
		[Tooltip("The X value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeX;

		// Token: 0x040010A0 RID: 4256
		[Tooltip("The Y value")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeY;
	}
}
