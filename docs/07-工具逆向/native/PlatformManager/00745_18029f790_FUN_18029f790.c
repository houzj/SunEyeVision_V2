
void FUN_18029f790(longlong param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  
  lVar2 = func_0x0001803606fb();
  LOCK();
  uVar1 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar2;
  LOCK();
  *(ulonglong *)((param_4 | 0x45a) + 0x19) = ~uVar1;
  UNLOCK();
  return;
}

