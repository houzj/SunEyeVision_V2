
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180724610(longlong param_1,undefined8 param_2,longlong *param_3,ulonglong param_4,
                  undefined8 *param_5)

{
  longlong *plVar1;
  code *pcVar2;
  char cVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 **ppuVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined8 *puVar14;
  uint uVar15;
  undefined8 *puVar16;
  undefined1 auStack_108 [32];
  undefined8 *puStack_e8;
  undefined8 *puStack_e0;
  uint uStack_d8;
  undefined8 *puStack_d0;
  longlong lStack_c8;
  longlong *plStack_c0;
  undefined8 *puStack_b8;
  undefined8 *puStack_b0;
  undefined8 *puStack_a8;
  undefined8 uStack_a0;
  undefined8 *puStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  longlong alStack_80 [4];
  longlong *plStack_60;
  ulonglong uStack_58;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  puStack_d0 = param_5;
  lStack_c8 = param_1;
  plStack_c0 = param_3;
  uStack_a0 = param_2;
  if ((((*(char *)(param_1 + 6) == '\0') || (*(int *)(param_4 + 0x40) != 3)) ||
      (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4) == 9)) ||
     (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4) == 10)) {
    puVar16 = (undefined8 *)0x0;
    if (*(int *)(param_4 + 0x40) == 3) {
      uStack_d8 = (**(code **)(*param_3 + 0x28))();
    }
    else {
      cVar3 = (**(code **)(*param_3 + 0x20))(param_3,param_2,param_4);
      uStack_d8 = (uint)(cVar3 != '\0');
    }
    puStack_b8 = (undefined8 *)0x0;
    puStack_b0 = (undefined8 *)0x0;
    puStack_a8 = (undefined8 *)0x0;
    cVar3 = func_0x0001806e3890(param_4);
    puVar12 = puStack_b8;
    if (cVar3 != '\0') {
      puStack_e0 = (undefined8 *)0x0;
      puStack_e8 = (undefined8 *)CONCAT44(puStack_e8._4_4_,0xffffffff);
      lVar4 = (**(code **)(*param_3 + 0x288))(param_3,param_2,param_4,10);
      puVar10 = puVar16;
      puVar8 = puVar16;
      puVar12 = puStack_b8;
      if (*(longlong *)(lVar4 + 0x10) != 0) {
        puVar10 = (undefined8 *)(*(longlong *)(lVar4 + 0x10) + 8);
      }
      while( true ) {
        puVar14 = (undefined8 *)(*(longlong *)(lVar4 + 0x10) + 8);
        if (*(longlong *)(lVar4 + 0x10) == 0) {
          puVar14 = puVar16;
        }
        if (puVar10 == puVar14 + *(int *)(lVar4 + 8)) break;
        puVar14 = puVar12;
        if ((puVar10 < puStack_b0) && (puVar12 <= puVar10)) {
          if ((puStack_b0 == puVar8) && ((longlong)puVar8 - (longlong)puStack_b0 >> 3 == 0)) {
            lVar13 = (longlong)puStack_b0 - (longlong)puVar12 >> 3;
            if (lVar13 == 0x1fffffffffffffff) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
              pcVar2 = (code *)swi(3);
              (*pcVar2)();
              return;
            }
            puVar14 = (undefined8 *)(lVar13 + 1);
            uVar11 = (longlong)puVar8 - (longlong)puVar12 >> 3;
            puVar8 = puVar16;
            if (uVar11 <= 0x1fffffffffffffff - (uVar11 >> 1)) {
              puVar8 = (undefined8 *)(uVar11 + (uVar11 >> 1));
            }
            if (puVar8 < puVar14) {
              puVar8 = puVar14;
            }
            FUN_180727820(&puStack_b8,puVar8);
            puVar8 = puStack_a8;
            puVar14 = puStack_b8;
          }
          if (puStack_b0 != (undefined8 *)0x0) {
            uVar7 = puVar14[(longlong)puVar10 - (longlong)puVar12 >> 3];
code_r0x000180724880:
            *puStack_b0 = uVar7;
          }
        }
        else {
          if ((puStack_b0 == puVar8) && ((longlong)puVar8 - (longlong)puStack_b0 >> 3 == 0)) {
            lVar13 = (longlong)puStack_b0 - (longlong)puVar12 >> 3;
            if (lVar13 == 0x1fffffffffffffff) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
              pcVar2 = (code *)swi(3);
              (*pcVar2)();
              return;
            }
            puVar14 = (undefined8 *)(lVar13 + 1);
            uVar11 = (longlong)puVar8 - (longlong)puVar12 >> 3;
            puVar12 = puVar16;
            if (uVar11 <= 0x1fffffffffffffff - (uVar11 >> 1)) {
              puVar12 = (undefined8 *)(uVar11 + (uVar11 >> 1));
            }
            if (puVar12 < puVar14) {
              puVar12 = puVar14;
            }
            FUN_180727820(&puStack_b8,puVar12);
            puVar8 = puStack_a8;
            puVar14 = puStack_b8;
          }
          if (puStack_b0 != (undefined8 *)0x0) {
            uVar7 = *puVar10;
            goto code_r0x000180724880;
          }
        }
        puStack_b0 = puStack_b0 + 1;
        puVar10 = puVar10 + 1;
        puVar12 = puVar14;
      }
      param_3 = plStack_c0;
      param_5 = puStack_d0;
      if (puVar12 != puStack_b0) {
        lVar4 = (longlong)puStack_b0 - (longlong)puVar12 >> 3;
        alStack_80[3] = (lVar4 + 1) / 2;
        alStack_80[0] = 0;
        alStack_80[1] = 0;
        alStack_80[2] = 0;
        plStack_60 = alStack_80;
        puStack_e8 = *(undefined8 **)(*(longlong *)(param_4 + 0x68) + 0x30);
        FUN_18071ed20(puVar12,puStack_b0,lVar4,alStack_80);
        param_3 = plStack_c0;
        param_5 = puStack_d0;
        if (alStack_80[0] != 0) {
          func_0x000180745cac();
          param_3 = plStack_c0;
          param_5 = puStack_d0;
        }
      }
    }
    lVar4 = lStack_c8;
    puVar10 = puVar12;
    if (0 < (int)uStack_d8) {
      do {
        puVar10 = (undefined8 *)0xffffffff;
        if (*(int *)(param_4 + 0x40) == 3) {
          puVar10 = puVar16;
        }
        puStack_e8 = param_5;
        FUN_180724d20(lVar4,uStack_a0,param_3,param_4);
        if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4) == 10) {
          uStack_90 = *(undefined8 *)(lVar4 + 0x18);
          puVar8 = *(undefined8 **)(lVar4 + 0x20);
          cVar3 = *(char *)((longlong)puVar8[1] + 0x19);
          puVar14 = puVar8;
          puVar9 = (undefined8 *)puVar8[1];
          while (cVar3 == '\0') {
            if ((ulonglong)puVar9[4] < param_4) {
              puVar5 = (undefined8 *)puVar9[2];
              puVar9 = puVar14;
            }
            else {
              puVar5 = (undefined8 *)*puVar9;
            }
            puVar14 = puVar9;
            puVar9 = puVar5;
            cVar3 = *(char *)((longlong)puVar5 + 0x19);
          }
          if ((puVar14 == puVar8) || (param_4 < (ulonglong)puVar14[4])) {
            puStack_98 = puVar8;
            ppuVar6 = &puStack_98;
          }
          else {
            puStack_d0 = puVar14;
            ppuVar6 = &puStack_d0;
          }
          if (*ppuVar6 == puVar8) {
            puVar8 = &uStack_90;
          }
          else {
            puVar8 = *ppuVar6 + 5;
          }
          plVar1 = (longlong *)*puVar8;
          if (*(int *)(param_4 + 0x40) == 3) {
            cVar3 = func_0x0001806e3890(param_4);
            if (cVar3 == '\0') {
              uVar7 = (**(code **)(*param_3 + 0x198))(param_3,uStack_a0,param_4,puVar16);
            }
            else {
              uVar7 = *puVar12;
            }
          }
          else {
            uVar7 = (**(code **)(*param_3 + 0xd0))(param_3,uStack_a0,param_4,0);
          }
          puStack_e0 = (undefined8 *)CONCAT71(puStack_e0._1_7_,*(undefined1 *)(lStack_c8 + 4));
          puStack_e8 = (undefined8 *)CONCAT44(puStack_e8._4_4_,uStack_d8);
          puVar14 = (undefined8 *)(**(code **)(*plVar1 + 0x60))(plVar1,alStack_80,uVar7,puVar10);
          puVar8 = puVar14 + 2;
          if (0xf < (ulonglong)puVar14[3]) {
            puVar14 = (undefined8 *)*puVar14;
          }
          FUN_180723fb0(param_5,puVar14,*puVar8);
          if (0xf < (ulonglong)alStack_80[3]) {
            func_0x000180745cac(alStack_80[0]);
          }
          FUN_180581e20(param_5 + 3,&UNK_1807659a0,2);
          FUN_180723de0(lStack_c8,uVar7,param_5);
          FUN_180723b80(param_5);
          puStack_e0 = (undefined8 *)CONCAT71(puStack_e0._1_7_,*(undefined1 *)(lStack_c8 + 4));
          puStack_e8 = (undefined8 *)CONCAT44(puStack_e8._4_4_,uStack_d8);
          puVar8 = (undefined8 *)(**(code **)(*plVar1 + 0x68))(plVar1,alStack_80,uVar7,puVar10);
          puVar10 = puVar8 + 2;
          if (0xf < (ulonglong)puVar8[3]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          FUN_180723fb0(param_5,puVar8,*puVar10);
          param_3 = plStack_c0;
          lVar4 = lStack_c8;
          if (0xf < (ulonglong)alStack_80[3]) {
            func_0x000180745cac(alStack_80[0]);
            param_3 = plStack_c0;
            lVar4 = lStack_c8;
          }
        }
        else {
          FUN_180723fb0(param_5,&UNK_1807e4830,2);
          puStack_e8 = (undefined8 *)CONCAT44(puStack_e8._4_4_,(int)puVar10);
          puStack_e0 = param_5;
          FUN_180724e40(lVar4,uStack_a0,param_3,param_4);
          if (*(char *)(lVar4 + 4) == '\0') {
            FUN_180723fb0(param_5,&UNK_1807d1954,1);
          }
          else {
            FUN_180723fb0(param_5,&UNK_1807eca04,1);
          }
        }
        uVar15 = (int)puVar16 + 1;
        puVar16 = (undefined8 *)(ulonglong)uVar15;
        puVar12 = puVar12 + 1;
        puVar10 = puStack_b8;
      } while ((int)uVar15 < (int)uStack_d8);
    }
    if (puVar10 != (undefined8 *)0x0) {
      func_0x000180745cac(puVar10);
    }
  }
  else {
    puStack_e8 = param_5;
    FUN_180725930(param_1,param_2,param_3,param_4);
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_108);
  return;
}

