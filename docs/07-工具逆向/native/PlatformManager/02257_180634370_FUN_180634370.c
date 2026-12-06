
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180634370(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined4 *puVar8;
  char *pcVar9;
  longlong *plVar10;
  longlong lVar11;
  longlong lVar12;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_108 [32];
  undefined4 uStack_e8;
  undefined *puStack_e0;
  char *pcStack_d8;
  int iStack_d0;
  longlong *plStack_c8;
  longlong lStack_c0;
  undefined8 *puStack_b8;
  undefined8 *puStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined4 auStack_98 [2];
  char cStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  char cStack_50;
  undefined7 uStack_4f;
  undefined1 uStack_48;
  undefined7 uStack_47;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined1 uStack_38;
  undefined4 uStack_37;
  undefined2 uStack_33;
  undefined1 uStack_31;
  ulonglong uStack_30;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_e8 = 0x1d08;
    puStack_e0 = (undefined *)(param_2 + 5);
    FUN_18057a4b0(uVar6,2,&UNK_1807e3088,&UNK_1807e30b0);
  }
  puStack_b8 = (undefined8 *)0x0;
  puStack_b0 = (undefined8 *)0x0;
  lVar11 = 0;
  uStack_a8 = 0;
  pcVar9 = (char *)(param_2 + 5);
  uStack_58 = 0xf;
  uStack_60 = 0;
  uStack_70 = 0;
  lVar12 = lVar11;
  if (*pcVar9 != '\0') {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (pcVar9[lVar12] != '\0');
  }
  FUN_180577de0(&uStack_70,pcVar9,lVar12);
  FUN_18058cf50(&uStack_70,&UNK_1807cc60c,&puStack_b8);
  if (0xf < uStack_58) {
    __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
  }
  if ((ulonglong)((longlong)puStack_b0 - (longlong)puStack_b8 >> 5) < 2) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_e0 = &UNK_1807e2d10;
      uStack_e8 = 0x1d0f;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e30b0);
    }
    puVar2 = puStack_b0;
    iVar5 = -0x1fffffff;
    puVar7 = puStack_b8;
    if (puStack_b8 != (undefined8 *)0x0) {
      for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
code_r0x000180634854:
      __3_YAXPEAX_Z(puStack_b8);
    }
  }
  else {
    puVar7 = puStack_b8;
    if (0xf < (ulonglong)puStack_b8[3]) {
      puVar7 = (undefined8 *)*puStack_b8;
    }
    uVar4 = atoi(puVar7);
    plStack_c8 = (longlong *)0x0;
    lStack_c0 = 0;
    plStack_c8 = (longlong *)FUN_180596c10(extraout_XMM0_Da,0,0);
    FUN_180636e60(param_1,uVar4,puStack_b8 + 4,&plStack_c8);
    if (lStack_c0 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_e0 = &UNK_1807e3040;
        uStack_e8 = 0x1d16;
        FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e30b0);
      }
      iVar5 = -0x1ffffce5;
      plVar10 = (longlong *)*plStack_c8;
      *plStack_c8 = (longlong)plStack_c8;
      plStack_c8[1] = (longlong)plStack_c8;
      lStack_c0 = 0;
      if (plVar10 != plStack_c8) {
        do {
          plVar1 = (longlong *)*plVar10;
          if (0xf < (ulonglong)plVar10[6]) {
            __3_YAXPEAX_Z(plVar10[3]);
          }
          plVar10[6] = 0xf;
          plVar10[5] = 0;
          *(undefined1 *)(plVar10 + 3) = 0;
          __3_YAXPEAX_Z(plVar10);
          plVar10 = plVar1;
        } while (plVar1 != plStack_c8);
      }
      __3_YAXPEAX_Z();
      puVar2 = puStack_b0;
      puVar7 = puStack_b8;
      if (puStack_b8 != (undefined8 *)0x0) {
        for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
          if (0xf < (ulonglong)puVar7[3]) {
            __3_YAXPEAX_Z(*puVar7);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
        }
        goto code_r0x000180634854;
      }
      goto code_r0x00018063485d;
    }
    uStack_38 = 0xf;
    uStack_37 = 0;
    uStack_33 = 0;
    uStack_31 = 0;
    uStack_40 = 0;
    uStack_3f = 0;
    cStack_50 = '\0';
    puVar8 = (undefined4 *)(*plStack_c8 + 0x10);
    uStack_78 = 0xf;
    uStack_80 = 0;
    cStack_90 = '\0';
    if (puVar8 != auStack_98) {
      auStack_98[0] = *puVar8;
      pcVar9 = (char *)(*plStack_c8 + 0x18);
      if (&cStack_90 != pcVar9) {
        FUN_180577f30(&cStack_90,pcVar9,0,0xffffffffffffffff);
      }
    }
    if ((ulonglong)((longlong)puStack_b0 - (longlong)puStack_b8 >> 5) < 3) {
      pcVar9 = &cStack_90;
code_r0x0001806346bc:
      FUN_180577f30(&cStack_50,pcVar9,0,0xffffffffffffffff);
    }
    else {
      pcVar9 = (char *)(puStack_b8 + 8);
      if (&cStack_50 != pcVar9) goto code_r0x0001806346bc;
    }
    pcVar9 = &cStack_50;
    if (0xf < CONCAT17(uStack_31,CONCAT25(uStack_33,CONCAT41(uStack_37,uStack_38)))) {
      pcVar9 = (char *)CONCAT71(uStack_4f,cStack_50);
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar5 = FUN_1805e16f0(0x180879580,auStack_98[0],pcVar9,param_4);
    if (iVar5 == 0) {
      if (0xf < uStack_78) {
        __3_YAXPEAX_Z(CONCAT71(uStack_8f,cStack_90));
      }
      uStack_78 = 0xf;
      uStack_80 = 0;
      cStack_90 = '\0';
      if (0xf < CONCAT17(uStack_31,CONCAT25(uStack_33,CONCAT41(uStack_37,uStack_38)))) {
        __3_YAXPEAX_Z(CONCAT71(uStack_4f,cStack_50));
      }
      uStack_38 = 0xf;
      uStack_37 = 0;
      uStack_33 = 0;
      uStack_31 = 0;
      uStack_40 = 0;
      uStack_3f = 0;
      cStack_50 = '\0';
      plVar10 = (longlong *)*plStack_c8;
      *plStack_c8 = (longlong)plStack_c8;
      plStack_c8[1] = (longlong)plStack_c8;
      lStack_c0 = 0;
      if (plVar10 != plStack_c8) {
        do {
          plVar1 = (longlong *)*plVar10;
          if (0xf < (ulonglong)plVar10[6]) {
            __3_YAXPEAX_Z(plVar10[3]);
          }
          plVar10[6] = 0xf;
          plVar10[5] = 0;
          *(undefined1 *)(plVar10 + 3) = 0;
          __3_YAXPEAX_Z(plVar10);
          plVar10 = plVar1;
        } while (plVar1 != plStack_c8);
      }
      __3_YAXPEAX_Z();
      if (puStack_b8 != (undefined8 *)0x0) {
        __Orphan_all__Container_base0_std__QEAAXXZ(&puStack_b8);
        puVar2 = puStack_b0;
        for (puVar7 = puStack_b8; puVar7 != puVar2; puVar7 = puVar7 + 4) {
          if (0xf < (ulonglong)puVar7[3]) {
            __3_YAXPEAX_Z(*puVar7);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
        }
        __3_YAXPEAX_Z(puStack_b8);
      }
      goto code_r0x0001806349b5;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      pcVar9 = &cStack_50;
      if (0xf < CONCAT17(uStack_31,CONCAT25(uStack_33,CONCAT41(uStack_37,uStack_38)))) {
        pcVar9 = (char *)CONCAT71(uStack_4f,cStack_50);
      }
      uVar6 = FUN_18057a310();
      puStack_e0 = (undefined *)CONCAT44(puStack_e0._4_4_,auStack_98[0]);
      uStack_e8 = 0x1d25;
      pcStack_d8 = pcVar9;
      iStack_d0 = iVar5;
      FUN_18057a4b0(uVar6,4,&UNK_1807e3160,&UNK_1807e30b0);
    }
    if (0xf < uStack_78) {
      __3_YAXPEAX_Z(CONCAT71(uStack_8f,cStack_90));
    }
    uStack_78 = 0xf;
    uStack_80 = 0;
    cStack_90 = '\0';
    if (0xf < CONCAT17(uStack_31,CONCAT25(uStack_33,CONCAT41(uStack_37,uStack_38)))) {
      __3_YAXPEAX_Z(CONCAT71(uStack_4f,cStack_50));
    }
    uStack_38 = 0xf;
    uStack_37 = 0;
    uStack_33 = 0;
    uStack_31 = 0;
    uStack_40 = 0;
    uStack_3f = 0;
    cStack_50 = '\0';
    plVar10 = (longlong *)*plStack_c8;
    *plStack_c8 = (longlong)plStack_c8;
    plStack_c8[1] = (longlong)plStack_c8;
    lStack_c0 = 0;
    if (plVar10 != plStack_c8) {
      do {
        plVar1 = (longlong *)*plVar10;
        if (0xf < (ulonglong)plVar10[6]) {
          __3_YAXPEAX_Z(plVar10[3]);
        }
        plVar10[6] = 0xf;
        plVar10[5] = 0;
        *(undefined1 *)(plVar10 + 3) = 0;
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar1;
      } while (plVar1 != plStack_c8);
    }
    __3_YAXPEAX_Z();
    puVar2 = puStack_b0;
    puVar7 = puStack_b8;
    if (puStack_b8 != (undefined8 *)0x0) {
      for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
      goto code_r0x000180634854;
    }
  }
code_r0x00018063485d:
  cStack_50 = '\0';
  uStack_4f = 0;
  uStack_48 = 0;
  uStack_47 = 0;
  uStack_40 = 0;
  uStack_3f = 0;
  uStack_38 = 0;
  uStack_37 = 0;
  uStack_33 = 0;
  uStack_31 = 0;
  _snprintf(&cStack_50,0x1f,&UNK_1807d7c04,iVar5);
  if (cStack_50 != '\0') {
    lVar12 = -1;
    do {
      lVar11 = lVar12 + 1;
      pcVar9 = (char *)((longlong)&uStack_4f + lVar12);
      lVar12 = lVar11;
    } while (*pcVar9 != '\0');
  }
  FUN_180577de0(param_4,&cStack_50,lVar11);
code_r0x0001806349b5:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_108);
  return;
}

