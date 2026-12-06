
/* WARNING: Removing unreachable block (ram,0x0001806a8eb4) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a8de0(undefined8 param_1,undefined8 *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined2 *puVar4;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined4 uStack_88;
  undefined8 uStack_80;
  undefined2 uStack_78;
  undefined6 uStack_76;
  longlong lStack_68;
  ulonglong uStack_60;
  ulonglong auStack_58 [2];
  undefined8 uStack_48;
  ulonglong uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uStack_88 = 0;
  uStack_60 = 7;
  lStack_68 = 0;
  uStack_78 = 0;
  iVar2 = FUN_18058ca30(&uStack_78);
  if (iVar2 == 0) {
    uVar3 = FUN_180583420(auStack_38,&uStack_78,&UNK_1807c92bc);
    puVar4 = (undefined2 *)FUN_180583510(auStack_58,uVar3,&UNK_1807ebec0);
    if (&uStack_78 != puVar4) {
      if (7 < uStack_60) {
        __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
      }
      uStack_60 = 7;
      lStack_68 = 0;
      uStack_78 = 0;
      FUN_180582320(&uStack_78,puVar4);
    }
    if (7 < uStack_40) {
      __3_YAXPEAX_Z(auStack_58[0]);
    }
    uStack_40 = 7;
    uStack_48 = 0;
    auStack_58[0] = auStack_58[0] & 0xffffffffffff0000;
    if (7 < uStack_20) {
      __3_YAXPEAX_Z(auStack_38[0]);
    }
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    if (uStack_60 < 8) {
      if (lStack_68 + 1 != 0) {
        memmove(param_2,&uStack_78,(lStack_68 + 1) * 2);
      }
    }
    else {
      *param_2 = CONCAT62(uStack_76,uStack_78);
    }
    param_2[2] = lStack_68;
    param_2[3] = uStack_60;
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_98 = 0xe5;
      FUN_18057a4b0(uVar3,4,&UNK_1807ebe98,&UNK_1807ebf00);
    }
    uStack_40 = 7;
    uStack_48 = 0;
    auStack_58[0] = auStack_58[0] & 0xffffffffffff0000;
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    memmove(param_2,auStack_58,2);
    param_2[2] = uStack_48;
    param_2[3] = uStack_40;
    uStack_40 = 7;
    uStack_48 = 0;
    auStack_58[0] = auStack_58[0] & 0xffffffffffff0000;
    if (7 < uStack_60) {
      __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_b8);
  return;
}

