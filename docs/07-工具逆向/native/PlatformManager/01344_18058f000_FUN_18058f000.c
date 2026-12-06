
/* WARNING: Removing unreachable block (ram,0x00018058f487) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058f000(undefined8 param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 *******pppppppuVar2;
  ushort *puVar3;
  ushort *puVar4;
  undefined8 *******pppppppuVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  int iVar9;
  ushort *puVar10;
  longlong lVar11;
  ulonglong uVar12;
  ushort *puVar13;
  ulonglong uVar14;
  undefined8 ******ppppppuVar15;
  ulonglong uVar16;
  ushort *puVar17;
  ushort *puVar18;
  longlong lVar19;
  ushort *puVar20;
  uint uVar21;
  int iVar22;
  int iVar23;
  ulonglong uVar24;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  int iStack_130;
  undefined8 *puStack_128;
  undefined8 uStack_120;
  undefined8 ******appppppuStack_118 [2];
  undefined8 *****pppppuStack_108;
  undefined8 *****pppppuStack_100;
  ushort uStack_f8;
  undefined6 uStack_f6;
  ulonglong uStack_e8;
  ulonglong uStack_e0;
  undefined2 uStack_d8;
  undefined6 uStack_d6;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  ushort uStack_b8;
  undefined6 uStack_b6;
  ulonglong uStack_a8;
  ulonglong uStack_a0;
  ushort uStack_98;
  undefined6 uStack_96;
  ulonglong uStack_88;
  ulonglong uStack_80;
  undefined2 uStack_78;
  undefined6 uStack_76;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_80 = 7;
  iVar22 = 0;
  uStack_88 = 0;
  uStack_98 = 0;
  puStack_128 = param_2;
  FUN_180582c10(&uStack_98,&UNK_1807cad48,3);
  pppppuStack_100 = (undefined8 ******)0x7;
  pppppuStack_108 = (undefined8 ******)0x0;
  appppppuStack_118[0] = (undefined8 ******)((ulonglong)appppppuStack_118[0] & 0xffffffffffff0000);
  FUN_180582c10(appppppuStack_118,&UNK_1807c92c0,0);
  pppppppuVar2 = (undefined8 *******)FUN_18058cb30(&uStack_d8);
  if (appppppuStack_118 != pppppppuVar2) {
    if ((undefined8 ******)0x7 < pppppuStack_100) {
      __3_YAXPEAX_Z(appppppuStack_118[0]);
    }
    pppppuStack_100 = (undefined8 *****)0x7;
    pppppuStack_108 = (undefined8 *****)0x0;
    appppppuStack_118[0] = (undefined8 ******)((ulonglong)appppppuStack_118[0] & 0xffffffffffff0000)
    ;
    if (pppppppuVar2[3] < (undefined8 ******)0x8) {
      if ((longlong)pppppppuVar2[2] + 1 != 0) {
        memmove(appppppuStack_118,pppppppuVar2,((longlong)pppppppuVar2[2] + 1) * 2);
      }
    }
    else {
      appppppuStack_118[0] = *pppppppuVar2;
      *pppppppuVar2 = (undefined8 ******)0x0;
    }
    pppppuStack_108 = pppppppuVar2[2];
    pppppuStack_100 = pppppppuVar2[3];
    pppppppuVar2[3] = (undefined8 ******)0x7;
    pppppppuVar2[2] = (undefined8 ******)0x0;
    *(undefined2 *)pppppppuVar2 = 0;
  }
  if (7 < uStack_c0) {
    __3_YAXPEAX_Z(CONCAT62(uStack_d6,uStack_d8));
  }
  uVar21 = 0;
  uStack_138 = 0;
  pppppppuVar2 = appppppuStack_118;
  if ((undefined8 ******)0x7 < pppppuStack_100) {
    pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
  }
  pppppppuVar2 = (undefined8 *******)FUN_18058d1f0(&uStack_d8,pppppppuVar2);
  if (appppppuStack_118 != pppppppuVar2) {
    if ((undefined8 ******)0x7 < pppppuStack_100) {
      __3_YAXPEAX_Z(appppppuStack_118[0]);
    }
    pppppuStack_100 = (undefined8 *****)0x7;
    pppppuStack_108 = (undefined8 *****)0x0;
    appppppuStack_118[0] = (undefined8 ******)((ulonglong)appppppuStack_118[0] & 0xffffffffffff0000)
    ;
    if (pppppppuVar2[3] < (undefined8 ******)0x8) {
      if ((longlong)pppppppuVar2[2] + 1 != 0) {
        memmove(appppppuStack_118,pppppppuVar2,((longlong)pppppppuVar2[2] + 1) * 2);
      }
    }
    else {
      appppppuStack_118[0] = *pppppppuVar2;
      *pppppppuVar2 = (undefined8 ******)0x0;
    }
    pppppuStack_108 = pppppppuVar2[2];
    pppppuStack_100 = pppppppuVar2[3];
    pppppppuVar2[3] = (undefined8 ******)0x7;
    pppppppuVar2[2] = (undefined8 ******)0x0;
    *(undefined2 *)pppppppuVar2 = 0;
  }
  if (7 < uStack_c0) {
    __3_YAXPEAX_Z(CONCAT62(uStack_d6,uStack_d8));
  }
  FUN_18058d1f0(&uStack_f8,param_1);
  uVar24 = uStack_e0;
  uVar14 = 0xffffffffffffffff;
  if (uStack_88 != 0xffffffffffffffff) {
    uVar14 = uStack_88;
  }
  puVar10 = &uStack_98;
  if (7 < uStack_80) {
    puVar10 = (ushort *)CONCAT62(uStack_96,uStack_98);
  }
  uVar12 = 3;
  if (uStack_e8 < 3) {
    uVar12 = uStack_e8;
  }
  puVar4 = (ushort *)CONCAT62(uStack_f6,uStack_f8);
  puVar13 = &uStack_f8;
  if (7 < uStack_e0) {
    puVar13 = puVar4;
  }
  uVar16 = uVar14;
  if (uVar12 < uVar14) {
    uVar16 = uVar12;
  }
  for (; uVar16 != 0; uVar16 = uVar16 - 1) {
    if (*puVar13 != *puVar10) {
      uVar21 = 1;
      if (*puVar13 < *puVar10) {
        uVar21 = 0xffffffff;
      }
      break;
    }
    puVar13 = puVar13 + 1;
    puVar10 = puVar10 + 1;
  }
  if (uVar21 == 0) {
    if (uVar14 <= uVar12) {
      uVar21 = (uint)(uVar12 != uVar14);
      goto code_r0x00018058f290;
    }
code_r0x00018058f76e:
    lVar19 = FUN_180582790(&uStack_f8,&UNK_1807c92e0,2);
    if (lVar19 == -1) {
      uVar6 = FUN_180583420(auStack_58,appppppuStack_118,&UNK_1807c92f0);
      uVar6 = FUN_180583610(&uStack_d8,uVar6,&uStack_f8);
      FUN_180581790(param_2,uVar6);
      if (7 < uStack_c0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_d6,uStack_d8));
      }
      uStack_c0 = 7;
      uStack_c8 = 0;
      uStack_d8 = 0;
      if (7 < uStack_40) {
        __3_YAXPEAX_Z(auStack_58[0]);
      }
      pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
      ppppppuVar15 = (undefined8 ******)pppppuStack_100;
      if (7 < uStack_e0) {
        puVar4 = (ushort *)CONCAT62(uStack_f6,uStack_f8);
        goto code_r0x00018058f79d;
      }
    }
    else {
      pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
      ppppppuVar15 = (undefined8 ******)pppppuStack_100;
      if (7 < uVar24) {
code_r0x00018058f79d:
        __3_YAXPEAX_Z(puVar4);
        pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
        ppppppuVar15 = (undefined8 ******)pppppuStack_100;
      }
    }
  }
  else {
code_r0x00018058f290:
    if (uVar21 != 0) goto code_r0x00018058f76e;
    uStack_a0 = 7;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_180582500(&uStack_b8,&uStack_98,0,0xffffffffffffffff);
code_r0x00018058f2d0:
    uVar14 = uStack_88;
    uVar24 = uStack_e0;
    puVar10 = (ushort *)CONCAT62(uStack_b6,uStack_b8);
    puVar4 = &uStack_b8;
    if (7 < uStack_a0) {
      puVar4 = puVar10;
    }
    if (uStack_a8 == 0) goto code_r0x00018058f3b3;
    puVar13 = (ushort *)CONCAT62(uStack_f6,uStack_f8);
    if ((uStack_e8 != 0) && (uStack_a8 <= uStack_e8)) {
      lVar19 = (uStack_e8 - uStack_a8) + 1;
      puVar20 = &uStack_f8;
      if (7 < uStack_e0) {
        puVar20 = puVar13;
      }
      do {
        if (lVar19 != 0) {
          puVar3 = puVar20;
          lVar11 = lVar19;
          do {
            if (*puVar3 == *puVar4) goto code_r0x00018058f340;
            puVar3 = puVar3 + 1;
            lVar11 = lVar11 + -1;
          } while (lVar11 != 0);
        }
        puVar3 = (ushort *)0x0;
code_r0x00018058f340:
        uVar12 = uStack_a8;
        puVar17 = puVar4;
        puVar18 = puVar3;
        if (puVar3 == (ushort *)0x0) break;
        while( true ) {
          if (uVar12 == 0) goto code_r0x00018058f39a;
          if (*puVar18 != *puVar17) break;
          uVar12 = uVar12 - 1;
          puVar17 = puVar17 + 1;
          puVar18 = puVar18 + 1;
        }
        iVar23 = 1;
        if (*puVar18 < *puVar17) {
          iVar23 = -1;
        }
        if (iVar23 == 0) goto code_r0x00018058f39a;
        lVar19 = lVar19 + (-1 - ((longlong)puVar3 - (longlong)puVar20 >> 1));
        puVar20 = puVar3 + 1;
      } while( true );
    }
code_r0x00018058f3ce:
    iStack_130 = iVar22;
    lVar19 = FUN_180582790(&uStack_f8,&UNK_1807c92e0,(longlong)iVar22 * uStack_88,2);
    if (lVar19 == -1) {
      iVar23 = iStack_130;
      if (0 < iStack_130) {
code_r0x00018058f460:
        ppppppuVar15 = (undefined8 ******)pppppuStack_100;
        pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
        if ((undefined8 ******)pppppuStack_108 != (undefined8 ******)0x0) {
          pppppppuVar5 = appppppuStack_118;
          if ((undefined8 ******)0x7 < pppppuStack_100) {
            pppppppuVar5 = (undefined8 *******)appppppuStack_118[0];
          }
          puVar10 = (ushort *)((longlong)pppppppuVar5 + ((longlong)pppppuStack_108 + -1) * 2);
          do {
            if (*puVar10 == 0x2f) {
              lVar19 = 1;
              puVar13 = (ushort *)&UNK_1807c92f0;
              puVar4 = puVar10;
              while (*puVar4 == *puVar13) {
                puVar4 = puVar4 + 1;
                puVar13 = puVar13 + 1;
                lVar19 = lVar19 + -1;
                if (lVar19 == 0) goto code_r0x00018058f4fb;
              }
              iVar9 = 1;
              if (*puVar4 < *puVar13) {
                iVar9 = -1;
              }
              if (iVar9 == 0) goto code_r0x00018058f4fb;
            }
            puVar4 = (ushort *)func_0x0001805818c0(appppppuStack_118);
            if (puVar10 == puVar4) break;
            puVar10 = puVar10 + -1;
          } while( true );
        }
        goto code_r0x00018058f5d3;
      }
code_r0x00018058f648:
      uVar6 = FUN_1805818d0(&uStack_f8,auStack_58,(longlong)iVar22 * uVar14,0xffffffffffffffff);
      uVar7 = FUN_180583420(&uStack_d8,appppppuStack_118,&UNK_1807c92f0);
      puVar8 = (undefined8 *)FUN_180583580(&uStack_78,uVar7,uVar6);
      puVar1 = puStack_128;
      if (puStack_128 != puVar8) {
        if (7 < (ulonglong)puStack_128[3]) {
          __3_YAXPEAX_Z(*puStack_128);
        }
        puVar1[3] = 7;
        puVar1[2] = 0;
        *(undefined2 *)puVar1 = 0;
        FUN_180582320(puVar1,puVar8);
      }
      if (7 < uStack_60) {
        __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
      }
      uStack_60 = 7;
      uStack_68 = 0;
      uStack_78 = 0;
      if (7 < uStack_c0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_d6,uStack_d8));
      }
      uStack_c0 = 7;
      uStack_c8 = 0;
      uStack_d8 = 0;
      if (7 < uStack_40) {
        __3_YAXPEAX_Z(auStack_58[0]);
      }
      if (7 < uStack_a0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_b6,uStack_b8));
      }
      if (7 < uStack_e0) {
        __3_YAXPEAX_Z(CONCAT62(uStack_f6,uStack_f8));
      }
      uStack_e0 = 7;
      uStack_e8 = 0;
      uStack_f8 = 0;
      if ((undefined8 ******)0x7 < pppppuStack_100) {
        __3_YAXPEAX_Z(appppppuStack_118[0]);
      }
      goto code_r0x00018058f854;
    }
    if (7 < uStack_a0) {
      __3_YAXPEAX_Z(puVar10);
      puVar13 = (ushort *)CONCAT62(uStack_f6,uStack_f8);
      uVar24 = uStack_e0;
    }
    uStack_a0 = 7;
    uStack_a8 = 0;
    uStack_b8 = 0;
    pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
    ppppppuVar15 = (undefined8 ******)pppppuStack_100;
    if (7 < uVar24) {
      __3_YAXPEAX_Z(puVar13);
      pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
      ppppppuVar15 = (undefined8 ******)pppppuStack_100;
    }
  }
joined_r0x00018058f63a:
  uStack_f8 = 0;
  uStack_e8 = 0;
  uStack_e0 = 7;
  if ((undefined8 ******)0x7 < ppppppuVar15) {
    uStack_e0 = 7;
    uStack_e8 = 0;
    uStack_f8 = 0;
    __3_YAXPEAX_Z(pppppppuVar2);
  }
code_r0x00018058f854:
  if (7 < uStack_80) {
    __3_YAXPEAX_Z(CONCAT62(uStack_96,uStack_98));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_158);
  return;
code_r0x00018058f39a:
  puVar4 = &uStack_f8;
  if (7 < uStack_e0) {
    puVar4 = puVar13;
  }
  if ((longlong)puVar3 - (longlong)puVar4 >> 1 != 0) goto code_r0x00018058f3ce;
code_r0x00018058f3b3:
  FUN_180582ad0(&uStack_b8,&uStack_98,0,0xffffffffffffffff);
  iVar22 = iVar22 + 1;
  goto code_r0x00018058f2d0;
code_r0x00018058f4fb:
  pppppppuVar5 = appppppuStack_118;
  if ((undefined8 ******)0x7 < ppppppuVar15) {
    pppppppuVar5 = pppppppuVar2;
  }
  lVar19 = (longlong)puVar10 - (longlong)pppppppuVar5 >> 1;
  if (lVar19 == -1) {
code_r0x00018058f5d3:
    if (7 < uStack_a0) {
      __3_YAXPEAX_Z(CONCAT62(uStack_b6,uStack_b8));
      ppppppuVar15 = (undefined8 ******)pppppuStack_100;
      pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
    }
    uStack_a0 = 7;
    uStack_a8 = 0;
    uStack_b8 = 0;
    if (7 < uStack_e0) {
      __3_YAXPEAX_Z(CONCAT62(uStack_f6,uStack_f8));
      pppppppuVar2 = (undefined8 *******)appppppuStack_118[0];
      ppppppuVar15 = (undefined8 ******)pppppuStack_100;
    }
    goto joined_r0x00018058f63a;
  }
  pppppppuVar2 = (undefined8 *******)FUN_1805818d0(appppppuStack_118,&uStack_d8,0,lVar19);
  if (appppppuStack_118 != pppppppuVar2) {
    if ((undefined8 ******)0x7 < pppppuStack_100) {
      __3_YAXPEAX_Z(appppppuStack_118[0]);
    }
    pppppuStack_100 = (undefined8 *****)0x7;
    pppppuStack_108 = (undefined8 *****)0x0;
    appppppuStack_118[0] = (undefined8 ******)((ulonglong)appppppuStack_118[0] & 0xffffffffffff0000)
    ;
    if (pppppppuVar2[3] < (undefined8 ******)0x8) {
      if ((longlong)pppppppuVar2[2] + 1 != 0) {
        memmove(appppppuStack_118,pppppppuVar2,((longlong)pppppppuVar2[2] + 1) * 2);
      }
    }
    else {
      appppppuStack_118[0] = *pppppppuVar2;
      *pppppppuVar2 = (undefined8 ******)0x0;
    }
    pppppuStack_108 = pppppppuVar2[2];
    pppppuStack_100 = pppppppuVar2[3];
    pppppppuVar2[3] = (undefined8 ******)0x7;
    pppppppuVar2[2] = (undefined8 ******)0x0;
    *(undefined2 *)pppppppuVar2 = 0;
  }
  if (7 < uStack_c0) {
    __3_YAXPEAX_Z(CONCAT62(uStack_d6,uStack_d8));
  }
  iVar23 = iVar23 + -1;
  uVar14 = uStack_88;
  if (iVar23 < 1) goto code_r0x00018058f648;
  goto code_r0x00018058f460;
}

