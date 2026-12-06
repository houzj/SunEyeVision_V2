
void FUN_1801cc810(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined1 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  char cVar3;
  undefined1 local_res20 [8];
  
  uVar1 = *param_1;
  uVar2 = *param_2;
  local_res20[0] = param_4;
  cVar3 = FUN_1801ce2d0(local_res20,uVar2,uVar1);
  if (cVar3 != '\0') {
    *param_2 = uVar1;
    *param_1 = uVar2;
  }
  uVar1 = *param_3;
  cVar3 = FUN_1801ce2d0(local_res20,uVar1,*param_2);
  if (cVar3 != '\0') {
    *param_3 = *param_2;
    *param_2 = uVar1;
    uVar2 = *param_1;
    cVar3 = FUN_1801ce2d0(local_res20,uVar1,uVar2);
    if (cVar3 != '\0') {
      *param_2 = uVar2;
      *param_1 = uVar1;
    }
  }
  return;
}

