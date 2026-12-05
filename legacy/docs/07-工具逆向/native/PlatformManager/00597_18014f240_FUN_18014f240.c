
void FUN_18014f240(undefined8 *param_1)

{
  int iVar1;
  
  iVar1 = ReleaseSemaphore(*param_1,1);
  if (iVar1 == 0) {
    func_0x0001807466e8();
  }
  return;
}

