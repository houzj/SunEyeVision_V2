
ulonglong FUN_18014fb24(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  lVar1 = func_0x00018014f984(param_1 + 0x60,0xffffffff);
  if (lVar1 == 0) {
    uVar3 = 0xffffffff;
  }
  else {
    FUN_18014f2b8(param_1);
    uVar2 = *(longlong *)(lVar1 + 0x60) - *(longlong *)(param_1 + 0x48);
    if ((longlong)uVar2 < 0x7fffffff) {
      uVar3 = uVar2 & 0xffffffff;
      if ((longlong)uVar2 < 0) {
        uVar3 = 0;
      }
    }
    else {
      uVar3 = 0x7fffffff;
    }
  }
  return uVar3;
}

