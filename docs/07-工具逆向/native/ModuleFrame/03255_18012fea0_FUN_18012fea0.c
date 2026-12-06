
void FUN_18012fea0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined1 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  
  if (0xf < (ulonglong)param_1[3]) {
    if (0xf < (ulonglong)param_2[3]) {
      uVar3 = *param_1;
      *param_1 = *param_2;
      *param_2 = uVar3;
      return;
    }
    uVar3 = *param_1;
    if (param_2[2] + 1 != 0) {
      memcpy(param_1,param_2,param_2[2] + 1);
    }
    *param_2 = uVar3;
    return;
  }
  if ((ulonglong)param_2[3] < 0x10) {
    if (param_1 != param_2) {
      lVar4 = (longlong)(param_1 + 2) - (longlong)param_1;
      if (param_1 + 2 < param_1) {
        lVar4 = 0;
      }
      if (lVar4 != 0) {
        puVar5 = param_1;
        do {
          uVar2 = *(undefined1 *)puVar5;
          puVar1 = (undefined8 *)((longlong)puVar5 + 1);
          *(undefined1 *)puVar5 =
               *(undefined1 *)(((longlong)param_2 - (longlong)param_1) + (longlong)puVar5);
          *(undefined1 *)(((longlong)param_2 - (longlong)param_1) + -1 + (longlong)puVar1) = uVar2;
          puVar5 = puVar1;
        } while ((longlong)puVar1 - (longlong)param_1 != lVar4);
        return;
      }
    }
  }
  else {
    uVar3 = *param_2;
    if (param_1[2] + 1 != 0) {
      memcpy(param_2,param_1,param_1[2] + 1);
    }
    *param_1 = uVar3;
  }
  return;
}

