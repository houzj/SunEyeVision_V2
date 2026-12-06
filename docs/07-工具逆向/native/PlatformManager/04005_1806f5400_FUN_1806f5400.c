
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f5400(undefined1 *param_1,undefined8 param_2,undefined8 *param_3,int param_4)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined8 uStack_50;
  undefined1 *puStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_58 = 0;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  puStack_48 = param_1;
  FUN_180577f30(param_1,param_2,0,0xffffffffffffffff);
  uStack_58 = 1;
  if (*(char *)((longlong)param_3 + 0x44) == '\0') {
    FUN_180581d00(param_1,*param_3,0,0xffffffffffffffff);
  }
  else {
    FUN_180581e20(param_1,&UNK_18076716c,1);
    FUN_180581d00(param_1,param_3[1],0,0xffffffffffffffff);
    FUN_180581e20(param_1,&UNK_180765800,1);
  }
  if (param_4 != -1) {
    FUN_180581e20(param_1,&UNK_1807699c8,1);
    uVar1 = FUN_180701630(auStack_40,param_4);
    FUN_180581d00(param_1,uVar1,0,0xffffffffffffffff);
    if (0xf < uStack_28) {
      func_0x000180745cac(auStack_40[0]);
    }
    FUN_180581e20(param_1,&UNK_180765904,1);
  }
  FUN_180581e20(param_1,&UNK_1807cfcb0,1);
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}

