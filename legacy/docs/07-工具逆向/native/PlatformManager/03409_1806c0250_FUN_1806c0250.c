
void FUN_1806c0250(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  
  if (*param_1 != 2) {
    lVar1 = func_0x000180702150(param_1,0,1);
    if (lVar1 == 0) {
      (**(code **)(*param_2 + 8))(param_2);
      *param_1 = 2;
      return;
    }
    while (lVar1 == 1) {
      Sleep(0);
      lVar1 = *param_1;
    }
  }
  return;
}

