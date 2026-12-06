
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806dce70(undefined8 param_1,undefined8 *param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  bool bVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 uVar6;
  int iVar7;
  longlong lVar8;
  longlong lVar9;
  undefined1 auStack_d8 [32];
  undefined1 *puStack_b8;
  undefined8 uStack_a8;
  longlong lStack_a0;
  ulonglong uStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_98 = uStack_98 & 0xffffffff00000000;
  iVar7 = 0;
  uStack_a8 = param_1;
  lStack_a0 = param_3;
  if (0 < *(int *)(param_2 + 9)) {
    lVar8 = 0;
    do {
      FUN_1806dd440(param_1,(longlong)iVar7 * 0xa8 + param_2[10],
                    *(undefined8 *)(*(longlong *)(param_3 + 0x70) + 8 + lVar8));
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 9));
  }
  iVar7 = 0;
  if (0 < *(int *)(param_2 + 0xb)) {
    lVar8 = 0;
    do {
      FUN_1806dc890(param_1,(longlong)iVar7 * 0x38 + param_2[0xc],
                    *(undefined8 *)(lVar8 + 8 + *(longlong *)(param_3 + 0x88)));
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 0xb));
  }
  iVar7 = 0;
  if (0 < *(int *)(param_2 + 0xd)) {
    lVar9 = 0;
    lVar8 = 0;
    do {
      uStack_98 = *(ulonglong *)(*(longlong *)(param_3 + 0xa0) + 8 + lVar8);
      lVar1 = param_2[0xe];
      lVar5 = *(longlong *)(lVar1 + 0x10 + lVar9);
      if ((((lVar5 != 0) &&
           (lVar2 = *(longlong *)(lVar5 + 0x90), lVar4 = FUN_180718a70(), lVar2 != lVar4)) &&
          (*(int *)(*(longlong *)(lVar5 + 0x90) + 0x44) == 3)) &&
         ((lVar5 = *(longlong *)(*(longlong *)(lVar1 + 0x10 + lVar9) + 0x90),
          *(char *)(lVar5 + 0x43) != '\0' || (*(char *)(lVar5 + 0x78) != '\0')))) {
        uVar6 = *(undefined8 *)(lVar1 + 8 + lVar9);
        uStack_70 = 0xf;
        uStack_78 = 0;
        uStack_88 = 0;
        FUN_180577de0(&uStack_88,&UNK_180766c80,0x90);
        puStack_b8 = &uStack_88;
        FUN_1806c8710(uStack_a8,uVar6,uStack_98,0);
        if (0xf < uStack_70) {
          func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
        }
      }
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
      lVar9 = lVar9 + 0x30;
      param_1 = uStack_a8;
      param_3 = lStack_a0;
    } while (iVar7 < *(int *)(param_2 + 0xd));
  }
  iVar7 = 0;
  if (0 < *(int *)(param_2 + 0xf)) {
    lVar8 = 0;
    do {
      FUN_1806dcca0(param_1,(longlong)iVar7 * 0x90 + param_2[0x11],
                    *(undefined8 *)(lVar8 + 8 + *(longlong *)(param_3 + 0xb8)));
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 0xf));
  }
  lVar8 = param_2[0x12];
  lVar9 = FUN_180718a70();
  if (((lVar8 == lVar9) || (*(int *)(param_2[0x12] + 0x44) != 3)) &&
     (iVar7 = 0, 0 < *(int *)(param_2 + 3))) {
    lVar8 = 0;
    do {
      lVar9 = *(longlong *)(lVar8 + param_2[4]);
      if (((lVar9 == 0) ||
          (lVar1 = *(longlong *)(lVar9 + 0x90), lVar5 = FUN_180718a70(), lVar1 == lVar5)) ||
         (*(int *)(*(longlong *)(lVar9 + 0x90) + 0x44) != 3)) {
        bVar3 = false;
      }
      else {
        bVar3 = true;
      }
      if (bVar3) {
        uVar6 = FUN_1805fb7b0(auStack_68,&UNK_180766710,
                              **(undefined8 **)(param_2[4] + (longlong)iVar7 * 8));
        puStack_b8 = (undefined1 *)FUN_180583260(&uStack_88,uVar6,&UNK_1807666f8);
        FUN_1806c8710(param_1,*param_2,param_3,9);
        if (0xf < uStack_70) {
          func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
        }
        uStack_70 = 0xf;
        uStack_78 = 0;
        uStack_88 = 0;
        if (0xf < uStack_50) {
          func_0x000180745cac(auStack_68[0]);
        }
        break;
      }
      iVar7 = iVar7 + 1;
      lVar8 = lVar8 + 8;
    } while (iVar7 < *(int *)(param_2 + 3));
  }
  if (*(int *)((longlong)param_2 + 0x7c) == 3) {
    FUN_1806dd7c0(param_1,param_2,param_3);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

