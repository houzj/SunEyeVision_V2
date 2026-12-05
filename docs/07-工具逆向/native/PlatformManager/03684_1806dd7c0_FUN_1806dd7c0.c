
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dd7c0(undefined8 param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  undefined4 uStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uStack_78 = 0;
  iVar4 = 0;
  if (0 < *(int *)(param_2 + 0x78)) {
    lVar5 = 0;
    do {
      FUN_1806dd950(param_1,(longlong)iVar4 * 0x90 + *(longlong *)(param_2 + 0x88),
                    *(undefined8 *)(lVar5 + 8 + *(longlong *)(param_3 + 0xb8)));
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
    } while (iVar4 < *(int *)(param_2 + 0x78));
  }
  iVar4 = 0;
  if (0 < *(int *)(param_2 + 0x48)) {
    lVar5 = 0;
    do {
      FUN_1806ddb90(param_1,(longlong)iVar4 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(lVar5 + 8 + *(longlong *)(param_3 + 0x70)));
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
    } while (iVar4 < *(int *)(param_2 + 0x48));
  }
  iVar4 = 0;
  if (0 < *(int *)(param_2 + 0x58)) {
    lVar6 = 0;
    lVar5 = 0;
    do {
      uVar1 = *(undefined8 *)(*(longlong *)(param_3 + 0x88) + 8 + lVar5);
      lVar2 = *(longlong *)(param_2 + 0x60);
      if ((0 < *(int *)(lVar2 + 0x2c + lVar6)) &&
         (*(int *)(*(longlong *)(lVar2 + 0x30 + lVar6) + 0x10) != 0)) {
        uVar3 = *(undefined8 *)(lVar2 + 8 + lVar6);
        uStack_50 = 0xf;
        uStack_58 = 0;
        uStack_68 = 0;
        FUN_180577de0(&uStack_68,&UNK_180766998,0x2c);
        puStack_88 = &uStack_68;
        FUN_1806c8710(param_1,uVar3,uVar1,9);
        if (0xf < uStack_50) {
          func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
        }
      }
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 8;
      lVar6 = lVar6 + 0x38;
    } while (iVar4 < *(int *)(param_2 + 0x58));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_a8);
  return;
}

