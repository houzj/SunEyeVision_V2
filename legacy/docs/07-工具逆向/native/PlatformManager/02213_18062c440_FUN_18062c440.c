
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062c440(undefined8 param_1,longlong param_2,undefined8 param_3,longlong *param_4,
                  longlong param_5,longlong param_6,longlong *param_7)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  char *pcVar7;
  longlong lVar8;
  longlong lVar9;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined4 auStack_98 [2];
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
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  puStack_88 = (undefined8 *)0x0;
  puStack_80 = (undefined8 *)0x0;
  lVar9 = 0;
  uStack_78 = 0;
  pcVar7 = (char *)(param_2 + 1 + *(longlong *)(*param_4 + 0x10));
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  lVar8 = -1;
  if (*pcVar7 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar7[lVar9] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar7,lVar9);
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_88);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar2 = puStack_80;
  puVar1 = puStack_88;
  if ((ulonglong)((longlong)puStack_80 - (longlong)puStack_88 >> 5) < 2) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_a8 = 0x1871;
      FUN_18057a4b0(uVar5,4,&UNK_1807e2468,&UNK_1807e2328);
    }
    iVar4 = -0x1fffffff;
    puVar6 = puVar1;
    if (puVar1 != (undefined8 *)0x0) {
      for (; puVar6 != puVar2; puVar6 = puVar6 + 4) {
        if (0xf < (ulonglong)puVar6[3]) {
          __3_YAXPEAX_Z(*puVar6);
        }
        puVar6[3] = 0xf;
        puVar6[2] = 0;
        *(undefined1 *)puVar6 = 0;
      }
      goto code_r0x00018062c649;
    }
  }
  else {
    auStack_98[0] = 0xffffffff;
    puVar6 = puStack_88;
    if (0xf < (ulonglong)puStack_88[3]) {
      puVar6 = (undefined8 *)*puStack_88;
    }
    iVar4 = atoi(puVar6);
    if (iVar4 == 0) {
      puStack_90 = &UNK_1807ea4f0;
      puVar6 = puVar1 + 4;
      if (0xf < (ulonglong)puVar1[7]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      iVar4 = FUN_18069f700(&puStack_90,puVar6,auStack_98);
    }
    else {
      puStack_90 = &UNK_1807ea270;
      puVar6 = puVar1 + 4;
      if (0xf < (ulonglong)puVar1[7]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      iVar4 = FUN_18069dd70(&puStack_90,puVar6,auStack_98);
    }
    puVar6 = puVar1;
    if (iVar4 == 0) {
      _snprintf(param_5,param_6 + -1,&UNK_1807d7d24,auStack_98[0]);
      for (; puVar6 != puVar2; puVar6 = puVar6 + 4) {
        if (0xf < (ulonglong)puVar6[3]) {
          __3_YAXPEAX_Z(*puVar6);
        }
        puVar6[3] = 0xf;
        puVar6[2] = 0;
        *(undefined1 *)puVar6 = 0;
      }
      __3_YAXPEAX_Z(puVar1);
      goto code_r0x00018062c6d1;
    }
    for (; puVar6 != puVar2; puVar6 = puVar6 + 4) {
      if (0xf < (ulonglong)puVar6[3]) {
        __3_YAXPEAX_Z(*puVar6);
      }
      puVar6[3] = 0xf;
      puVar6[2] = 0;
      *(undefined1 *)puVar6 = 0;
    }
code_r0x00018062c649:
    __3_YAXPEAX_Z(puVar1);
  }
  _snprintf(param_5,param_6 + -1,&UNK_1807d7c04,iVar4);
code_r0x00018062c6d1:
  do {
    lVar8 = lVar8 + 1;
  } while (*(char *)(param_5 + lVar8) != '\0');
  *param_7 = lVar8;
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

