
void FUN_180657e90(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  
  lVar1 = param_1 + 0x1d8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if (*(longlong *)(param_1 + 0x208) != 0) {
    FUN_1806583b0(param_2,*param_2,**(undefined8 **)(param_1 + 0x200));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return;
}

