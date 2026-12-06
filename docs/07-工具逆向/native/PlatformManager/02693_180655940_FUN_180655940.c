
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180655940(undefined8 param_1,undefined8 param_2,int param_3,undefined8 param_4)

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
  undefined1 auStack_c8 [32];
  int iStack_a8;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  char cStack_78;
  undefined8 uStack_77;
  undefined8 uStack_6f;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined8 uStack_4f;
  undefined8 uStack_47;
  undefined4 uStack_3f;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  ulonglong uStack_38;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  cStack_78 = '\0';
  uStack_77 = 0;
  uStack_6f = 0;
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_47 = 0;
  uStack_3f = 0;
  uStack_3b = 0;
  uStack_39 = 0;
  iStack_a8 = param_3;
  _snprintf(&cStack_78,0x3f,&UNK_1807e4ec0);
  lVar6 = 0;
  if (cStack_78 != '\0') {
    lVar9 = -1;
    do {
      lVar6 = lVar9 + 1;
      pcVar1 = (char *)((longlong)&uStack_77 + lVar9);
      lVar9 = lVar6;
    } while (*pcVar1 != '\0');
  }
  lVar6 = FUN_1805820d0(param_2,&cStack_78,0,lVar6);
  if (lVar6 != -1) {
    puStack_98 = (undefined8 *)0x0;
    puStack_90 = (undefined8 *)0x0;
    uStack_88 = 0;
    FUN_18058cf50(param_2,&UNK_1807cd240,&puStack_98);
    puVar3 = puStack_90;
    puVar2 = puStack_98;
    if ((ulonglong)((longlong)puStack_90 - (longlong)puStack_98 >> 5) < 8) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        iStack_a8 = 0x253;
        FUN_18057a4b0(uVar7,4,&UNK_1807d8318,&UNK_1807e4ec8);
      }
    }
    else {
      puVar8 = puStack_98 + 0x10;
      if (0xf < (ulonglong)puStack_98[0x13]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      iVar5 = atoi(puVar8);
      if (iVar5 != 1) {
        puVar8 = puVar2 + 8;
        if (0xf < (ulonglong)puVar2[0xb]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        iVar5 = atoi(puVar8);
        if ((param_3 != iVar5) || (iVar5 = FUN_1805b2b90(param_4,puVar2 + 0xc), iVar5 != 0)) {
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
            iVar5 = atoi(puVar8);
            if (param_3 == iVar5) {
              FUN_1805b2b90(param_4,puVar2 + 0x18);
            }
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
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_c8);
  return;
}

