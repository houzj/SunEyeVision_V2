
void FUN_180745ff0(longlong param_1,longlong param_2,int param_3,code *param_4)

{
  int iVar1;
  
  for (iVar1 = 0; iVar1 < param_3; iVar1 = iVar1 + 1) {
    (*param_4)(param_1);
    param_1 = param_1 + param_2;
  }
  return;
}

