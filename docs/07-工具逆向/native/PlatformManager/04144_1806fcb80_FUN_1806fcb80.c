
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fcb80(longlong param_1,undefined8 *param_2,ulonglong param_3,longlong param_4)

{
  undefined8 uVar1;
  undefined1 auStack_68 [32];
  undefined1 uStack_48;
  longlong lStack_38;
  longlong alStack_30 [2];
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_48 = uRam000000018085ce94;
  *(undefined8 *)(param_4 + 0x18) = 0;
  lStack_38 = param_4;
  FUN_1806f97d0(*(undefined8 *)(*(longlong *)(param_1 + 0x20) + param_3 * 8),alStack_30,0,&lStack_38
               );
  uVar1 = *(undefined8 *)(alStack_30[0] + 0x20);
  param_2[1] = param_1;
  param_2[2] = param_3 & 0xfffffffffffffffe;
  param_2[3] = alStack_30[0];
  *param_2 = uVar1;
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_68);
  return;
}

