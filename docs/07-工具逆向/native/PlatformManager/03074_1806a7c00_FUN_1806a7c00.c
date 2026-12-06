
ulonglong FUN_1806a7c00(undefined8 *param_1,ulonglong param_2,ulonglong param_3,undefined8 *param_4,
                       ulonglong param_5,ulonglong param_6)

{
  code *pcVar1;
  int iVar2;
  ulonglong uVar3;
  
  if ((ulonglong)param_4[2] < param_5) {
    __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
    pcVar1 = (code *)swi(3);
    uVar3 = (*pcVar1)();
    return uVar3;
  }
  uVar3 = param_4[2] - param_5;
  if (uVar3 < param_6) {
    param_6 = uVar3;
  }
  if (0xf < (ulonglong)param_4[3]) {
    param_4 = (undefined8 *)*param_4;
  }
  if ((ulonglong)param_1[2] < param_2) {
    __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
    pcVar1 = (code *)swi(3);
    uVar3 = (*pcVar1)();
    return uVar3;
  }
  uVar3 = param_1[2] - param_2;
  if (uVar3 < param_3) {
    param_3 = uVar3;
  }
  if (0xf < (ulonglong)param_1[3]) {
    param_1 = (undefined8 *)*param_1;
  }
  uVar3 = param_6;
  if (param_3 < param_6) {
    uVar3 = param_3;
  }
  if (uVar3 == 0) {
    iVar2 = 0;
  }
  else {
    iVar2 = func_0x00018074660a((longlong)param_1 + param_2,param_5 + (longlong)param_4);
  }
  uVar3 = (ulonglong)iVar2;
  if (uVar3 == 0) {
    if (param_3 < param_6) {
      return 0xffffffff;
    }
    uVar3 = (ulonglong)(param_3 != param_6);
  }
  return uVar3;
}

