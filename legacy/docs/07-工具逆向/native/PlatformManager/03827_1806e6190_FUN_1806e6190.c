
void FUN_1806e6190(longlong *param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  if (lVar1 != param_3) {
    if (lVar1 == param_2) {
      FUN_180571410(param_1);
      return;
    }
    FUN_180577f30(lVar1,param_3,0,0xffffffffffffffff);
  }
  return;
}

