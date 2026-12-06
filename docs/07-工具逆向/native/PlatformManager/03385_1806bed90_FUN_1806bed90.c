
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bed90(longlong *param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  int *piVar4;
  int iVar5;
  undefined8 uVar6;
  uint uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 auStack_b8 [32];
  longlong lStack_98;
  undefined8 uStack_90;
  int *piStack_88;
  undefined4 uStack_80;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uVar9 = 0;
  uStack_80 = 0;
  if (param_1 == param_3) {
    if (param_2 != param_4) {
      if (*param_4 == *param_2) {
        lVar2 = param_2[2];
        param_2[2] = param_4[2];
        param_4[2] = lVar2;
        lVar2 = param_2[1];
        *(int *)(param_2 + 1) = (int)param_4[1];
        *(int *)(param_4 + 1) = (int)lVar2;
        uVar1 = *(undefined4 *)((longlong)param_2 + 0xc);
        *(undefined4 *)((longlong)param_2 + 0xc) = *(undefined4 *)((longlong)param_4 + 0xc);
        *(undefined4 *)((longlong)param_4 + 0xc) = uVar1;
      }
      else {
        FUN_1806b9d80(param_2,param_4);
      }
    }
  }
  else {
    lStack_98 = 0;
    uStack_90 = 0;
    piStack_88 = (int *)0x0;
    if (&lStack_98 != param_2) {
      if (*param_2 == 0) {
        piStack_88 = (int *)param_2[2];
        param_2[2] = 0;
        lVar2 = param_2[1];
        *(undefined4 *)(param_2 + 1) = 0;
        uStack_90 = CONCAT44(*(undefined4 *)((longlong)param_2 + 0xc),(int)lVar2);
        *(undefined4 *)((longlong)param_2 + 0xc) = 0;
      }
      else {
        FUN_1806b9d80(&lStack_98);
      }
    }
    iVar5 = (**(code **)(*param_3 + 0x10))(param_3,param_4);
    uVar8 = uVar9;
    if (0 < iVar5) {
      do {
        uVar6 = FUN_1806b9b80(param_3,&uStack_70,param_4,uVar8);
        FUN_1806b99c0(param_1,param_2,uVar6);
        if (0xf < uStack_58) {
          func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
        }
        uVar7 = (int)uVar8 + 1;
        uVar8 = (ulonglong)uVar7;
      } while ((int)uVar7 < iVar5);
    }
    iVar5 = (**(code **)(*param_1 + 0x10))(param_1,param_2);
    (**(code **)(*param_3 + 0x20))(param_3,param_4);
    uVar8 = uVar9;
    if (0 < (longlong)iVar5) {
      do {
        uStack_58 = 0xf;
        uStack_60 = 0;
        uStack_70 = 0;
        FUN_180577f30(&uStack_70,*(undefined8 *)(piStack_88 + uVar8 * 2 + 2),0,0xffffffffffffffff);
        (**(code **)(*param_3 + 0x30))(param_3,param_4);
        if (0xf < uStack_58) {
          func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
        }
        uVar8 = uVar8 + 1;
      } while ((longlong)uVar8 < (longlong)iVar5);
    }
    piVar4 = piStack_88;
    if ((piStack_88 != (int *)0x0) && (lStack_98 == 0)) {
      iVar5 = *piStack_88;
      if (0 < (longlong)iVar5) {
        do {
          puVar3 = *(undefined8 **)(piVar4 + uVar9 * 2 + 2);
          if (puVar3 != (undefined8 *)0x0) {
            if (0xf < (ulonglong)puVar3[3]) {
              func_0x000180745cac(*puVar3);
            }
            puVar3[3] = 0xf;
            puVar3[2] = 0;
            *(undefined1 *)puVar3 = 0;
            func_0x000180745cac(puVar3);
          }
          uVar9 = uVar9 + 1;
        } while ((longlong)uVar9 < (longlong)iVar5);
      }
      func_0x000180745ca0(piStack_88);
    }
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_b8);
  return;
}

