using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityDebug
{
	// Token: 0x02000422 RID: 1058
	[TaskDescription("LogFormat is analgous to Debug.LogFormat().\nIt takes format string, substitutes arguments supplied a '{0-4}' and returns success.\nAny fields or arguments not supplied are ignored.It can be used for debugging.")]
	[TaskIcon("{SkinColor}LogIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class LogFormat : Action
	{
		// Token: 0x060043DD RID: 17373 RVA: 0x001B8430 File Offset: 0x001B6630
		public virtual TaskStatus loj()
		{
			this.buildParamsArray();
			bool value = this.logError.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060043DE RID: 17374 RVA: 0x001B8448 File Offset: 0x001B6648
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private object[] buildParamsArray()
		{
			object[] array;
			if (this.isValid(this.arg3))
			{
				array = new object[]
				{
					null,
					null,
					null,
					this.arg3.GetValue()
				};
				array[2] = this.arg2.GetValue();
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg2))
			{
				array = new object[]
				{
					null,
					null,
					this.arg2.GetValue()
				};
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg1))
			{
				array = new object[]
				{
					null,
					this.arg1.GetValue()
				};
				array[0] = this.arg0.GetValue();
			}
			else
			{
				if (!this.isValid(this.arg0))
				{
					return null;
				}
				array = new object[] { this.arg0.GetValue() };
			}
			return array;
		}

		// Token: 0x060043DF RID: 17375 RVA: 0x001B8544 File Offset: 0x001B6744
		private object[] ljo()
		{
			object[] array;
			if (this.isValid(this.arg3))
			{
				array = new object[]
				{
					null,
					null,
					null,
					this.arg3.GetValue()
				};
				array[2] = this.arg2.GetValue();
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg2))
			{
				array = new object[]
				{
					null,
					null,
					this.arg2.GetValue()
				};
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg1))
			{
				array = new object[]
				{
					null,
					this.arg1.GetValue()
				};
				array[0] = this.arg0.GetValue();
			}
			else
			{
				if (!this.isValid(this.arg0))
				{
					return null;
				}
				array = new object[] { this.arg0.GetValue() };
			}
			return array;
		}

		// Token: 0x060043E0 RID: 17376 RVA: 0x001B8430 File Offset: 0x001B6630
		public virtual TaskStatus fmy()
		{
			this.buildParamsArray();
			bool value = this.logError.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060043E1 RID: 17377 RVA: 0x001B8640 File Offset: 0x001B6840
		private object[] jtm()
		{
			object[] array;
			if (this.isValid(this.arg3))
			{
				array = new object[]
				{
					null,
					null,
					null,
					this.arg3.GetValue()
				};
				array[2] = this.arg2.GetValue();
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg2))
			{
				array = new object[]
				{
					null,
					null,
					this.arg2.GetValue()
				};
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg1))
			{
				array = new object[]
				{
					null,
					this.arg1.GetValue()
				};
				array[0] = this.arg0.GetValue();
			}
			else
			{
				if (!this.isValid(this.arg0))
				{
					return null;
				}
				array = new object[] { this.arg0.GetValue() };
			}
			return array;
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x001B8430 File Offset: 0x001B6630
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.buildParamsArray();
			bool value = this.logError.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x001B873C File Offset: 0x001B693C
		private object[] jee()
		{
			object[] array;
			if (this.isValid(this.arg3))
			{
				array = new object[]
				{
					null,
					null,
					null,
					this.arg3.GetValue()
				};
				array[2] = this.arg2.GetValue();
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg2))
			{
				array = new object[]
				{
					null,
					null,
					this.arg2.GetValue()
				};
				array[1] = this.arg1.GetValue();
				array[0] = this.arg0.GetValue();
			}
			else if (this.isValid(this.arg1))
			{
				array = new object[]
				{
					null,
					this.arg1.GetValue()
				};
				array[0] = this.arg0.GetValue();
			}
			else
			{
				if (!this.isValid(this.arg0))
				{
					return null;
				}
				array = new object[] { this.arg0.GetValue() };
			}
			return array;
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x001B8837 File Offset: 0x001B6A37
		public virtual void fdd()
		{
			this.textFormat = string.Empty;
			this.logError = false;
			this.arg0 = null;
			this.arg1 = null;
			this.arg2 = null;
			this.arg3 = null;
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x001B8871 File Offset: 0x001B6A71
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool isValid(SharedVariable sv)
		{
			return sv != null && !sv.IsNone;
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x001B8837 File Offset: 0x001B6A37
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.textFormat = string.Empty;
			this.logError = false;
			this.arg0 = null;
			this.arg1 = null;
			this.arg2 = null;
			this.arg3 = null;
		}

		// Token: 0x060043E7 RID: 17383 RVA: 0x001B8430 File Offset: 0x001B6630
		public virtual TaskStatus frn()
		{
			this.buildParamsArray();
			bool value = this.logError.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060043E8 RID: 17384 RVA: 0x001B8871 File Offset: 0x001B6A71
		private bool duo(SharedVariable sv)
		{
			return sv != null && !sv.IsNone;
		}

		// Token: 0x060043E9 RID: 17385 RVA: 0x001B8837 File Offset: 0x001B6A37
		public virtual void kbo()
		{
			this.textFormat = string.Empty;
			this.logError = false;
			this.arg0 = null;
			this.arg1 = null;
			this.arg2 = null;
			this.arg3 = null;
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x001B8837 File Offset: 0x001B6A37
		public virtual void dwk()
		{
			this.textFormat = string.Empty;
			this.logError = false;
			this.arg0 = null;
			this.arg1 = null;
			this.arg2 = null;
			this.arg3 = null;
		}

		// Token: 0x040014B2 RID: 5298
		[Tooltip("Text format with {0}, {1}, etc")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString textFormat;

		// Token: 0x040014B3 RID: 5299
		[Tooltip("Is this text an error?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool logError;

		// Token: 0x040014B4 RID: 5300
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable arg0;

		// Token: 0x040014B5 RID: 5301
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable arg1;

		// Token: 0x040014B6 RID: 5302
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable arg2;

		// Token: 0x040014B7 RID: 5303
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable arg3;
	}
}
