
void Catch_All_1801ebed0(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *(longlong *)(param_2 + 0x50);
  for (lVar2 = *(longlong *)(param_2 + 0x58); lVar2 != lVar1; lVar2 = lVar2 + 0x18) {
    FUN_18003a2b0();
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

