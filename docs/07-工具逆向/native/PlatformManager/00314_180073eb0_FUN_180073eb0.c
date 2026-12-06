
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

uint FUN_180073eb0(uint *param_1)

{
  uint uVar1;
  uint uVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  uint uVar6;
  uint uStackX_8;
  uint uStackX_c;
  
  lVar5 = 8;
  FUN_180074444(&uStackX_8,8);
  uVar1 = uStackX_c;
  uVar6 = uStackX_8;
  uVar2 = FUN_180074048(&uStackX_8);
  if ((uVar2 + uVar6 == 0) &&
     (uStackX_c = uStackX_c - ((int)uVar6 % 0x10001) * uStackX_8, uVar2 == (uStackX_c ^ uVar1))) {
    iVar4 = 0;
    if (uStackX_c == uStackX_8) {
      iVar4 = 1;
    }
  }
  else {
    iVar4 = 1;
  }
  iVar3 = FUN_1800742f4();
  if (iVar3 != 0) {
    iVar4 = iVar4 + 1;
  }
  uVar6 = param_1[1];
  iVar3 = iVar4 + -0x4486a4e8;
  do {
    uVar2 = *param_1;
    uVar6 = uVar6 - (uVar2 * 0x10 + _FUN_180073eb0 ^ (uVar2 >> 5) + _UNK_180073eb4 ^ uVar2 + iVar3);
    param_1[1] = uVar6;
    uVar1 = uVar6 + iVar3;
    iVar3 = iVar3 + -0x576f2b63;
    uVar2 = uVar2 - ((uVar6 >> 5) + _UNK_180073eb4 ^ uVar6 * 0x10 + _FUN_180073eb0 ^ uVar1);
    lVar5 = lVar5 + -1;
    *param_1 = uVar2;
  } while (lVar5 != 0);
  return iVar4 + uVar2 ^ uVar6;
}

