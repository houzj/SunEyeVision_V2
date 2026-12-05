
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180637f50(undefined8 param_1,longlong param_2,int param_3,longlong param_4,longlong param_5
                  ,longlong *param_6)

{
  char *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong lVar11;
  undefined1 auStack_f8 [32];
  undefined8 *puStack_d8;
  undefined4 *puStack_d0;
  undefined1 *puStack_c8;
  undefined4 uStack_b8;
  undefined4 uStack_b4;
  longlong *plStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 auStack_88 [2];
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  plStack_b0 = param_6;
  if (((param_2 == 0) || (param_3 < 4)) || (param_4 == 0)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_d0 = (undefined4 *)&UNK_1807e3248;
      puStack_d8 = (undefined8 *)CONCAT44(puStack_d8._4_4_,0x1ebc);
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e36b0);
    }
    goto code_r0x00018063837e;
  }
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar8 = FUN_18057a310();
    puStack_d8 = (undefined8 *)CONCAT44(puStack_d8._4_4_,0x1ebd);
    puStack_d0 = (undefined4 *)(param_2 + 5);
    FUN_18057a4b0(uVar8,2,&UNK_1807e3690,&UNK_1807e36b0);
  }
  puStack_a8 = (undefined8 *)0x0;
  puStack_a0 = (undefined8 *)0x0;
  lVar10 = 0;
  uStack_98 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  lVar11 = -1;
  if (*pcVar1 != '\0') {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (pcVar1[lVar10] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar1,lVar10);
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_a8);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar3 = puStack_a0;
  puVar2 = puStack_a8;
  if ((ulonglong)((longlong)puStack_a0 - (longlong)puStack_a8 >> 5) < 4) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_d0 = (undefined4 *)&UNK_1807e2f58;
      puStack_d8 = (undefined8 *)CONCAT44(puStack_d8._4_4_,0x1ec3);
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e36b0);
    }
    iVar7 = -0x1fffffff;
    puVar9 = puVar2;
    if (puVar2 != (undefined8 *)0x0) {
      for (; puVar9 != puVar3; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
code_r0x000180638268:
      __3_YAXPEAX_Z(puVar2);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar7);
  }
  else {
    puVar9 = puStack_a8;
    if (0xf < (ulonglong)puStack_a8[3]) {
      puVar9 = (undefined8 *)*puStack_a8;
    }
    uStack_b4 = atoi(puVar9);
    puVar9 = puVar2 + 4;
    if (0xf < (ulonglong)puVar2[7]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar5 = atoi(puVar9);
    puVar9 = puVar2 + 8;
    if (0xf < (ulonglong)puVar2[0xb]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar6 = atoi(puVar9);
    uStack_b8 = 0xffffffff;
    uStack_70 = 0xf;
    uStack_78 = 0;
    auStack_88[0]._0_1_ = 0;
    FUN_180577de0(auStack_88,&UNK_1807c90ad,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    puStack_c8 = (undefined1 *)auStack_88;
    puStack_d0 = &uStack_b8;
    puStack_d8 = puVar2 + 0xc;
    iVar7 = FUN_1805f8a10(0x180879580,uStack_b4,uVar5,uVar6);
    if (iVar7 != 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_d0 = (undefined4 *)&UNK_1807e3678;
        puStack_d8 = (undefined8 *)CONCAT44(puStack_d8._4_4_,0x1ecb);
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e36b0);
      }
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(auStack_88[0]._1_7_,(undefined1)auStack_88[0]));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      auStack_88[0]._0_1_ = 0;
      for (puVar9 = puVar2; puVar9 != puVar3; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      goto code_r0x000180638268;
    }
    puStack_d8 = auStack_88;
    if (0xf < uStack_70) {
      puStack_d8 = (undefined8 *)CONCAT71(auStack_88[0]._1_7_,(undefined1)auStack_88[0]);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807e3668,uStack_b8);
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(CONCAT71(auStack_88[0]._1_7_,(undefined1)auStack_88[0]));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    auStack_88[0]._0_1_ = 0;
    for (puVar9 = puVar2; puVar9 != puVar3; puVar9 = puVar9 + 4) {
      if (0xf < (ulonglong)puVar9[3]) {
        __3_YAXPEAX_Z(*puVar9);
      }
      puVar9[3] = 0xf;
      puVar9[2] = 0;
      *(undefined1 *)puVar9 = 0;
    }
    __3_YAXPEAX_Z(puVar2);
  }
  do {
    lVar11 = lVar11 + 1;
  } while (*(char *)(param_4 + lVar11) != '\0');
  *plStack_b0 = lVar11;
code_r0x00018063837e:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_f8);
  return;
}

