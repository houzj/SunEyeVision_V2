
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072b5a0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_468 [32];
  undefined8 auStack_448 [2];
  undefined1 auStack_438 [1024];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_468;
  _vacopy(auStack_448,param_3);
  iVar1 = _vsnprintf(auStack_438,0x400,param_2,auStack_448[0]);
  auStack_448[0] = 0;
  if (iVar1 < 0x400) {
    if (-1 < iVar1) {
      FUN_180581e20(param_1,auStack_438,(longlong)iVar1);
      goto DAT_18072b6d2;
    }
    _vacopy(auStack_448,param_3);
    iVar1 = _vsnprintf(0,0,param_2,auStack_448[0]);
    auStack_448[0] = 0;
    if (iVar1 < 0) goto DAT_18072b6d2;
  }
  auStack_448[0] = 0;
  iVar1 = iVar1 + 1;
  uVar3 = func_0x000180745af4((longlong)iVar1);
  _vacopy(auStack_448,param_3);
  iVar2 = _vsnprintf(uVar3,(longlong)iVar1,param_2,auStack_448[0]);
  auStack_448[0] = 0;
  if ((-1 < iVar2) && (iVar2 < iVar1)) {
    FUN_180581e20(param_1,uVar3,(longlong)iVar2);
  }
  func_0x000180745ca0(uVar3);
DAT_18072b6d2:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_468);
  return;
}

