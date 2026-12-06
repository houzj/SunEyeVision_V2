
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800742f4(void)

{
  int iVar1;
  longlong *plVar2;
  longlong lVar3;
  int iVar4;
  undefined1 auStack_138 [32];
  undefined1 auStack_118 [256];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  lVar3 = 0;
  iVar4 = 0;
  if (lRam0000000180853738 != 0) {
    plVar2 = (longlong *)0x180853738;
    do {
      iVar1 = FUN_180074194(*plVar2);
      if (iVar1 == 0) {
        func_0x000180746616(auStack_118,&UNK_180778450,
                            *(undefined8 *)((longlong)iVar4 * 8 + 0x180853738));
        FUN_180073de0(0x103,0x202,auStack_118);
        break;
      }
      lVar3 = lVar3 + 1;
      iVar4 = iVar4 + 1;
      plVar2 = (longlong *)(lVar3 * 8 + 0x180853738);
    } while (*plVar2 != 0);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_138);
  return;
}

