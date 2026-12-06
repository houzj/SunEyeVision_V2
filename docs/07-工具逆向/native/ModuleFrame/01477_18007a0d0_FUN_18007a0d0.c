
void FUN_18007a0d0(undefined8 param_1,undefined8 param_2)

{
  int iVar1;
  int iVar2;
  int local_res18 [2];
  undefined8 local_res20;
  undefined8 local_18 [2];
  
  iVar2 = 0;
  local_18[0] = 0;
  local_res20 = 0;
  local_res18[0] = 0;
  while( true ) {
    iVar1 = FUN_18007b4f0(param_1,param_2,iVar2,local_18,&local_res20,local_res18);
    if (iVar1 != 0) {
      return;
    }
    iVar1 = FUN_18007c090(param_1,param_2,iVar2,local_18[0],local_res20);
    if (iVar1 != 0) break;
    iVar2 = iVar2 + 1;
    if (local_res18[0] <= iVar2) {
      return;
    }
  }
  return;
}

