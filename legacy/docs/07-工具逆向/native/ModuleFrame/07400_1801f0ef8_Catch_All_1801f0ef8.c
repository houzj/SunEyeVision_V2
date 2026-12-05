
void Catch_All_1801f0ef8(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *(longlong *)(param_2 + 0x70);
  for (lVar2 = *(longlong *)(param_2 + 0x78); lVar2 != lVar1; lVar2 = lVar2 + 0x30) {
    FUN_180082260();
  }
                    /* WARNING: Subroutine does not return */
  _CxxThrowException((void *)0x0,(ThrowInfo *)0x0);
}

