
void FUN_18063e030(longlong param_1,undefined8 param_2,undefined4 *param_3,undefined8 *param_4)

{
  longlong lVar1;
  int iVar2;
  char *pcVar3;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,0xb,param_1 + 8,param_4,0xfffffffffffffffe);
  iVar2 = param_3[2];
  if (0xc < iVar2) {
    iVar2 = iVar2 + -0xc;
  }
  FUN_180646830(iVar2,param_4);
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
  FUN_180647f00(param_4,pcVar3,pcVar3 + lVar1);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

