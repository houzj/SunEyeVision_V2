
void FUN_180701a20(undefined8 *param_1)

{
  code *pcVar1;
  ulonglong uVar2;
  undefined8 *puVar3;
  uint uVar4;
  int iVar6;
  uint uVar7;
  int iVar8;
  ulonglong uVar5;
  
  iVar6 = *(int *)(param_1 + 2);
  iVar8 = 0;
  if (0 < iVar6) {
    uVar2 = 0;
    do {
      if ((ulonglong)param_1[2] <= uVar2) {
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      puVar3 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar3 = (undefined8 *)*param_1;
      }
      if ((*(char *)((longlong)puVar3 + uVar2) != ' ') &&
         (4 < (byte)(*(char *)((longlong)puVar3 + uVar2) - 9U))) break;
      uVar2 = uVar2 + 1;
      iVar8 = iVar8 + 1;
    } while ((longlong)uVar2 < (longlong)iVar6);
  }
  if (iVar8 == iVar6) {
    param_1[2] = 0;
    if (0xf < (ulonglong)param_1[3]) {
      param_1 = (undefined8 *)*param_1;
    }
    *(undefined1 *)param_1 = 0;
    return;
  }
  if (0 < iVar8) {
    FUN_180578160(param_1,0,(longlong)iVar8);
    iVar6 = iVar6 - iVar8;
  }
  uVar7 = iVar6 - 1;
  uVar2 = (ulonglong)(int)uVar7;
  uVar4 = uVar7;
  if (-1 < (int)uVar7) {
    uVar5 = uVar2;
    do {
      uVar4 = (uint)uVar5;
      if ((ulonglong)param_1[2] <= uVar2) {
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar1 = (code *)swi(3);
        (*pcVar1)();
        return;
      }
      puVar3 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar3 = (undefined8 *)*param_1;
      }
      if ((*(char *)((longlong)puVar3 + uVar2) != ' ') &&
         (4 < (byte)(*(char *)((longlong)puVar3 + uVar2) - 9U))) break;
      uVar4 = uVar4 - 1;
      uVar5 = (ulonglong)uVar4;
      uVar2 = uVar2 - 1;
    } while (-1 < (longlong)uVar2);
  }
  if ((uVar4 != uVar7) && (-1 < (int)uVar4)) {
    FUN_180578160(param_1,(longlong)(int)(uVar4 + 1),0xffffffffffffffff);
  }
  return;
}

