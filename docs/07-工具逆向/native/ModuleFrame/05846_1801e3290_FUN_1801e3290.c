
bool FUN_1801e3290(undefined8 param_1,int param_2)

{
  int local_res18 [4];
  
  if (DAT_1802b1985 == '\0') {
    return true;
  }
  local_res18[0] = 0;
  FUN_1801e32e0(&DAT_180219e10,param_1,param_2,local_res18);
  return local_res18[0] == param_2;
}

