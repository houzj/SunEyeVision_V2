
int FUN_18014f1f8(longlong *param_1,undefined8 param_2)

{
  longlong lVar1;
  
  lVar1 = CreateSemaphoreA(0,param_2,0x7fffffff,0);
  *param_1 = lVar1;
  return (lVar1 != 0) - 1;
}

