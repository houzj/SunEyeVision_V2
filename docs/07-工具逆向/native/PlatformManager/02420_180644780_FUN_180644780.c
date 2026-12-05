
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180644780(undefined8 param_1,ulonglong *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined4 uStack_68;
  undefined8 uStack_60;
  ulonglong auStack_58 [2];
  ulonglong uStack_48;
  ulonglong uStack_40;
  ulonglong auStack_38 [2];
  ulonglong uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_68 = 0;
  uStack_20 = 7;
  uStack_28 = 0;
  auStack_38[0] = auStack_38[0] & 0xffffffffffff0000;
  FUN_180582c10(auStack_38,&UNK_1807c92c0,0);
  uStack_40 = 7;
  uStack_48 = 0;
  auStack_58[0] = auStack_58[0] & 0xffffffffffff0000;
  iVar2 = FUN_18058ca30(auStack_58);
  if (iVar2 == 0) {
    FUN_180582390(auStack_58,&UNK_1807c92bc,1);
    FUN_180582390(auStack_58,&UNK_1807e4138,9);
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    if (uStack_40 < 8) {
      if (uStack_48 + 1 != 0) {
        memmove(param_2,auStack_58,(uStack_48 + 1) * 2);
      }
    }
    else {
      *param_2 = auStack_58[0];
      auStack_58[0] = 0;
    }
    param_2[2] = uStack_48;
    param_2[3] = uStack_40;
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_78 = 0x198;
      FUN_18057a4b0(uVar3,4,&UNK_1807e4110,&UNK_1807e40f8);
    }
    param_2[3] = 7;
    param_2[2] = 0;
    *(undefined2 *)param_2 = 0;
    if (uStack_20 < 8) {
      if (uStack_28 + 1 != 0) {
        memmove(param_2,auStack_38,(uStack_28 + 1) * 2);
      }
    }
    else {
      *param_2 = auStack_38[0];
      auStack_38[0] = 0;
    }
    param_2[2] = uStack_28;
    param_2[3] = uStack_20;
    uStack_20 = 7;
    uStack_28 = 0;
    auStack_38[0] = auStack_38[0] & 0xffffffffffff0000;
    if (7 < uStack_40) {
      __3_YAXPEAX_Z(auStack_58[0]);
    }
  }
  uStack_40 = 7;
  uStack_48 = 0;
  auStack_58[0] = auStack_58[0] & 0xffffffffffff0000;
  if (7 < uStack_20) {
    __3_YAXPEAX_Z(auStack_38[0]);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

