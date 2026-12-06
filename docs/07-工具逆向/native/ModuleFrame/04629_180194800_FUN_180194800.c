
void FUN_180194800(longlong *param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  
  lVar1 = *param_1;
  if (lVar1 != param_3) {
    if (lVar1 == param_2) {
      FUN_180001ac0(param_1);
      return;
    }
    FUN_180006470(lVar1,param_3,0,0xffffffffffffffff);
  }
  return;
}

