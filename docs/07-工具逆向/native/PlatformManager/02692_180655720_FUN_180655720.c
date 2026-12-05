
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180655720(undefined8 param_1,undefined8 param_2,int param_3)

{
  char *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong lVar9;
  undefined1 auStack_b8 [32];
  int iStack_98;
  undefined8 *puStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  char cStack_68;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined8 uStack_4f;
  undefined8 uStack_47;
  undefined8 uStack_3f;
  undefined8 uStack_37;
  undefined4 uStack_2f;
  undefined2 uStack_2b;
  undefined1 uStack_29;
  ulonglong uStack_28;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  cStack_68 = '\0';
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_47 = 0;
  uStack_3f = 0;
  uStack_37 = 0;
  uStack_2f = 0;
  uStack_2b = 0;
  uStack_29 = 0;
  iStack_98 = param_3;
  _snprintf(&cStack_68,0x3f,&UNK_1807e4ec0);
  lVar6 = 0;
  if (cStack_68 != '\0') {
    lVar9 = -1;
    do {
      lVar6 = lVar9 + 1;
      pcVar1 = (char *)((longlong)&uStack_67 + lVar9);
      lVar9 = lVar6;
    } while (*pcVar1 != '\0');
  }
  lVar6 = FUN_1805820d0(param_2,&cStack_68,0,lVar6);
  if (lVar6 != -1) {
    puStack_88 = (undefined8 *)0x0;
    puStack_80 = (undefined8 *)0x0;
    uStack_78 = 0;
    FUN_18058cf50(param_2,&UNK_1807cd240,&puStack_88);
    puVar3 = puStack_80;
    puVar2 = puStack_88;
    if ((ulonglong)((longlong)puStack_80 - (longlong)puStack_88 >> 5) < 8) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        iStack_98 = 0x22f;
        FUN_18057a4b0(uVar7,4,&UNK_1807d8318,&UNK_1807e4ec8);
      }
    }
    else {
      puVar8 = puStack_88 + 0x10;
      if (0xf < (ulonglong)puStack_88[0x13]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      iVar5 = atoi(puVar8);
      if (iVar5 != 1) {
        puVar8 = puVar2 + 8;
        if (0xf < (ulonglong)puVar2[0xb]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        iVar5 = atoi(puVar8);
        if (param_3 != iVar5) {
          puVar8 = puVar2 + 0x1c;
          if (0xf < (ulonglong)puVar2[0x1f]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          iVar5 = atoi(puVar8);
          if (iVar5 == 0) {
            puVar8 = puVar2 + 0x14;
            if (0xf < (ulonglong)puVar2[0x17]) {
              puVar8 = (undefined8 *)*puVar8;
            }
            atoi(puVar8);
          }
        }
      }
    }
    puVar8 = puVar2;
    if (puVar2 != (undefined8 *)0x0) {
      for (; puVar8 != puVar3; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
      __3_YAXPEAX_Z(puVar2);
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_b8);
  return;
}

