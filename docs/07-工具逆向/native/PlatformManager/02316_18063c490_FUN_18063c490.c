
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063c490(undefined2 *param_1,undefined4 param_2)

{
  longlong lVar1;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  short asStack_98 [64];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  lVar1 = 0;
  uStack_a8 = 0;
  swprintf_s(asStack_98,0x40,&UNK_1807e3d08,param_2);
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  if (asStack_98[0] != 0) {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (asStack_98[lVar1] != 0);
  }
  FUN_180582c10(param_1,asStack_98,lVar1);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_c8);
  return;
}

