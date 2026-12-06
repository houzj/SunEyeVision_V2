
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d8d50(longlong param_1,undefined8 param_2)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  undefined8 **ppuVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  longlong *plVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  undefined8 *puVar15;
  longlong *plVar16;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined8 *puStack_130;
  undefined1 auStack_128 [8];
  undefined8 *puStack_120;
  undefined8 uStack_118;
  int iStack_110;
  undefined8 *apuStack_108 [2];
  undefined8 *puStack_f8;
  int iStack_f0;
  longlong *plStack_e8;
  undefined8 uStack_e0;
  longlong lStack_d8;
  undefined8 *puStack_d0;
  undefined8 uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  undefined1 auStack_80 [56];
  ulonglong uStack_48;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_e0 = param_2;
  lStack_d8 = param_1;
  if (*(longlong *)(param_1 + 0x80) != 0) {
    puStack_120 = (undefined8 *)0x0;
    uStack_118 = 0;
    puStack_120 = (undefined8 *)FUN_1806de8e0(&puStack_120);
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_180767898,0x1e);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_1807678b8,0x1b);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_1807678d8,0x1c);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_1807678f8,0x1b);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_180767918,0x20);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_180767940,0x1e);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_180767960,0x1d);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    uStack_a8 = 0xf;
    uStack_b0 = 0;
    uStack_c0 = 0;
    FUN_180577de0(&uStack_c0,&UNK_180767980);
    uStack_138 = CONCAT31(uStack_138._1_3_,uRam000000018085cdcc);
    FUN_1806c6410(&puStack_120,apuStack_108,0,&uStack_c0);
    if (0xf < uStack_a8) {
      func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
    }
    plVar12 = (longlong *)**(longlong **)(param_1 + 0x78);
    puVar10 = puStack_120;
    if (plVar12 != *(longlong **)(param_1 + 0x78)) {
      puStack_f8 = puStack_120;
      do {
        iStack_110 = 0;
        puVar6 = (undefined8 *)plVar12[4];
        iStack_f0 = *(int *)(puVar6 + 0xf);
        if (0 < *(int *)(puVar6 + 0xf)) {
          plStack_e8 = (longlong *)(puVar6[0x11] + 0x50);
          do {
            plVar16 = *(longlong **)(*plStack_e8 + 8);
            if (*(char *)((longlong)puVar10[1] + 0x19) == '\0') {
              uVar14 = plVar16[3];
              uVar2 = plVar16[2];
              puVar6 = (undefined8 *)puVar10[1];
              puVar15 = puVar10;
              do {
                plVar9 = puVar6 + 4;
                plVar11 = plVar16;
                if (0xf < uVar14) {
                  plVar11 = (longlong *)*plVar16;
                }
                uVar3 = puVar6[6];
                if (0xf < (ulonglong)puVar6[7]) {
                  plVar9 = (longlong *)*plVar9;
                }
                uVar13 = uVar2;
                if (uVar3 < uVar2) {
                  uVar13 = uVar3;
                }
                if (uVar13 == 0) {
                  uVar4 = 0;
                }
                else {
                  uVar4 = func_0x00018074660a(plVar9,plVar11);
                }
                if (uVar4 == 0) {
                  if (uVar3 < uVar2) {
                    uVar4 = 0xffffffff;
                  }
                  else {
                    uVar4 = (uint)(uVar3 != uVar2);
                  }
                }
                if ((int)uVar4 < 0) {
                  puVar10 = (undefined8 *)puVar6[2];
                }
                else {
                  puVar10 = (undefined8 *)*puVar6;
                  puVar15 = puVar6;
                }
                puVar6 = puVar10;
              } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
              puVar10 = puStack_f8;
              if (puVar15 == puStack_f8) goto code_r0x0001806d91c3;
              plVar9 = puVar15 + 4;
              uVar3 = puVar15[6];
              if (0xf < (ulonglong)puVar15[7]) {
                plVar9 = (longlong *)*plVar9;
              }
              if (0xf < uVar14) {
                plVar16 = (longlong *)*plVar16;
              }
              uVar14 = uVar3;
              if (uVar2 < uVar3) {
                uVar14 = uVar2;
              }
              if (uVar14 == 0) {
                uVar4 = 0;
              }
              else {
                uVar4 = func_0x00018074660a(plVar16,plVar9);
              }
              if (uVar4 == 0) {
                if (uVar2 < uVar3) {
                  uVar4 = 0xffffffff;
                }
                else {
                  uVar4 = (uint)(uVar2 != uVar3);
                }
              }
              puVar10 = puStack_f8;
              if ((int)uVar4 < 0) goto code_r0x0001806d91c3;
              puStack_d0 = puVar15;
              ppuVar5 = &puStack_d0;
            }
            else {
code_r0x0001806d91c3:
              apuStack_108[0] = puVar10;
              ppuVar5 = apuStack_108;
            }
            if (*ppuVar5 != puVar10) break;
            iStack_110 = iStack_110 + 1;
            plStack_e8 = plStack_e8 + 0x12;
          } while (iStack_110 < *(int *)(plVar12[4] + 0x78));
          puVar6 = (undefined8 *)plVar12[4];
          param_1 = lStack_d8;
          param_2 = uStack_e0;
        }
        if (iStack_110 == iStack_f0) {
          uVar7 = FUN_1805fb7b0(&uStack_c0,&UNK_1807679b0,*puVar6);
          FUN_180583260(auStack_a0,uVar7,&UNK_1807679a0);
          if (0xf < uStack_a8) {
            func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
          }
          uStack_a8 = 0xf;
          uStack_b0 = 0;
          uStack_c0 = 0;
          uVar7 = *(undefined8 *)plVar12[4];
          plVar16 = *(longlong **)(param_1 + 0x10);
          if (plVar16 == (longlong *)0x0) {
            auStack_128[0] = 0;
            uVar8 = func_0x0001806e5510(auStack_80,1,&UNK_1807655f8,0xce6);
            uVar8 = FUN_1806e5640(uVar8,param_1 + 0x38);
            uVar8 = FUN_1806e5700(uVar8,&UNK_1807eca04);
            uVar7 = FUN_1806e5640(uVar8,uVar7);
            uVar7 = FUN_1806e5700(uVar7,&UNK_1807e4830);
            uVar7 = FUN_1806e5640(uVar7,auStack_a0);
            func_0x0001806e5630(auStack_128,uVar7);
            FUN_1806e55d0(auStack_80);
          }
          else {
            puStack_130 = auStack_a0;
            uStack_138 = 9;
            (**(code **)(*plVar16 + 0x10))(plVar16,param_1 + 0x38,uVar7,param_2);
          }
          if (0xf < uStack_88) {
            func_0x000180745cac(auStack_a0[0]);
          }
          puStack_f8 = puStack_120;
          puVar10 = puStack_120;
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar16 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar16 + 0x19);
            plVar12 = plVar16;
            plVar16 = (longlong *)*plVar16;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar16 + 0x19);
              plVar12 = plVar16;
              plVar16 = (longlong *)*plVar16;
            }
          }
          else {
            cVar1 = *(char *)(plVar12[1] + 0x19);
            plVar9 = (longlong *)plVar12[1];
            plVar16 = plVar12;
            while ((plVar12 = plVar9, cVar1 == '\0' && (plVar16 == (longlong *)plVar12[2]))) {
              cVar1 = *(char *)(plVar12[1] + 0x19);
              plVar9 = (longlong *)plVar12[1];
              plVar16 = plVar12;
            }
          }
        }
      } while (plVar12 != *(longlong **)(param_1 + 0x78));
    }
    cVar1 = *(char *)((longlong)puVar10[1] + 0x19);
    plVar12 = (longlong *)puVar10[1];
    while (cVar1 == '\0') {
      FUN_1806df680(&puStack_120,plVar12[2]);
      plVar16 = (longlong *)*plVar12;
      if (0xf < (ulonglong)plVar12[7]) {
        func_0x000180745cac(plVar12[4]);
      }
      plVar12[7] = 0xf;
      plVar12[6] = 0;
      *(undefined1 *)(plVar12 + 4) = 0;
      func_0x000180745cac(plVar12);
      plVar12 = plVar16;
      puVar10 = puStack_120;
      cVar1 = *(char *)((longlong)plVar16 + 0x19);
    }
    puVar10[1] = puVar10;
    *puStack_120 = puStack_120;
    puStack_120[2] = puStack_120;
    uStack_118 = 0;
    func_0x000180745cac(puStack_120);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_158);
  return;
}

