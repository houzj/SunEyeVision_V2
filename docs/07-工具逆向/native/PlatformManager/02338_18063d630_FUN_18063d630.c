
void FUN_18063d630(longlong param_1,undefined8 param_2,undefined4 *param_3,undefined8 *param_4)

{
  char *pcVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,0x18,param_1 + 8,param_4,0xfffffffffffffffe);
  pcVar1 = *(char **)((longlong)(int)param_3[6] * 8 + 0x180856340);
  lVar3 = 0;
  lVar2 = lVar3;
  if (*pcVar1 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180647f00(param_4,pcVar1,pcVar1 + lVar2);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  pcVar1 = *(char **)(&UNK_1807c72c0 + (longlong)(int)param_3[4] * 8);
  if (*pcVar1 != '\0') {
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (pcVar1[lVar3] != '\0');
  }
  FUN_180647f00(param_4,pcVar1,pcVar1 + lVar3);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_180646770(param_3[3],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_180646830(param_3[2],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
  param_4[2] = param_4[2] + 1;
  FUN_180646830(param_3[1],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
  param_4[2] = param_4[2] + 1;
  FUN_180646830(*param_3,param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_180646770(param_3[5] + 0x76c,param_4);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

