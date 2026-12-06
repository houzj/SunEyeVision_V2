
void thunk_FUN_1801a2d90(longlong *param_1)

{
  longlong *plVar1;
  uint uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  void *pvStack_20;
  longlong lStack_18;
  undefined8 uStack_10;
  
  uVar5 = 0xfffffffffffffffe;
  plVar1 = (longlong *)(**(code **)(*param_1 + 0xa8))();
  pvStack_20 = (void *)0x0;
  lStack_18 = 0;
  uVar3 = 0;
  uStack_10 = 0;
  (**(code **)(*plVar1 + 0x78))(plVar1,param_1,&pvStack_20,*plVar1,uVar5);
  uVar4 = uVar3;
  if (lStack_18 - (longlong)pvStack_20 >> 3 != 0) {
    do {
      (**(code **)(*plVar1 + 0x30))(plVar1,param_1,*(undefined8 *)(uVar4 + (longlong)pvStack_20));
      uVar2 = (int)uVar3 + 1;
      uVar3 = (ulonglong)uVar2;
      uVar4 = uVar4 + 8;
    } while ((ulonglong)(longlong)(int)uVar2 < (ulonglong)(lStack_18 - (longlong)pvStack_20 >> 3));
  }
  plVar1 = (longlong *)(**(code **)(*plVar1 + 0x10))(plVar1,param_1);
  if (*plVar1 != 0) {
    FUN_1801a50f0(plVar1);
  }
  if (pvStack_20 != (void *)0x0) {
    operator_delete(pvStack_20);
  }
  return;
}

