
void FUN_18007a210(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  int iVar2;
  undefined4 local_res18 [2];
  int local_res20 [2];
  undefined8 local_18 [2];
  
  iVar2 = 0;
  local_18[0] = 0;
  local_res18[0] = 0;
  local_res20[0] = 0;
  while( true ) {
    iVar1 = FUN_18007bb50(param_1,param_2,iVar2,local_18,local_res18,local_res20);
    if (iVar1 != 0) {
      return;
    }
    iVar1 = FUN_18007c1f0(param_1,param_2,iVar2,local_18[0],local_res18[0]);
    if (iVar1 != 0) break;
    iVar2 = iVar2 + 1;
    if (local_res20[0] <= iVar2) {
      return;
    }
  }
  return;
}

