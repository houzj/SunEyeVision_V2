
void FUN_1801577e0(longlong param_1,undefined8 param_2,undefined4 *param_3,undefined8 *param_4)

{
  longlong lVar1;
  int iVar2;
  char *pcVar3;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  FUN_180158cf0(local_30,0xb,param_1 + 8,param_4,0xfffffffffffffffe);
  iVar2 = param_3[2];
  if (0xc < iVar2) {
    iVar2 = iVar2 + -0xc;
  }
  FUN_1801554e0(iVar2,param_4);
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
  pcVar3 = "AM";
  if (0xb < (int)param_3[2]) {
    pcVar3 = "PM";
  }
  if (*pcVar3 == '\0') {
    lVar1 = 0;
  }
  else {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (pcVar3[lVar1] != '\0');
  }
  FUN_180159fb0(param_4,pcVar3,pcVar3 + lVar1);
  if ((local_20 != 0) && (local_18 != 0)) {
    FUN_180159fb0(local_28,local_18,local_18 + local_20);
  }
  return;
}

