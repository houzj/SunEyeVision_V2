
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805867f0(undefined8 param_1,int param_2,longlong param_3)

{
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  longlong lStack_30;
  int iStack_28;
  undefined1 uStack_24;
  undefined4 uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uStack_20 = 0;
  if (param_2 < 0) {
    iStack_28 = -param_2;
    uStack_24 = 0x2d;
  }
  else {
    iStack_28 = param_2;
    if ((*(byte *)(param_3 + 0x10) & 1) == 0) goto code_r0x00018058684e;
    uStack_24 = 0x20;
    if ((*(byte *)(param_3 + 0x10) & 2) != 0) {
      uStack_24 = 0x2b;
    }
  }
  uStack_20 = 1;
code_r0x00018058684e:
  uStack_38 = param_1;
  lStack_30 = param_3;
  func_0x000180587bb0(*(undefined1 *)(param_3 + 0x11),&uStack_38);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

