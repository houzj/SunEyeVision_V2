
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d0750(undefined8 param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_88 [32];
  undefined8 uStack_68;
  longlong lStack_60;
  undefined4 uStack_58;
  longlong lStack_50;
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_58 = 0;
  uStack_68 = param_1;
  lStack_60 = param_2;
  lStack_50 = param_3;
  if (*(longlong *)(param_2 + 0x90) == 0) {
    uVar1 = FUN_180718a70();
    *(undefined8 *)(param_2 + 0x90) = uVar1;
  }
  iVar2 = 0;
  if (0 < *(int *)(param_2 + 0x48)) {
    lVar8 = 0;
    do {
      FUN_1806d0950(param_1,(longlong)iVar2 * 0xa8 + *(longlong *)(param_2 + 0x50),
                    *(undefined8 *)(lVar8 + 8 + *(longlong *)(param_3 + 0x70)));
      iVar2 = iVar2 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar2 < *(int *)(param_2 + 0x48));
  }
  iVar2 = 0;
  if (0 < *(int *)(param_2 + 0x78)) {
    lVar8 = 0;
    do {
      FUN_1806cfa70(param_1,(longlong)iVar2 * 0x90 + *(longlong *)(param_2 + 0x88),
                    *(undefined8 *)(lVar8 + 8 + *(longlong *)(param_3 + 0xb8)));
      iVar2 = iVar2 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar2 < *(int *)(param_2 + 0x78));
  }
  iVar2 = 0;
  if (0 < *(int *)(param_2 + 0x58)) {
    lVar8 = 0;
    do {
      lVar4 = *(longlong *)(param_2 + 0x60) + lVar8;
      if (*(longlong *)(lVar4 + 0x20) == 0) {
        uVar1 = FUN_1807189e0();
        *(undefined8 *)(lVar4 + 0x20) = uVar1;
      }
      iVar3 = 0;
      if (0 < *(int *)(lVar4 + 0x2c)) {
        lVar6 = 0;
        do {
          lVar7 = *(longlong *)(lVar4 + 0x30);
          if (*(longlong *)(lVar7 + 0x20 + lVar6) == 0) {
            uVar1 = FUN_180718a10();
            *(undefined8 *)(lVar7 + 0x20 + lVar6) = uVar1;
          }
          iVar3 = iVar3 + 1;
          lVar6 = lVar6 + 0x28;
        } while (iVar3 < *(int *)(lVar4 + 0x2c));
      }
      iVar2 = iVar2 + 1;
      lVar8 = lVar8 + 0x38;
    } while (iVar2 < *(int *)(param_2 + 0x58));
  }
  iVar2 = 0;
  if (0 < *(int *)(param_2 + 0x68)) {
    lVar4 = 0;
    lVar8 = 0;
    do {
      lVar6 = *(longlong *)(lVar8 + 8 + *(longlong *)(param_3 + 0xa0));
      lVar7 = *(longlong *)(param_2 + 0x70) + lVar4;
      if (*(longlong *)(lVar7 + 0x18) == 0) {
        uVar1 = FUN_180718b30();
        *(undefined8 *)(lVar7 + 0x18) = uVar1;
      }
      uVar1 = uStack_68;
      iVar3 = 0;
      if (0 < *(int *)(lVar7 + 0x20)) {
        lVar5 = 0;
        do {
          FUN_1806d1020(uVar1,(longlong)iVar3 * 0x38 + *(longlong *)(lVar7 + 0x28),
                        *(undefined8 *)(lVar5 + 8 + *(longlong *)(lVar6 + 0x30)));
          iVar3 = iVar3 + 1;
          lVar5 = lVar5 + 8;
          param_2 = lStack_60;
        } while (iVar3 < *(int *)(lVar7 + 0x20));
      }
      iVar2 = iVar2 + 1;
      lVar8 = lVar8 + 8;
      lVar4 = lVar4 + 0x30;
      param_3 = lStack_50;
    } while (iVar2 < *(int *)(param_2 + 0x68));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_88);
  return;
}

