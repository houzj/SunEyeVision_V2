
void Catch_All_1801f1cc0(undefined8 param_1,longlong param_2)

{
  if (*(longlong **)(param_2 + 0x48) != (longlong *)0x0) {
    (**(code **)(**(longlong **)(param_2 + 0x48) + 0x30))();
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

