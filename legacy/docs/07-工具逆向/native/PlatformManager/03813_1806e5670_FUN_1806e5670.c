
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e5670(longlong param_1,undefined4 param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_b8 [32];
  char acStack_98 [127];
  undefined1 uStack_19;
  ulonglong uStack_18;
  longlong lVar3;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  _snprintf(acStack_98,0x80,&UNK_1807c90b0,param_2);
  uStack_19 = 0;
  if (acStack_98[0] == '\0') {
    lVar2 = 0;
  }
  else {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (acStack_98[lVar1] != '\0');
  }
  FUN_180581e20(param_1 + 0x18,acStack_98,lVar2);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_b8);
  return;
}

