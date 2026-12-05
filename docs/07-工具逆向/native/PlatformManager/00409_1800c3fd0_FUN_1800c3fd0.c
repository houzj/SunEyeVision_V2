
void FUN_1800c3fd0(undefined8 param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  longlong unaff_RBP;
  
  func_0x0001800d2bea();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  LOCK();
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  return;
}

