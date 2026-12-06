
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806383b0(undefined8 param_1,longlong param_2,int param_3,longlong param_4,longlong param_5
                  ,longlong *param_6)

{
  char *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_e8 [32];
  undefined4 *puStack_c8;
  undefined *puStack_c0;
  undefined4 auStack_b8 [2];
  longlong *plStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  plStack_b0 = param_6;
  if (((param_2 == 0) || (param_3 < 4)) || (param_4 == 0)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_c0 = &UNK_1807e3248;
      puStack_c8 = (undefined4 *)CONCAT44(puStack_c8._4_4_,0x1ed9);
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e3728);
    }
    goto code_r0x0001806387de;
  }
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar9 = FUN_18057a310();
    puStack_c8 = (undefined4 *)CONCAT44(puStack_c8._4_4_,0x1eda);
    puStack_c0 = (undefined *)(param_2 + 5);
    FUN_18057a4b0(uVar9,2,&UNK_1807e35e0,&UNK_1807e3728);
  }
  puStack_a8 = (undefined8 *)0x0;
  puStack_a0 = (undefined8 *)0x0;
  lVar11 = 0;
  uStack_98 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  lVar12 = -1;
  if (*pcVar1 != '\0') {
    lVar11 = -1;
    do {
      lVar11 = lVar11 + 1;
    } while (pcVar1[lVar11] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar1,lVar11);
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_a8);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar3 = puStack_a0;
  puVar2 = puStack_a8;
  if ((ulonglong)((longlong)puStack_a0 - (longlong)puStack_a8 >> 5) < 3) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_c0 = &UNK_1807e2d88;
      puStack_c8 = (undefined4 *)CONCAT44(puStack_c8._4_4_,0x1ee0);
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e3728);
    }
    iVar8 = -0x1fffffff;
    puVar10 = puVar2;
    if (puVar2 != (undefined8 *)0x0) {
      for (; puVar10 != puVar3; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
code_r0x0001806386c8:
      __3_YAXPEAX_Z(puVar2);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar8);
  }
  else {
    puVar10 = puStack_a8;
    if (0xf < (ulonglong)puStack_a8[3]) {
      puVar10 = (undefined8 *)*puStack_a8;
    }
    uVar5 = atoi(puVar10);
    puVar10 = puVar2 + 4;
    if (0xf < (ulonglong)puVar2[7]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar6 = atoi(puVar10);
    puVar10 = puVar2 + 8;
    if (0xf < (ulonglong)puVar2[0xb]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar7 = atoi(puVar10);
    auStack_b8[0] = 0xffffffff;
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88._0_1_ = 0;
    FUN_180577de0(&uStack_88,&UNK_1807c90ad,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    puStack_c0 = (undefined *)&uStack_88;
    puStack_c8 = auStack_b8;
    iVar8 = FUN_1805f9100(0x180879580,uVar5,uVar6,uVar7);
    if (iVar8 != 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_c0 = &UNK_1807e3678;
        puStack_c8 = (undefined4 *)CONCAT44(puStack_c8._4_4_,0x1ee8);
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e3728);
      }
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(uStack_88._1_7_,(undefined1)uStack_88));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88._0_1_ = 0;
      for (puVar10 = puVar2; puVar10 != puVar3; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
      goto code_r0x0001806386c8;
    }
    puStack_c8 = (undefined4 *)&uStack_88;
    if (0xf < uStack_70) {
      puStack_c8 = (undefined4 *)CONCAT71(uStack_88._1_7_,(undefined1)uStack_88);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807e3668,auStack_b8[0]);
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(CONCAT71(uStack_88._1_7_,(undefined1)uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88._0_1_ = 0;
    for (puVar10 = puVar2; puVar10 != puVar3; puVar10 = puVar10 + 4) {
      if (0xf < (ulonglong)puVar10[3]) {
        __3_YAXPEAX_Z(*puVar10);
      }
      puVar10[3] = 0xf;
      puVar10[2] = 0;
      *(undefined1 *)puVar10 = 0;
    }
    __3_YAXPEAX_Z(puVar2);
  }
  do {
    lVar12 = lVar12 + 1;
  } while (*(char *)(param_4 + lVar12) != '\0');
  *plStack_b0 = lVar12;
code_r0x0001806387de:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

