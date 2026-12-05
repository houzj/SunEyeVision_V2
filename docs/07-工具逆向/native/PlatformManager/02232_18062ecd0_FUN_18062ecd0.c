
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062ecd0(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  code *pcVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  undefined4 uVar15;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  longlong lStack_c0;
  undefined4 auStack_b8 [2];
  undefined8 uStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  char cStack_88;
  undefined7 uStack_87;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined1 uStack_68;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined4 uStack_4f;
  undefined2 uStack_4b;
  undefined1 uStack_49;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_b0 = param_4;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_c8 = 0x1a5a;
    lStack_c0 = param_2 + 5;
    FUN_18057a4b0(uVar7,2,&UNK_1807e24d8,&UNK_1807e2870);
  }
  puStack_a8 = (undefined8 *)0x0;
  puStack_a0 = (undefined8 *)0x0;
  uVar12 = 0;
  uStack_98 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_70 = 0xf;
  uStack_6f = 0;
  uStack_78 = 0;
  uStack_77 = 0;
  cStack_88 = '\0';
  uVar11 = uVar12;
  if (*pcVar1 != '\0') {
    uVar11 = 0xffffffffffffffff;
    do {
      uVar11 = uVar11 + 1;
    } while (pcVar1[uVar11] != '\0');
  }
  FUN_180577de0(&cStack_88,pcVar1,uVar11);
  uVar15 = FUN_18058cf50(&cStack_88,&UNK_1807db468,&puStack_a8);
  if (0xf < CONCAT71(uStack_6f,uStack_70)) {
    uVar15 = __3_YAXPEAX_Z(CONCAT71(uStack_87,cStack_88));
  }
  uStack_80 = 0;
  uStack_7f = 0;
  uVar7 = FUN_1805a18b0(uVar15,0,0);
  puVar4 = puStack_a0;
  puVar3 = puStack_a8;
  cStack_88 = (char)uVar7;
  uStack_87 = (undefined7)((ulonglong)uVar7 >> 8);
  uVar13 = (longlong)puStack_a0 - (longlong)puStack_a8 >> 5;
  puVar10 = puStack_a8;
  uVar11 = uVar12;
  uVar14 = uVar12;
  if (uVar13 != 0) {
    do {
      puVar9 = puVar10;
      if (0xf < (ulonglong)puVar10[3]) {
        puVar9 = (undefined8 *)*puVar10;
      }
      auStack_b8[0] = atoi(puVar9);
      lVar8 = FUN_1805a2b50(extraout_XMM0_Da,CONCAT71(uStack_87,cStack_88),
                            *(undefined8 *)(CONCAT71(uStack_87,cStack_88) + 8),auStack_b8);
      if (uVar11 == 0xaaaaaaaaaaaaaa9) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
      uVar11 = uVar11 + 1;
      uStack_80 = (undefined1)uVar11;
      uStack_7f = (undefined7)(uVar11 >> 8);
      *(longlong *)(CONCAT71(uStack_87,cStack_88) + 8) = lVar8;
      **(longlong **)(lVar8 + 8) = lVar8;
      uVar14 = uVar14 + 1;
      puVar10 = puVar10 + 4;
    } while (uVar14 < uVar13);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uVar7 = uStack_b0;
  iVar6 = FUN_1805f27c0(0x180879580,&cStack_88,uStack_b0);
  puVar9 = (undefined8 *)CONCAT71(uStack_87,cStack_88);
  puVar10 = (undefined8 *)*puVar9;
  *puVar9 = puVar9;
  puVar9[1] = puVar9;
  if (iVar6 == 0) {
    while (puVar10 != puVar9) {
      puVar10 = (undefined8 *)*puVar10;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar9);
    puVar10 = puVar3;
    if (puVar3 != (undefined8 *)0x0) {
      for (; puVar10 != puVar4; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
      __3_YAXPEAX_Z(puVar3);
    }
  }
  else {
    while (puVar10 != puVar9) {
      puVar10 = (undefined8 *)*puVar10;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar9);
    puVar10 = puVar3;
    if (puVar3 != (undefined8 *)0x0) {
      for (; puVar10 != puVar4; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
      __3_YAXPEAX_Z(puVar3);
    }
    cStack_88 = '\0';
    uStack_87 = 0;
    uStack_80 = 0;
    uStack_7f = 0;
    uStack_78 = 0;
    uStack_77 = 0;
    uStack_70 = 0;
    uStack_6f = 0;
    uStack_68 = 0;
    uStack_67 = 0;
    uStack_5f = 0;
    uStack_57 = 0;
    uStack_4f = 0;
    uStack_4b = 0;
    uStack_49 = 0;
    _snprintf(&cStack_88,0x3f,&UNK_1807d7c04,iVar6);
    if (cStack_88 != '\0') {
      uVar11 = 0xffffffffffffffff;
      do {
        uVar12 = uVar11 + 1;
        pcVar1 = (char *)((longlong)&uStack_87 + uVar11);
        uVar11 = uVar12;
      } while (*pcVar1 != '\0');
    }
    FUN_180577de0(uVar7,&cStack_88,uVar12);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

