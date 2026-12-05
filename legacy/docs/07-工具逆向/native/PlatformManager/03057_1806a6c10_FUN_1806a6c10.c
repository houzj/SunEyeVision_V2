
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a6c10(longlong param_1,undefined1 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  longlong *plVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined1 auStack_88 [32];
  longlong lStack_68;
  undefined4 uStack_60;
  undefined8 uStack_58;
  undefined8 *puStack_50;
  undefined8 *puStack_48;
  ulonglong uStack_40;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_60 = 0;
  plVar1 = (longlong *)(param_1 + 8);
  puStack_50 = param_3;
  puStack_48 = param_4;
  lStack_68 = FUN_1805b2d70(plVar1,param_3);
  if ((lStack_68 == *plVar1) || (iVar2 = FUN_1805b2b90(param_3,lStack_68 + 0x20), iVar2 < 0)) {
    lStack_68 = *plVar1;
  }
  puVar3 = param_4;
  if (lStack_68 != *plVar1) {
    puVar3 = (undefined8 *)(lStack_68 + 0x40);
  }
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180577f30(param_2,puVar3,0,0xffffffffffffffff);
  if (0xf < (ulonglong)param_3[3]) {
    __3_YAXPEAX_Z(*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  if (0xf < (ulonglong)param_4[3]) {
    __3_YAXPEAX_Z(*param_4);
  }
  param_4[3] = 0xf;
  param_4[2] = 0;
  *(undefined1 *)param_4 = 0;
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_88);
  return;
}

