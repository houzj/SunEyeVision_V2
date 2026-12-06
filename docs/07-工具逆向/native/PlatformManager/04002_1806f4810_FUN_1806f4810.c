
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f4810(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  int iVar7;
  longlong lVar8;
  int iVar9;
  undefined1 auStack_b8 [32];
  int iStack_98;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  longlong *plStack_78;
  longlong lStack_70;
  longlong lStack_68;
  undefined8 uStack_60;
  longlong alStack_58 [2];
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  plStack_90 = param_1;
  uStack_88 = param_2;
  uStack_80 = param_3;
  plVar3 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,alStack_58);
  lVar6 = *plVar3;
  plVar3 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  iVar9 = 0;
  plStack_78 = plVar3;
  if (0 < *(int *)(lVar6 + 0x2c)) {
    lVar8 = 0;
    do {
      if ((*(int *)(lVar8 + 0x40 + *(longlong *)(lVar6 + 0x30)) == 2) &&
         (cVar1 = (**(code **)(*plVar3 + 0x20))
                            (plVar3,plStack_90,(longlong)iVar9 * 0x90 + *(longlong *)(lVar6 + 0x30))
         , cVar1 == '\0')) {
        uVar4 = FUN_1805a1f70(auStack_40,uStack_88,
                              *(undefined8 *)(lVar8 + *(longlong *)(lVar6 + 0x30)));
        FUN_180638fa0(uStack_80,uVar4);
        if (0xf < uStack_28) {
          func_0x000180745cac(auStack_40[0]);
        }
      }
      iVar9 = iVar9 + 1;
      lVar8 = lVar8 + 0x90;
      param_1 = plStack_90;
    } while (iVar9 < *(int *)(lVar6 + 0x2c));
  }
  lStack_70 = 0;
  lStack_68 = 0;
  uStack_60 = 0;
  (**(code **)(*plVar3 + 0x78))(plVar3,param_1,&lStack_70);
  iStack_98 = 0;
  lVar6 = lStack_70;
  if (lStack_68 - lStack_70 >> 3 != 0) {
    alStack_58[0] = 0;
    do {
      iVar9 = iStack_98;
      lVar8 = *(longlong *)(alStack_58[0] + lVar6);
      if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar8 + 0x3c) * 4) == 10) {
        if (*(int *)(lVar8 + 0x40) == 3) {
          iVar2 = (**(code **)(*plVar3 + 0x28))();
          iVar7 = 0;
          lVar6 = lStack_70;
          param_1 = plStack_90;
          iVar9 = iStack_98;
          if (0 < iVar2) {
            do {
              uVar4 = (**(code **)(*plVar3 + 0x198))(plVar3,plStack_90,lVar8,iVar7);
              uVar5 = FUN_1806f5400(auStack_40,uStack_88,lVar8);
              FUN_1806f4810(uVar4,uVar5,uStack_80);
              if (0xf < uStack_28) {
                func_0x000180745cac(auStack_40[0]);
              }
              iVar7 = iVar7 + 1;
              lVar6 = lStack_70;
              param_1 = plStack_90;
              plVar3 = plStack_78;
              iVar9 = iStack_98;
            } while (iVar7 < iVar2);
          }
        }
        else {
          uVar4 = (**(code **)(*plVar3 + 0xd0))(plVar3,param_1,lVar8,0);
          uVar5 = FUN_1806f5400(auStack_40,uStack_88,lVar8);
          FUN_1806f4810(uVar4,uVar5,uStack_80);
          lVar6 = lStack_70;
          param_1 = plStack_90;
          if (0xf < uStack_28) {
            func_0x000180745cac(auStack_40[0]);
            lVar6 = lStack_70;
            param_1 = plStack_90;
          }
        }
      }
      iStack_98 = iVar9 + 1;
      alStack_58[0] = alStack_58[0] + 8;
    } while ((ulonglong)(longlong)iStack_98 < (ulonglong)(lStack_68 - lVar6 >> 3));
  }
  if (lVar6 != 0) {
    func_0x000180745cac();
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_b8);
  return;
}

