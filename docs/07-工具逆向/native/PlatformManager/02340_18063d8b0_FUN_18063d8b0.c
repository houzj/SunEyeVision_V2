
void FUN_18063d8b0(longlong param_1,undefined8 param_2,longlong param_3,undefined8 *param_4)

{
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,10,param_1 + 8,param_4,0xfffffffffffffffe);
  FUN_180646830(*(int *)(param_3 + 0x10) + 1,param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x2f;
  param_4[2] = param_4[2] + 1;
  FUN_180646830(*(undefined4 *)(param_3 + 0xc),param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x2f;
  param_4[2] = param_4[2] + 1;
  FUN_180646830(*(int *)(param_3 + 0x14) % 100,param_4);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

