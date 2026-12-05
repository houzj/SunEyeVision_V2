
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180584190(longlong param_1,undefined8 param_2)

{
  undefined1 *puVar1;
  undefined1 *puVar2;
  undefined1 *puVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 auStack_b8 [32];
  longlong lStack_98;
  undefined8 uStack_90;
  undefined1 auStack_88 [48];
  undefined1 auStack_58 [48];
  ulonglong uStack_28;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  lStack_98 = param_1;
  __Getlconv__Locinfo_std__QEBAPEBUlconv__XZ(param_2);
  __Getcvt__Locinfo_std__QEBA_AU_Cvtvec__XZ(param_2,auStack_88);
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x28) = 0;
  __Getcvt__Locinfo_std__QEBA_AU_Cvtvec__XZ(param_2,auStack_58);
  puVar2 = (undefined1 *)func_0x000180745af4(1);
  *puVar2 = 0;
  *(undefined1 **)(param_1 + 0x10) = puVar2;
  puVar2 = (undefined1 *)__Getfalse__Locinfo_std__QEBAPEBDXZ(param_2);
  lVar4 = -1;
  do {
    lVar5 = lVar4;
    lVar4 = lVar5 + 1;
  } while (puVar2[lVar4] != '\0');
  lVar5 = lVar5 + 2;
  puVar3 = (undefined1 *)func_0x000180745af4(lVar5);
  puVar1 = puVar3;
  for (; lVar5 != 0; lVar5 = lVar5 + -1) {
    *puVar1 = *puVar2;
    puVar1 = puVar1 + 1;
    puVar2 = puVar2 + 1;
  }
  *(undefined1 **)(param_1 + 0x20) = puVar3;
  puVar2 = (undefined1 *)__Gettrue__Locinfo_std__QEBAPEBDXZ(param_2);
  lVar4 = -1;
  do {
    lVar5 = lVar4;
    lVar4 = lVar5 + 1;
  } while (puVar2[lVar4] != '\0');
  lVar5 = lVar5 + 2;
  puVar3 = (undefined1 *)func_0x000180745af4(lVar5);
  puVar1 = puVar3;
  for (; lVar5 != 0; lVar5 = lVar5 + -1) {
    *puVar1 = *puVar2;
    puVar1 = puVar1 + 1;
    puVar2 = puVar2 + 1;
  }
  *(undefined1 **)(param_1 + 0x28) = puVar3;
  *(undefined2 *)(param_1 + 0x18) = 0x2c2e;
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_b8);
  return;
}

