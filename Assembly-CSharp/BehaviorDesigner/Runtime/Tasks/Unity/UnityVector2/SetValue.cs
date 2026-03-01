using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2
{
	// Token: 0x020002F3 RID: 755
	[TaskCategory("Unity/Vector2")]
	[TaskDescription("Sets the value of the Vector2.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetValue : Action
	{
		// Token: 0x060039B0 RID: 14768 RVA: 0x001A1613 File Offset: 0x0019F813
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x001A162C File Offset: 0x0019F82C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector2Value = Vector2.zero;
			this.vector2Variable = Vector2.zero;
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x001A162C File Offset: 0x0019F82C
		public virtual void okj()
		{
			this.vector2Value = Vector2.zero;
			this.vector2Variable = Vector2.zero;
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x001A1613 File Offset: 0x0019F813
		public virtual TaskStatus kfc()
		{
			this.vector2Variable.Value = this.vector2Value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x001A162C File Offset: 0x0019F82C
		public virtual void nty()
		{
			this.vector2Value = Vector2.zero;
			this.vector2Variable = Vector2.zero;
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x001A162C File Offset: 0x0019F82C
		public virtual void mbt()
		{
			this.vector2Value = Vector2.zero;
			this.vector2Variable = Vector2.zero;
		}

		// Token: 0x040010B6 RID: 4278
		[Tooltip("The Vector2 to get the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Value;

		// Token: 0x040010B7 RID: 4279
		[Tooltip("The Vector2 to set the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 vector2Variable;
	}
}
