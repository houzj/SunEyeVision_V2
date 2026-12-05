
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062c710(undefined8 param_1,longlong param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  char *pcVar8;
  longlong lVar9;
  longlong lVar10;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar11;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined *puStack_90;
  undefined8 *puStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  puStack_88 = (undefined8 *)0x0;
  puStack_80 = (undefined8 *)0x0;
  lVar10 = 0;
  uStack_78 = 0;
  pcVar8 = (char *)(param_2 + 5);
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  lVar9 = -1;
  if (*pcVar8 != '\0') {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (pcVar8[lVar10] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar8,lVar10);
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_88);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar2 = puStack_80;
  puVar1 = puStack_88;
  if ((ulonglong)((longlong)puStack_80 - (longlong)puStack_88 >> 5) < 3) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_90 = &UNK_1807e2450;
      uStack_98 = 0x18c4;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e2428);
    }
    iVar5 = -0x1fffffe9;
    puVar7 = puVar1;
    if (puVar1 != (undefined8 *)0x0) {
      for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
      goto code_r0x00018062c968;
    }
  }
  else {
    puVar7 = puStack_88;
    if (0xf < (ulonglong)puStack_88[3]) {
      puVar7 = (undefined8 *)*puStack_88;
    }
    uVar4 = atoi(puVar7);
    puVar7 = puVar1 + 8;
    if (0xf < (ulonglong)puVar1[0xb]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    iVar5 = atoi(puVar7);
    uVar11 = extraout_XMM0_Da;
    if ((uRam0000000180976944 & 1) == 0) {
      uRam0000000180976944 = uRam0000000180976944 | 1;
      puRam0000000180976948 = &UNK_1807ecd40;
      uRam0000000180976950 = 0;
      uRam0000000180976958 = 0;
      uVar11 = FUN_180745c88(FUN_18075fac0);
    }
    iVar5 = FUN_1806b1b80(uVar11,uVar4,puVar1 + 4,iVar5 != 0);
    puVar7 = puVar1;
    if (iVar5 == 0) {
      for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
      __3_YAXPEAX_Z(puVar1);
      _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
      goto code_r0x00018062c9f0;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_90 = &UNK_1807e2408;
      uStack_98 = 0x18ca;
      FUN_18057a4b0(uVar6,4,&UNK_1807cc748,&UNK_1807e2428);
    }
    for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
      if (0xf < (ulonglong)puVar7[3]) {
        __3_YAXPEAX_Z(*puVar7);
      }
      puVar7[3] = 0xf;
      puVar7[2] = 0;
      *(undefined1 *)puVar7 = 0;
    }
code_r0x00018062c968:
    __3_YAXPEAX_Z(puVar1);
  }
  _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar5);
code_r0x00018062c9f0:
  do {
    lVar9 = lVar9 + 1;
  } while (*(char *)(param_4 + lVar9) != '\0');
  *param_6 = lVar9;
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_b8);
  return;
}

