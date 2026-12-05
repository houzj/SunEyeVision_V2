
void Catch_All_1801f5e00(undefined8 param_1,longlong param_2)

{
  void *pvVar1;
  
  pvVar1 = *(void **)(param_2 + 0x80);
  FUN_180074e90((longlong)pvVar1 + 0x20);
  operator_delete(pvVar1);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

