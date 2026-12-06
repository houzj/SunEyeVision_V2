
void FUN_180654da0(longlong param_1)

{
  longlong lVar1;
  
  lVar1 = param_1 + 0x178;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  FUN_18059fa80(param_1 + 0x168);
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

