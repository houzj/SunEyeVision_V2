
void Catch_All_180200a00(undefined8 param_1,longlong param_2)

{
  if (*(longlong *)(*(longlong *)(param_2 + 0x80) + 0x18) == 0) {
    free(*(void **)(param_2 + 0x98));
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

