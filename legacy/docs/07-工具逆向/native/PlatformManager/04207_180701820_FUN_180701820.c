
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180701820(undefined8 param_1,char *param_2,undefined8 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_68 [32];
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  lVar3 = 0;
  while( true ) {
    if (*param_2 == '\0') {
      lVar1 = 0;
    }
    else {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (param_2[lVar1] != '\0');
    }
    lVar1 = FUN_1805fb530(param_1,param_2,lVar3,lVar1);
    if (lVar1 == -1) break;
    uVar2 = FUN_1805815f0(param_1,auStack_40,lVar3);
    FUN_180638fa0(param_3,uVar2);
    if (0xf < uStack_28) {
      func_0x000180745cac(auStack_40[0]);
    }
    lVar3 = lVar1 + 1;
  }
  uVar2 = FUN_1805815f0(param_1,auStack_40,lVar3,0xffffffffffffffff);
  FUN_180638fa0(param_3,uVar2);
  if (0xf < uStack_28) {
    func_0x000180745cac(auStack_40[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_68);
  return;
}

