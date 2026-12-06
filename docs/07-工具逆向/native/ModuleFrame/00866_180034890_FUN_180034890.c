
void * FUN_180034890(longlong param_1,uint param_2)

{
  void *pvVar1;
  
  pvVar1 = (void *)(param_1 + -0xb8);
  FUN_180021190(pvVar1);
  if ((param_2 & 1) != 0) {
    operator_delete(pvVar1);
  }
  return pvVar1;
}

