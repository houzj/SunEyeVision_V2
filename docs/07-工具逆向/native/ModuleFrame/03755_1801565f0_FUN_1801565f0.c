
void FUN_1801565f0(longlong param_1,undefined8 param_2,undefined4 *param_3,undefined8 *param_4)

{
  char *pcVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  FUN_180158cf0(local_30,0x18,param_1 + 8,param_4,0xfffffffffffffffe);
  pcVar1 = (&PTR_DAT_1802a63f0)[(int)param_3[6]];
  lVar3 = 0;
  lVar2 = lVar3;
  if (*pcVar1 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180159fb0(param_4,pcVar1,pcVar1 + lVar2);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  pcVar1 = (&PTR_DAT_18021ae00)[(int)param_3[4]];
  if (*pcVar1 != '\0') {
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (pcVar1[lVar3] != '\0');
  }
  FUN_180159fb0(param_4,pcVar1,pcVar1 + lVar3);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_180155420(param_3[3],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_1801554e0(param_3[2],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
  param_4[2] = param_4[2] + 1;
  FUN_1801554e0(param_3[1],param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
  param_4[2] = param_4[2] + 1;
  FUN_1801554e0(*param_3,param_4);
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  FUN_180155420(param_3[5] + 0x76c,param_4);
  if ((local_20 != 0) && (local_18 != 0)) {
    FUN_180159fb0(local_28,local_18,local_18 + local_20);
  }
  return;
}

