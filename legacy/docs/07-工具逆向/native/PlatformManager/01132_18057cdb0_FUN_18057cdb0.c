
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057cdb0(undefined8 param_1,undefined8 param_2)

{
  code *pcVar1;
  char cVar2;
  int iVar3;
  undefined2 *puVar4;
  undefined8 *puVar5;
  undefined4 *puVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  ulonglong uVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined1 auStack_d8 [32];
  undefined4 auStack_b8 [2];
  undefined8 *puStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  undefined2 uStack_80;
  undefined6 uStack_7e;
  undefined8 *puStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [2];
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_68 = 7;
  puVar5 = (undefined8 *)0x0;
  puStack_70 = (undefined8 *)0x0;
  uStack_80 = 0;
  FUN_180582500(&uStack_80,param_2,0,0xffffffffffffffff);
  uStack_48 = 7;
  uStack_50 = 0;
  auStack_60[0]._0_2_ = 0;
  puStack_b0 = (undefined8 *)0x0;
  puStack_a8 = (undefined8 *)0x0;
  puStack_a0 = (undefined8 *)0x0;
  if (puStack_70 != (undefined8 *)0x0) {
    if (puStack_70 <= (undefined8 *)((longlong)puStack_70 + -1)) {
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      pcVar1 = (code *)swi(3);
      (*pcVar1)();
      return;
    }
    puVar4 = &uStack_80;
    if (7 < uStack_68) {
      puVar4 = (undefined2 *)CONCAT62(uStack_7e,uStack_80);
    }
    if (puVar4[(longlong)puStack_70 + -1] != 0x5c) {
      FUN_180582390(&uStack_80,&UNK_1807c92bc,1);
    }
  }
  puVar9 = puVar5;
  puVar12 = puStack_a8;
  puVar8 = puStack_b0;
  puVar14 = puVar5;
  puVar13 = puStack_b0;
  if (puStack_70 != (undefined8 *)0x0) {
    do {
      if (puStack_70 <= puVar14) {
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      puVar4 = &uStack_80;
      if (7 < uStack_68) {
        puVar4 = (undefined2 *)CONCAT62(uStack_7e,uStack_80);
      }
      if (puVar4[(longlong)puVar14] == 0x5c) {
        if ((auStack_60 < puVar12) && (puVar8 <= auStack_60)) {
          uVar10 = (longlong)auStack_60 - (longlong)puVar8;
          if ((puVar12 == puVar9) && ((longlong)puVar9 - (longlong)puVar12 >> 5 == 0)) {
            lVar11 = (longlong)puVar12 - (longlong)puVar8 >> 5;
            if (lVar11 == 0x7ffffffffffffff) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
              pcVar1 = (code *)swi(3);
              (*pcVar1)();
              return;
            }
            puVar12 = (undefined8 *)(lVar11 + 1);
            uVar7 = (longlong)puVar9 - (longlong)puVar8 >> 5;
            puVar8 = puVar5;
            if (uVar7 <= 0x7ffffffffffffff - (uVar7 >> 1)) {
              puVar8 = (undefined8 *)(uVar7 + (uVar7 >> 1));
            }
            if (puVar8 < puVar12) {
              puVar8 = puVar12;
            }
            FUN_180582fb0(&puStack_b0,puVar8);
            puVar9 = puStack_a0;
            puVar12 = puStack_a8;
            puVar8 = puStack_b0;
          }
          puStack_98 = puVar12;
          puStack_90 = puVar12;
          if (puVar12 != (undefined8 *)0x0) {
            puVar12[3] = 7;
            puVar12[2] = 0;
            *(undefined2 *)puVar12 = 0;
            FUN_180582500(puVar12,(uVar10 & 0xffffffffffffffe0) + (longlong)puVar8,0,
                          0xffffffffffffffff);
          }
        }
        else {
          if ((puVar12 == puVar9) && ((longlong)puVar9 - (longlong)puVar12 >> 5 == 0)) {
            lVar11 = (longlong)puVar12 - (longlong)puVar8 >> 5;
            if (lVar11 == 0x7ffffffffffffff) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
              pcVar1 = (code *)swi(3);
              (*pcVar1)();
              return;
            }
            puVar12 = (undefined8 *)(lVar11 + 1);
            uVar10 = (longlong)puVar9 - (longlong)puVar8 >> 5;
            puVar8 = puVar5;
            if (uVar10 <= 0x7ffffffffffffff - (uVar10 >> 1)) {
              puVar8 = (undefined8 *)(uVar10 + (uVar10 >> 1));
            }
            if (puVar8 < puVar12) {
              puVar8 = puVar12;
            }
            FUN_180582fb0(&puStack_b0,puVar8);
            puVar9 = puStack_a0;
            puVar12 = puStack_a8;
            puVar8 = puStack_b0;
          }
          puStack_98 = puVar12;
          puStack_90 = puVar12;
          if (puVar12 != (undefined8 *)0x0) {
            puVar12[3] = 7;
            puVar12[2] = 0;
            *(undefined2 *)puVar12 = 0;
            FUN_180582500(puVar12,auStack_60,0,0xffffffffffffffff);
          }
        }
        puVar12 = puVar12 + 4;
        puVar13 = (undefined8 *)0x1;
        puVar6 = (undefined4 *)&UNK_1807c92bc;
        puStack_a8 = puVar12;
      }
      else {
        auStack_b8[0] = 0;
        swprintf_s(auStack_b8,2);
        puVar13 = puVar5;
        if ((short)auStack_b8[0] != 0) {
          puVar13 = (undefined8 *)0xffffffffffffffff;
          do {
            puVar13 = (undefined8 *)((longlong)puVar13 + 1);
          } while (*(short *)((longlong)auStack_b8 + (longlong)puVar13 * 2) != 0);
        }
        puVar6 = auStack_b8;
      }
      FUN_180582390(auStack_60,puVar6,puVar13);
      puVar14 = (undefined8 *)((longlong)puVar14 + 1);
      puVar13 = puVar8;
    } while (puVar14 < puStack_70);
  }
  for (; puVar8 != puVar12; puVar8 = puVar8 + 4) {
    puVar5 = puVar8;
    if (7 < (ulonglong)puVar8[3]) {
      puVar5 = (undefined8 *)*puVar8;
    }
    iVar3 = _waccess(puVar5,0);
    if ((iVar3 == -1) && (cVar2 = FUN_18057af70(param_1), cVar2 == '\0')) break;
  }
  puVar5 = puVar13;
  if (puVar13 != (undefined8 *)0x0) {
    for (; puVar5 != puVar12; puVar5 = puVar5 + 4) {
      if (7 < (ulonglong)puVar5[3]) {
        __3_YAXPEAX_Z(*puVar5);
      }
      puVar5[3] = 7;
      puVar5[2] = 0;
      *(undefined2 *)puVar5 = 0;
    }
    __3_YAXPEAX_Z(puVar13);
  }
  if (7 < uStack_48) {
    __3_YAXPEAX_Z(CONCAT62(auStack_60[0]._2_6_,(undefined2)auStack_60[0]));
  }
  uStack_48 = 7;
  uStack_50 = 0;
  auStack_60[0]._0_2_ = 0;
  if (7 < uStack_68) {
    __3_YAXPEAX_Z(CONCAT62(uStack_7e,uStack_80));
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

