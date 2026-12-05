
void FUN_1800ad430(longlong param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined8 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  void *pvVar4;
  undefined8 uVar5;
  undefined8 local_20;
  longlong *plStack_18;
  
  if ((undefined8 *)(param_1 + 0x170) != param_4) {
    FUN_180020e00((undefined8 *)(param_1 + 0x170),*(undefined8 *)*param_4,(undefined8 *)*param_4);
  }
  if ((undefined8 *)(param_1 + 0x180) != param_5) {
    FUN_180020e00((undefined8 *)(param_1 + 0x180),*(undefined8 *)*param_5,(undefined8 *)*param_5);
  }
  if ((undefined8 *)(param_1 + 400) != param_2) {
    FUN_180020e00((undefined8 *)(param_1 + 400),*(undefined8 *)*param_2,(undefined8 *)*param_2);
  }
  if ((undefined8 *)(param_1 + 0x1a0) != param_3) {
    FUN_180020e00((undefined8 *)(param_1 + 0x1a0),*(undefined8 *)*param_3,(undefined8 *)*param_3);
  }
  FUN_1800ad580(param_1);
  pvVar4 = operator_new(0x38);
  uVar5 = 0;
  if (pvVar4 != (void *)0x0) {
    uVar5 = FUN_1800af280(pvVar4,*(undefined4 *)(param_1 + 0x28));
  }
  local_20 = 0;
  plStack_18 = (longlong *)0x0;
  FUN_1800af210(&local_20,uVar5);
  FUN_18001d870((undefined8 *)(param_1 + 0x130),&local_20);
  plVar3 = plStack_18;
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_18)(plStack_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_18 + 8))();
      }
    }
  }
  FUN_1800af480(*(undefined8 *)(param_1 + 0x130),param_2,param_3);
  return;
}

