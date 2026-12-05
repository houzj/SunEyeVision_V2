
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058cf50(longlong param_1,char *param_2,undefined8 param_3)

{
  longlong lVar1;
  ulonglong *puVar2;
  undefined1 *puVar3;
  ulonglong uVar4;
  undefined1 auStack_d8 [48];
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  ulonglong auStack_98 [2];
  ulonglong uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  longlong lStack_68;
  ulonglong uStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uStack_60 = 0xf;
  lVar1 = 0;
  lStack_68 = 0;
  uStack_78 = 0;
  if (*param_2 != '\0') {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (param_2[lVar1] != '\0');
  }
  uStack_a8 = param_3;
  FUN_180577de0(&uStack_78,param_2,lVar1);
  uStack_80 = 0xf;
  uStack_88 = 0;
  auStack_98[0] = auStack_98[0] & 0xffffffffffffff00;
  FUN_180577de0(auStack_98,&UNK_1807c90ad,0);
  FUN_18058fdd0(param_3);
  puVar3 = &uStack_78;
  if (0xf < uStack_60) {
    puVar3 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
  }
  uVar4 = 0;
  while (lVar1 = FUN_1805820d0(param_1,puVar3,uVar4,lStack_68), lVar1 != -1) {
    puVar2 = (ulonglong *)FUN_1805815f0(param_1,auStack_58,uVar4,lVar1 - uVar4);
    if (auStack_98 != puVar2) {
      if (0xf < uStack_80) {
        __3_YAXPEAX_Z(auStack_98[0]);
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      auStack_98[0] = auStack_98[0] & 0xffffffffffffff00;
      if (puVar2[3] < 0x10) {
        if (puVar2[2] != 0xffffffffffffffff) {
          memmove(auStack_98,puVar2);
        }
      }
      else {
        auStack_98[0] = *puVar2;
        *puVar2 = 0;
      }
      uStack_88 = puVar2[2];
      uStack_80 = puVar2[3];
      puVar2[3] = 0xf;
      puVar2[2] = 0;
      *(undefined1 *)puVar2 = 0;
    }
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(auStack_58[0]);
    }
    FUN_18058fcf0(param_3,auStack_98);
    uVar4 = lStack_68 + lVar1;
    puVar3 = &uStack_78;
    if (0xf < uStack_60) {
      puVar3 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
    }
  }
  if (uVar4 < *(ulonglong *)(param_1 + 0x10)) {
    puVar2 = (ulonglong *)
             FUN_1805815f0(param_1,auStack_58,uVar4,*(ulonglong *)(param_1 + 0x10) - uVar4);
    if (auStack_98 != puVar2) {
      if (0xf < uStack_80) {
        __3_YAXPEAX_Z(auStack_98[0]);
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      auStack_98[0] = auStack_98[0] & 0xffffffffffffff00;
      FUN_180581c90(auStack_98,puVar2);
    }
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(auStack_58[0]);
    }
    FUN_18058fcf0(param_3,auStack_98);
  }
  if (0xf < uStack_80) {
    __3_YAXPEAX_Z(auStack_98[0]);
  }
  uStack_80 = 0xf;
  uStack_88 = 0;
  auStack_98[0] = auStack_98[0] & 0xffffffffffffff00;
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_d8);
  return;
}

