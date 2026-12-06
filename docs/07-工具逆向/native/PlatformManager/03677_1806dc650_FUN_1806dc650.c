
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dc650(longlong param_1,undefined8 param_2)

{
  char cVar1;
  longlong lVar2;
  undefined1 auStack_138 [32];
  longlong *plStack_118;
  longlong *plStack_110;
  undefined8 uStack_108;
  undefined1 auStack_f8 [224];
  ulonglong uStack_18;
  
  uStack_108 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  if (*(longlong *)(param_1 + 8) != 0) {
    FUN_1806e2ae0(*(longlong *)(param_1 + 0x20) + 0x18,&plStack_118,param_2);
    lVar2 = 0;
    if (plStack_118 != plStack_110) {
      do {
        lVar2 = lVar2 + 1;
        plStack_118 = (longlong *)*plStack_118;
      } while (plStack_118 != plStack_110);
      if (lVar2 != 0) goto code_r0x0001806dc733;
    }
    FUN_180706c70(auStack_f8);
    cVar1 = (**(code **)(**(longlong **)(param_1 + 8) + 8))
                      (*(longlong **)(param_1 + 8),param_2,auStack_f8);
    if ((cVar1 == '\0') || (lVar2 = FUN_1806cbcc0(param_1,auStack_f8), lVar2 == 0)) {
      FUN_1806c4050(*(longlong *)(param_1 + 0x20) + 0x18,&plStack_118,param_2,uRam000000018085cdcc);
    }
    FUN_1807070b0(auStack_f8);
  }
code_r0x0001806dc733:
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_138);
  return;
}

