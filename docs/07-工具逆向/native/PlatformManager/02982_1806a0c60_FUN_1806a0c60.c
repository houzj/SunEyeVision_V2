
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a0c60(longlong param_1,undefined4 param_2)

{
  char cVar1;
  int iVar2;
  undefined2 *puVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  undefined8 *puStack_b0;
  undefined8 *puStack_a8;
  undefined4 auStack_98 [2];
  undefined4 uStack_90;
  longlong lStack_88;
  undefined8 uStack_80;
  undefined2 uStack_78;
  undefined6 uStack_76;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_60 = 7;
  uStack_68 = 0;
  uStack_78 = 0;
  auStack_98[0] = param_2;
  puVar3 = (undefined2 *)FUN_18058cb30(auStack_58);
  if (&uStack_78 != puVar3) {
    if (7 < uStack_60) {
      __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
    }
    uStack_60 = 7;
    uStack_68 = 0;
    uStack_78 = 0;
    FUN_180582320(&uStack_78,puVar3);
  }
  if (7 < uStack_40) {
    __3_YAXPEAX_Z(auStack_58[0]);
  }
  FUN_180582390(&uStack_78,&UNK_1807c92bc,1);
  puVar4 = (undefined8 *)FUN_1806a24a0(param_1 + 8,auStack_98);
  if (0xf < (ulonglong)puVar4[3]) {
    puVar4 = (undefined8 *)*puVar4;
  }
  uVar5 = FUN_1806ab460(auStack_58,puVar4);
  FUN_180582ad0(&uStack_78,uVar5,0,0xffffffffffffffff);
  if (7 < uStack_40) {
    __3_YAXPEAX_Z(auStack_58[0]);
  }
  FUN_180582390(&uStack_78,&UNK_1807e3b48,4);
  puVar3 = &uStack_78;
  if (7 < uStack_60) {
    puVar3 = (undefined2 *)CONCAT62(uStack_76,uStack_78);
  }
  lVar6 = LoadLibraryW(puVar3);
  if (lVar6 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18063bb80(auStack_58);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      puStack_b0 = (undefined8 *)FUN_1806a24a0(param_1 + 8,auStack_98);
      if (0xf < (ulonglong)puStack_b0[3]) {
        puStack_b0 = (undefined8 *)*puStack_b0;
      }
      uVar5 = FUN_18057a310();
      uStack_b8 = 0x7f;
      puStack_a8 = puVar4;
      FUN_18057a4b0(uVar5,4,&UNK_1807e3b58,&UNK_1807ead28);
      if (0xf < uStack_40) {
        __3_YAXPEAX_Z(auStack_58[0]);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      puStack_b0 = (undefined8 *)FUN_1806a24a0(param_1 + 8,auStack_98);
      if (0xf < (ulonglong)puStack_b0[3]) {
        puStack_b0 = (undefined8 *)*puStack_b0;
      }
      uVar5 = FUN_18057a310();
      uStack_b8 = 0x84;
      FUN_18057a4b0(uVar5,2,&UNK_1807ead78,&UNK_1807ead28);
    }
    lVar7 = FUN_180746068(200,0x180878bb9);
    if (lVar7 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_b8 = 0x8a;
        FUN_18057a4b0(uVar5,4,&UNK_1807ead48,&UNK_1807ead28);
      }
      iVar2 = FreeLibrary(lVar6);
      if (iVar2 == 0) {
        GetLastError();
      }
    }
    else {
      func_0x000180746610(lVar7,0,200);
      puVar4 = (undefined8 *)FUN_1806a24a0(param_1 + 8,auStack_98);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      _snprintf(lVar7 + 8,0x3f,&UNK_1807cb88c,puVar4);
      *(longlong *)(lVar7 + 0xc0) = lVar6;
      uStack_90 = auStack_98[0];
      uStack_b8 = CONCAT31(uStack_b8._1_3_,uRam0000000180879351);
      lStack_88 = lVar7;
      FUN_1806a26b0(param_1 + 0x18,auStack_58);
    }
  }
  if (7 < uStack_60) {
    __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_d8);
  return;
}

