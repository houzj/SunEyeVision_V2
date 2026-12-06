
void Catch_All_1801eb62c(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *(longlong *)(param_2 + 0x40);
  for (lVar2 = *(longlong *)(param_2 + 0x58); lVar2 != lVar1; lVar2 = lVar2 + 0x220) {
    FUN_18002e220();
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

