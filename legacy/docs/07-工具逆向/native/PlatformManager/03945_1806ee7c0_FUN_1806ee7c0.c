
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ee7c0(longlong param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong **pplVar11;
  longlong *plVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  uint uVar15;
  bool bVar16;
  undefined1 auStack_108 [32];
  undefined1 uStack_e8;
  undefined1 auStack_d8 [4];
  uint uStack_d4;
  longlong *plStack_d0;
  undefined8 uStack_c8;
  longlong *plStack_c0;
  longlong *aplStack_b8 [2];
  undefined8 uStack_a8;
  undefined1 auStack_a0 [16];
  undefined1 auStack_90 [56];
  ulonglong uStack_58;
  
  if (param_2 != param_3) {
    uStack_a8 = 0xfffffffffffffffe;
    uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
    uStack_d4 = 0;
    plStack_c0 = param_4;
    lVar4 = (**(code **)(*param_2 + 0xa8))(param_2);
    bVar16 = lVar4 != param_1;
    if (bVar16) {
      auStack_d8[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_90,3,&UNK_1807685a0,0x2c0);
      uStack_d4 = 1;
      uVar8 = *(undefined8 *)(*(longlong *)(param_1 + 8) + 8);
      plVar6 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,aplStack_b8);
      uVar7 = *(undefined8 *)(*plVar6 + 8);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180768778);
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807688e0);
      uVar7 = FUN_1806e5640(uVar5,uVar7);
      uVar7 = FUN_1806e5700(uVar7,&UNK_1807687e0);
      uVar8 = FUN_1806e5640(uVar7,uVar8);
      uVar8 = FUN_1806e5700(uVar8,&UNK_180768830);
      func_0x0001806e5630(auStack_d8,uVar8);
    }
    uVar15 = (uint)bVar16;
    if (bVar16) {
      uVar15 = 0;
      FUN_1806e55d0(auStack_90);
    }
    lVar4 = (**(code **)(*param_3 + 0xa8))(param_3);
    if (lVar4 != param_1) {
      auStack_d8[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_90,3,&UNK_1807685a0,0x2c7);
      uVar15 = uVar15 | 2;
      uVar8 = *(undefined8 *)(*(longlong *)(param_1 + 8) + 8);
      uStack_d4 = uVar15;
      plVar6 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,aplStack_b8);
      uVar7 = *(undefined8 *)(*plVar6 + 8);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180768880);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180768910);
      uVar7 = FUN_1806e5640(uVar5,uVar7);
      uVar7 = FUN_1806e5700(uVar7,&UNK_1807687e0);
      uVar8 = FUN_1806e5640(uVar7,uVar8);
      uVar8 = FUN_1806e5700(uVar8,&UNK_180768830);
      func_0x0001806e5630(auStack_d8,uVar8);
    }
    if ((uVar15 & 2) != 0) {
      FUN_1806e55d0(auStack_90);
    }
    uVar13 = 0;
    plStack_d0 = (longlong *)0x0;
    uStack_c8 = 0;
    plVar6 = (longlong *)FUN_180596d80(&plStack_d0);
    plVar3 = plStack_c0;
    lVar4 = *plStack_c0;
    uVar14 = uVar13;
    plStack_d0 = plVar6;
    if (plStack_c0[1] - lVar4 >> 3 != 0) {
      do {
        lVar4 = *(longlong *)(uVar14 + lVar4);
        if (*(char *)(lVar4 + 0x44) == '\0') {
          lVar2 = *(longlong *)(lVar4 + 0x58);
          if (lVar2 == 0) {
            FUN_1806eddc0(param_1,param_2,param_3,lVar4);
            FUN_1806ee0c0(param_1,param_2,param_3,lVar4);
            plVar6 = plStack_d0;
          }
          else {
            uStack_d4 = (uint)((lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x10) + 0x40)) / 0x30);
            plVar9 = (longlong *)plVar6[1];
            plVar12 = plVar6;
            if (*(char *)(plVar6[1] + 0x19) == '\0') {
              do {
                if (*(int *)((longlong)plVar9 + 0x1c) < (int)uStack_d4) {
                  plVar10 = (longlong *)plVar9[2];
                }
                else {
                  plVar10 = (longlong *)*plVar9;
                  plVar12 = plVar9;
                }
                plVar9 = plVar10;
              } while (*(char *)((longlong)plVar10 + 0x19) == '\0');
              if ((plVar12 == plVar6) || ((int)uStack_d4 < *(int *)((longlong)plVar12 + 0x1c)))
              goto code_r0x0001806eea7b;
              plStack_c0 = plVar12;
              pplVar11 = &plStack_c0;
            }
            else {
code_r0x0001806eea7b:
              aplStack_b8[0] = plVar6;
              pplVar11 = aplStack_b8;
            }
            if (*pplVar11 == plVar6) {
              uStack_e8 = uRam000000018085ce2c;
              FUN_1805b34b0(&plStack_d0,auStack_a0,0,&uStack_d4);
              FUN_1806eeb90(param_1,param_2,param_3,*(undefined8 *)(lVar4 + 0x58));
              plVar6 = plStack_d0;
            }
          }
        }
        else {
          FUN_180735110((longlong)param_2 + (longlong)*(int *)(param_1 + 0x34),
                        (longlong)param_3 + (longlong)*(int *)(param_1 + 0x34),
                        *(undefined4 *)(lVar4 + 0x38));
          plVar6 = plStack_d0;
        }
        uVar15 = (int)uVar13 + 1;
        uVar13 = (ulonglong)uVar15;
        lVar4 = *plVar3;
        uVar14 = uVar14 + 8;
      } while ((ulonglong)(longlong)(int)uVar15 < (ulonglong)(plVar3[1] - lVar4 >> 3));
    }
    cVar1 = *(char *)(plVar6[1] + 0x19);
    plVar3 = (longlong *)plVar6[1];
    while (cVar1 == '\0') {
      FUN_180596c60(&plStack_d0,plVar3[2]);
      plVar6 = (longlong *)*plVar3;
      func_0x000180745cac(plVar3);
      cVar1 = *(char *)((longlong)plVar6 + 0x19);
      plVar3 = plVar6;
      plVar6 = plStack_d0;
    }
    plVar6[1] = (longlong)plVar6;
    *plStack_d0 = (longlong)plStack_d0;
    plStack_d0[2] = (longlong)plStack_d0;
    uStack_c8 = 0;
    func_0x000180745cac(plStack_d0);
    FUN_180745b60(uStack_58 ^ (ulonglong)auStack_108);
  }
  return;
}

