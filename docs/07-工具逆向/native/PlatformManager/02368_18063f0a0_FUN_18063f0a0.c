
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063f0a0(undefined8 *param_1,undefined8 *param_2,undefined4 param_3,undefined8 *param_4)

{
  undefined1 auStack_78 [32];
  undefined8 *puStack_58;
  undefined8 uStack_50;
  undefined8 *puStack_48;
  undefined8 *puStack_40;
  ulonglong uStack_38;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  *param_1 = &UNK_1807e4a30;
  puStack_58 = param_1;
  puStack_48 = param_2;
  puStack_40 = param_4;
  FUN_180581460(param_1 + 1);
  FUN_180581460(param_1 + 5,param_4);
  *(undefined4 *)(param_1 + 9) = param_3;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  param_1[0x11] = 0;
  *(undefined8 *)((longlong)param_1 + 0x4c) = 0;
  *(undefined8 *)((longlong)param_1 + 0x54) = 0;
  *(undefined8 *)((longlong)param_1 + 0x5c) = 0;
  *(undefined8 *)((longlong)param_1 + 100) = 0;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  FUN_1806406c0(param_1,param_1 + 1);
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  if (0xf < (ulonglong)param_4[3]) {
    __3_YAXPEAX_Z(*param_4);
  }
  param_4[3] = 0xf;
  param_4[2] = 0;
  *(undefined1 *)param_4 = 0;
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_78);
  return;
}

