
undefined * Catch_All_1801e9b40(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  void *pvVar2;
  __uint64 _Var3;
  
  lVar1 = *(longlong *)(param_2 + 0x68);
  *(longlong *)(param_2 + 0x68) = lVar1;
  pvVar2 = (void *)0x0;
  _Var3 = lVar1 + 1;
  if ((_Var3 != 0) && (pvVar2 = operator_new(_Var3), pvVar2 == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *(void **)(param_2 + 0x78) = pvVar2;
  return &DAT_180006807;
}

