
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180649d10(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 auStack_88 [32];
  undefined8 *puStack_68;
  undefined8 uStack_60;
  undefined8 *puStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  puStack_68 = param_1;
  puStack_58 = param_2;
  FUN_180640ad0();
  *param_1 = &UNK_1807e4750;
  iVar1 = _Mtx_init(param_1 + 3,2);
  if (iVar1 != 0) {
    __Throw_C_error_std__YAXH_Z(iVar1);
  }
  *param_1 = &UNK_1807e46d0;
  param_1[7] = 7;
  param_1[6] = 0;
  *(undefined2 *)(param_1 + 4) = 0;
  FUN_180582320(param_1 + 4,param_2);
  param_1[8] = param_3;
  param_1[9] = param_4;
  *(undefined4 *)(param_1 + 0xb) = 5;
  *(undefined4 *)((longlong)param_1 + 0x5c) = 10;
  param_1[0xc] = 0;
  param_1[0x10] = 7;
  param_1[0xf] = 0;
  *(undefined2 *)(param_1 + 0xd) = 0;
  uVar2 = FUN_18064ad80(auStack_50,param_1 + 4,0);
  FUN_180640c10(param_1 + 0xb,uVar2,0);
  if (7 < uStack_38) {
    __3_YAXPEAX_Z(auStack_50[0]);
  }
  uVar2 = FUN_180640f00(param_1 + 0xb);
  param_1[10] = uVar2;
  if (7 < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 7;
  param_2[2] = 0;
  *(undefined2 *)param_2 = 0;
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_88);
  return;
}

