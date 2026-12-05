
void Catch_All_1801e9b85(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  puVar1 = *(undefined8 **)(param_2 + 0x60);
  if (0xf < (ulonglong)puVar1[3]) {
    operator_delete((void *)*puVar1);
  }
  puVar1[3] = 0xf;
  puVar1[2] = 0;
  *(undefined1 *)puVar1 = 0;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

