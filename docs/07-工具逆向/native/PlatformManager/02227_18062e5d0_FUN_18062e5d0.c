
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062e5d0(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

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
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_f8 [32];
  undefined8 uStack_d8;
  undefined *puStack_d0;
  undefined8 *puStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  char cStack_88;
  undefined8 uStack_87;
  undefined8 uStack_7f;
  undefined8 uStack_77;
  undefined8 uStack_6f;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined4 uStack_4f;
  undefined2 uStack_4b;
  undefined1 uStack_49;
  ulonglong uStack_48;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_d8 = CONCAT44(uStack_d8._4_4_,0x19ef);
    puStack_d0 = (undefined *)(param_2 + 5);
    FUN_18057a4b0(uVar8,2,&UNK_1807e24d8,&UNK_1807e2738);
  }
  cStack_88 = '\0';
  uStack_87 = 0;
  uStack_7f = 0;
  uStack_77 = 0;
  uStack_6f = 0;
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_4b = 0;
  uStack_49 = 0;
  puStack_c8 = (undefined8 *)0x0;
  puStack_c0 = (undefined8 *)0x0;
  lVar10 = 0;
  uStack_b8 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_90 = 0xf;
  uStack_98 = 0;
  uStack_a8 = 0;
  lVar11 = lVar10;
  if (*pcVar1 != '\0') {
    lVar11 = -1;
    do {
      lVar11 = lVar11 + 1;
    } while (pcVar1[lVar11] != '\0');
  }
  FUN_180577de0(&uStack_a8,pcVar1,lVar11);
  FUN_18058cf50(&uStack_a8,&UNK_1807cc60c,&puStack_c8);
  if (0xf < uStack_90) {
    __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
  }
  puVar3 = puStack_c0;
  puVar2 = puStack_c8;
  if ((ulonglong)((longlong)puStack_c0 - (longlong)puStack_c8 >> 5) < 3) {
    iVar7 = -0x1fffffff;
    puVar9 = puStack_c8;
    if (puStack_c8 != (undefined8 *)0x0) {
      for (; puVar9 != puVar3; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      goto code_r0x00018062e809;
    }
  }
  else {
    puVar9 = puStack_c8;
    if (0xf < (ulonglong)puStack_c8[3]) {
      puVar9 = (undefined8 *)*puStack_c8;
    }
    uVar5 = atoi(puVar9);
    puVar9 = puVar2 + 8;
    if (0xf < (ulonglong)puVar2[0xb]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar6 = atoi(puVar9);
    uStack_d8 = param_4;
    iVar7 = FUN_180658fc0(extraout_XMM0_Da,uVar5,puVar2 + 4,uVar6);
    if (iVar7 == 0) {
      _snprintf(&cStack_88,0x3f,&UNK_1807e280c);
      lVar11 = -1;
      cVar4 = cStack_88;
      while (cVar4 != '\0') {
        lVar10 = lVar11 + 1;
        cVar4 = *(char *)((longlong)&uStack_87 + lVar11);
        lVar11 = lVar10;
      }
      FUN_180596e20(param_4,0,&cStack_88,lVar10);
      for (puVar9 = puVar2; puVar9 != puVar3; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      __3_YAXPEAX_Z(puVar2);
      goto code_r0x00018062e8d9;
    }
    cVar4 = FUN_18057a5b0(4);
    puVar9 = puVar2;
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_d0 = &UNK_1807e2718;
      uStack_d8 = CONCAT44(uStack_d8._4_4_,0x1a00);
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2738);
    }
    for (; puVar9 != puVar3; puVar9 = puVar9 + 4) {
      if (0xf < (ulonglong)puVar9[3]) {
        __3_YAXPEAX_Z(*puVar9);
      }
      puVar9[3] = 0xf;
      puVar9[2] = 0;
      *(undefined1 *)puVar9 = 0;
    }
code_r0x00018062e809:
    __3_YAXPEAX_Z(puVar2);
  }
  _snprintf(&cStack_88,0x3f,&UNK_1807d7c04,iVar7);
  if (cStack_88 != '\0') {
    lVar11 = -1;
    do {
      lVar10 = lVar11 + 1;
      pcVar1 = (char *)((longlong)&uStack_87 + lVar11);
      lVar11 = lVar10;
    } while (*pcVar1 != '\0');
  }
  FUN_180577de0(param_4,&cStack_88,lVar10);
code_r0x00018062e8d9:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_f8);
  return;
}

