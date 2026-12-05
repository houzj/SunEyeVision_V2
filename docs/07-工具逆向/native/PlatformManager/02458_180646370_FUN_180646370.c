
void FUN_180646370(undefined8 *param_1,longlong param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  
  uVar2 = *(ulonglong *)(param_2 + 0x10);
  uVar3 = *(undefined8 *)(param_2 + 0x18);
  lVar1 = param_2 + 0x20;
  if (*(longlong *)(param_2 + 8) == lVar1) {
    param_1[3] = uVar3;
    param_1[1] = param_1 + 4;
    memmove(param_1 + 4,lVar1,param_2 + 0x20 + (uVar2 - lVar1));
  }
  else {
    param_1[1] = *(longlong *)(param_2 + 8);
    param_1[3] = uVar3;
    *(longlong *)(param_2 + 8) = lVar1;
    *(undefined8 *)(param_2 + 0x18) = 0;
  }
  if ((ulonglong)param_1[3] < uVar2) {
    (**(code **)*param_1)(param_1,uVar2);
  }
  param_1[2] = uVar2;
  return;
}

