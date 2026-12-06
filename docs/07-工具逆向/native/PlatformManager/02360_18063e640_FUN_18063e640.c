
void FUN_18063e640(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 *param_4)

{
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,1,param_1 + 8,param_4,0xfffffffffffffffe);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[1] + param_4[2]) = *(undefined1 *)(param_1 + 0x18);
  param_4[2] = param_4[2] + 1;
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

