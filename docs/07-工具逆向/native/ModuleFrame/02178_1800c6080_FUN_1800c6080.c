
void FUN_1800c6080(undefined8 *param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined8 local_res10;
  undefined1 local_res18 [8];
  
  param_1[5] = param_2[5];
  param_1[6] = param_2[6];
  *(undefined4 *)(param_1 + 7) = *(undefined4 *)(param_2 + 7);
  FUN_1800c5e00();
  local_res10 = *param_1;
  lVar1 = param_2[3];
  lVar2 = param_2[2];
  uVar3 = param_1[2];
  param_1[3] = uVar3;
  FUN_1800705b0(param_1 + 2,local_res18,uVar3,lVar1 - lVar2 >> 3,&local_res10);
  FUN_1800c7250(param_1,*(undefined8 *)*param_2,(undefined8 *)*param_2);
  return;
}

