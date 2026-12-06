
void Catch_All_1801ea9d0(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  
  plVar1 = *(longlong **)(param_2 + 0x20);
  if (plVar1 != *(longlong **)(param_2 + 0x60)) {
    do {
      FUN_18001f2b0();
      plVar1 = (longlong *)*plVar1;
    } while (plVar1 != (longlong *)*(longlong *)(param_2 + 0x60));
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

