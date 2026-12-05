
void FUN_180662080(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  
  lVar1 = param_1 + 0x250;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (*(longlong *)(param_1 + 0x278) != 0) {
    FUN_18059f720(param_2);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

