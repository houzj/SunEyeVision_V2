
void Catch_All_1801ea600(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  
  lVar1 = *(longlong *)(param_2 + 0x20);
  operator_delete__(*(void **)(lVar1 + 0x10));
  operator_delete__(*(void **)(lVar1 + 0x20));
  operator_delete__(*(void **)(lVar1 + 0x28));
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

