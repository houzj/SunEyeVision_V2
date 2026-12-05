
void FUN_180745f44(longlong param_1,longlong param_2,int param_3,code *param_4)

{
  uint uVar1;
  ulonglong uVar2;
  
  uVar2 = (ulonglong)param_3;
  param_1 = uVar2 * param_2 + param_1;
  while( true ) {
    uVar1 = (int)uVar2 - 1;
    uVar2 = (ulonglong)uVar1;
    if ((int)uVar1 < 0) break;
    param_1 = param_1 - param_2;
    (*param_4)(param_1);
  }
  return;
}

