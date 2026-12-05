
void Catch_All_1801f1160(undefined8 param_1,longlong param_2)

{
  void *pvVar1;
  
  pvVar1 = *(void **)(param_2 + 0x48);
  if (pvVar1 != (void *)0x0) {
    _eh_vector_destructor_iterator_(pvVar1,0x40,*(int *)((longlong)pvVar1 + -8),FUN_180083950);
    operator_delete__((int *)((longlong)pvVar1 + -8));
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

