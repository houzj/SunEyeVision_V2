
void FUN_18063e2e0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 *param_4)

{
  undefined4 uVar1;
  int iVar2;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,6,param_1 + 8,param_4,0xfffffffffffffffe);
  if (99999999 < *(longlong *)(param_2 + 0x18) - *(longlong *)(param_1 + 0x18)) {
    uVar1 = FUN_18063ce80(param_3);
    *(undefined4 *)(param_1 + 0x20) = uVar1;
    *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_2 + 0x18);
  }
  iVar2 = *(int *)(param_1 + 0x20);
  if (iVar2 < 0) {
    iVar2 = -iVar2;
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x2d;
  }
  else {
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x2b;
  }
  param_4[2] = param_4[2] + 1;
  FUN_180646830(iVar2 / 0x3c,param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
  param_4[2] = param_4[2] + 1;
  FUN_180646830(iVar2 % 0x3c,param_4);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

