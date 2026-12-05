
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806389a0(undefined8 param_1,longlong param_2,int param_3,longlong param_4,longlong param_5
                  ,longlong *param_6)

{
  char *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  longlong lVar9;
  longlong lVar10;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  undefined *puStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined1 auStack_88 [8];
  undefined8 auStack_80 [2];
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (((param_2 == 0) || (param_3 < 4)) || (param_4 == 0)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_b0 = &UNK_1807e3248;
      uStack_b8 = 0x1f01;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e37d8);
    }
    goto code_r0x000180638d9a;
  }
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_b8 = 0x1f02;
    puStack_b0 = (undefined *)(param_2 + 5);
    FUN_18057a4b0(uVar6,2,&UNK_1807e37a0,&UNK_1807e37d8);
  }
  puStack_a8 = (undefined8 *)0x0;
  puStack_a0 = (undefined8 *)0x0;
  lVar10 = 0;
  uStack_98 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  lVar9 = -1;
  if (*pcVar1 != '\0') {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (pcVar1[lVar10] != '\0');
  }
  FUN_180577de0(&uStack_60,pcVar1,lVar10);
  FUN_18058cf50(&uStack_60,&UNK_1807cc60c,&puStack_a8);
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  puVar3 = puStack_a0;
  puVar2 = puStack_a8;
  uVar8 = (longlong)puStack_a0 - (longlong)puStack_a8 >> 5;
  if (uVar8 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_b0 = &UNK_1807e3788;
      uStack_b8 = 0x1f08;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e37d8);
    }
    iVar5 = -0x1fffffff;
    puVar7 = puVar2;
    if (puVar2 != (undefined8 *)0x0) {
      for (; puVar7 != puVar3; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
code_r0x000180638c9c:
      __3_YAXPEAX_Z(puVar2);
    }
    _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar5);
  }
  else {
    uStack_68 = 0xf;
    uStack_70 = 0;
    auStack_80[0]._0_1_ = 0;
    auStack_88[0] = 0;
    FUN_180577de0(auStack_80,&UNK_1807c90ad,0);
    puVar7 = puVar2;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar7 = (undefined8 *)*puVar2;
    }
    iVar5 = atoi(puVar7);
    auStack_88[0] = iVar5 != 0;
    if ((1 < uVar8) && (auStack_80 != puVar2 + 4)) {
      FUN_180577f30(auStack_80,puVar2 + 4,0,0xffffffffffffffff);
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar5 = FUN_1805fac90(0x180879580,auStack_88);
    if (iVar5 != 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_b0 = &UNK_1807e3758;
        uStack_b8 = 0x1f11;
        FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e37d8);
      }
      if (0xf < uStack_68) {
        __3_YAXPEAX_Z(CONCAT71(auStack_80[0]._1_7_,(undefined1)auStack_80[0]));
      }
      uStack_68 = 0xf;
      uStack_70 = 0;
      auStack_80[0]._0_1_ = 0;
      for (puVar7 = puVar2; puVar7 != puVar3; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
      goto code_r0x000180638c9c;
    }
    if (0xf < uStack_68) {
      __3_YAXPEAX_Z(CONCAT71(auStack_80[0]._1_7_,(undefined1)auStack_80[0]));
    }
    uStack_68 = 0xf;
    uStack_70 = 0;
    auStack_80[0]._0_1_ = 0;
    for (puVar7 = puVar2; puVar7 != puVar3; puVar7 = puVar7 + 4) {
      if (0xf < (ulonglong)puVar7[3]) {
        __3_YAXPEAX_Z(*puVar7);
      }
      puVar7[3] = 0xf;
      puVar7[2] = 0;
      *(undefined1 *)puVar7 = 0;
    }
    __3_YAXPEAX_Z(puVar2);
    _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
  }
  do {
    lVar9 = lVar9 + 1;
  } while (*(char *)(param_4 + lVar9) != '\0');
  *param_6 = lVar9;
code_r0x000180638d9a:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

