
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ccc20(longlong *param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  longlong lVar5;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  lVar5 = 0;
  uStack_48 = 0;
  iVar1 = *(int *)(param_1[1] + 0x20);
  if (0 < (longlong)iVar1) {
    do {
      lVar2 = *(longlong *)(*(longlong *)(param_1[1] + 0x28) + 8 + lVar5 * 8);
      uVar3 = FUN_1806c2100(auStack_38,lVar2 + 0x18,&UNK_1807db468);
      plVar4 = (longlong *)FUN_1806c82f0(*param_1 + 0x188,uVar3);
      *plVar4 = lVar2;
      if (0xf < uStack_20) {
        func_0x000180745cac(auStack_38[0]);
      }
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_68);
  return;
}

