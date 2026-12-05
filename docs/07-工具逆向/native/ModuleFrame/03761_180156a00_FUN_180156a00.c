
void FUN_180156a00(longlong param_1,undefined8 param_2,longlong param_3,undefined8 *param_4)

{
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  FUN_180158cf0(local_30,10,param_1 + 8,param_4,0xfffffffffffffffe);
  FUN_1801554e0(*(int *)(param_3 + 0x10) + 1,param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x2f;
  param_4[2] = param_4[2] + 1;
  FUN_1801554e0(*(undefined4 *)(param_3 + 0xc),param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x2f;
  param_4[2] = param_4[2] + 1;
  FUN_1801554e0(*(int *)(param_3 + 0x14) % 100,param_4);
  if ((local_20 != 0) && (local_18 != 0)) {
    FUN_180159fb0(local_28,local_18,local_18 + local_20);
  }
  return;
}

