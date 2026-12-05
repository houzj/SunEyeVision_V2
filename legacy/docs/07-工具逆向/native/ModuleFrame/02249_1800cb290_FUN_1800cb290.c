
bool FUN_1800cb290(longlong param_1,undefined4 param_2)

{
  longlong local_res8;
  undefined4 local_res10 [6];
  
  local_res10[0] = param_2;
  FUN_18009ac40((longlong *)(param_1 + 8),&local_res8,local_res10);
  return local_res8 != *(longlong *)(param_1 + 8);
}

