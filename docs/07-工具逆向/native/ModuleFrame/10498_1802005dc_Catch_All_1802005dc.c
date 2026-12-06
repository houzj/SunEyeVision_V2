
void Catch_All_1802005dc(undefined8 param_1,longlong param_2)

{
  if (*(longlong *)(*(longlong *)(param_2 + 0x50) + 0x10) == 0) {
    free(*(void **)(param_2 + 0x20));
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

