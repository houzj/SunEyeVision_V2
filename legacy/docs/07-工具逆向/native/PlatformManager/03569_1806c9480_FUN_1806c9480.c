
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c9480(char *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  if (*param_1 != '\0') {
    uVar2 = 0;
    uVar4 = uVar2;
    if (*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 5 != 0) {
      do {
        uVar1 = FUN_1806d6330(param_1,auStack_30,uVar2 * 0x20 + *(longlong *)(param_1 + 0x58));
        FUN_180581d00(param_2,uVar1,0,0xffffffffffffffff);
        if (0xf < uStack_18) {
          func_0x000180745cac(auStack_30[0]);
        }
        FUN_180581e20(param_2,&UNK_1807d1954,1);
        uVar3 = (int)uVar4 + 1;
        uVar2 = (ulonglong)(int)uVar3;
        uVar4 = (ulonglong)uVar3;
      } while (uVar2 < (ulonglong)
                       (*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 5));
    }
    if (*(longlong *)(param_1 + 0x28) != 0) {
      uVar1 = FUN_1806d6330(param_1,auStack_30,param_1 + 0x18);
      FUN_180581d00(param_2,uVar1,0,0xffffffffffffffff);
      if (0xf < uStack_18) {
        func_0x000180745cac(auStack_30[0]);
      }
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

