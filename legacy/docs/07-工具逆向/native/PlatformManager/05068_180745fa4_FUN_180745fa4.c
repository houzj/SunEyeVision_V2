
void FUN_180745fa4(longlong param_1,longlong param_2,int param_3,code *param_4)

{
  while( true ) {
    param_3 = param_3 + -1;
    if (param_3 < 0) break;
    param_1 = param_1 - param_2;
    (*param_4)(param_1);
  }
  return;
}

