
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180653200(longlong param_1,undefined4 *param_2)

{
  undefined4 uVar1;
  undefined1 *puVar2;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  param_2[5] = *(undefined4 *)(param_1 + 0x50);
  if (param_2 + 6 != (undefined4 *)(param_1 + 0x98)) {
    FUN_180577f30(param_2 + 6,(undefined4 *)(param_1 + 0x98),0,0xffffffffffffffff);
  }
  if (param_2 + 0xe != (undefined4 *)(param_1 + 0x78)) {
    FUN_180577f30(param_2 + 0xe,(undefined4 *)(param_1 + 0x78),0,0xffffffffffffffff);
  }
  param_2[1] = 0;
  FUN_180577de0(param_2 + 0x16,&UNK_1807c90ad,0);
  uStack_18 = 0xf;
  uStack_20 = 0;
  uStack_30 = 0;
  FUN_180577f30(&uStack_30,param_1 + 0xb8,0,0xffffffffffffffff);
  puVar2 = &uStack_30;
  if (0xf < uStack_18) {
    puVar2 = (undefined1 *)CONCAT71(uStack_2f,uStack_30);
  }
  uVar1 = atoi(puVar2);
  *param_2 = uVar1;
  param_2[2] = *(undefined4 *)(param_1 + 0x1a0);
  param_2[3] = *(undefined4 *)(param_1 + 0x1a4);
  param_2[4] = *(undefined4 *)(param_1 + 0x1a8);
  if (param_2 + 0x26 != (undefined4 *)(param_1 + 0xd8)) {
    FUN_180577f30(param_2 + 0x26,(undefined4 *)(param_1 + 0xd8),0,0xffffffffffffffff);
  }
  if (0xf < uStack_18) {
    __3_YAXPEAX_Z(CONCAT71(uStack_2f,uStack_30));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

