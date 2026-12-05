
undefined4 FUN_1805dd9e0(longlong param_1)

{
  longlong lVar1;
  undefined4 uVar2;
  
  lVar1 = param_1 + 0x7d3c0;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  uVar2 = *(undefined4 *)(param_1 + 0x7d3f0);
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar2;
}

