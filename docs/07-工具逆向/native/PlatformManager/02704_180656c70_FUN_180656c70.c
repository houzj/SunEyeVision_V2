
undefined8 FUN_180656c70(longlong param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  code *pcVar5;
  char cVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,2,&UNK_1807e5378,&UNK_1807e5350,0x368,*(undefined4 *)(param_1 + 0x50),uVar8)
    ;
  }
  lVar2 = param_1 + 0x1d8;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  FUN_180577de0(param_2,&UNK_1807d7da4,3);
  if (*(longlong *)(param_1 + 0x208) != 0) {
    puVar3 = *(undefined8 **)(param_1 + 0x200);
    for (puVar4 = (undefined8 *)*puVar3; puVar4 != puVar3; puVar4 = (undefined8 *)*puVar4) {
      FUN_180581d00(param_2,puVar4 + 2,0,0xffffffffffffffff);
      FUN_180581e20(param_2,&UNK_1807cc60c);
    }
    uVar1 = param_2[2] - 1;
    if ((ulonglong)param_2[2] <= uVar1) {
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      pcVar5 = (code *)swi(3);
      uVar8 = (*pcVar5)();
      return uVar8;
    }
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    *(undefined1 *)((longlong)param_2 + uVar1) = 0;
  }
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  return 0;
}

