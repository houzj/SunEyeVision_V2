
int FUN_1806b1b80(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined1 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 in_stack_ffffffffffffffc0;
  undefined4 uVar9;
  undefined8 uVar10;
  undefined8 uStack_20;
  longlong *plStack_18;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  uVar10 = 0xfffffffffffffffe;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    puVar8 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar8 = (undefined8 *)*param_3;
    }
    uVar7 = FUN_18057a310();
    FUN_18057a4b0(uVar7,2,&UNK_1807ecf28,&UNK_1807ecf50,300,CONCAT44(uVar9,param_2),puVar8,param_4,
                  uVar10);
  }
  uStack_20 = 0;
  plStack_18 = (longlong *)0x0;
  iVar6 = FUN_1806b0ec0(0,param_2,&uStack_20);
  if (iVar6 == 0) {
    FUN_1806b65e0(uStack_20,param_3,param_4);
    plVar4 = plStack_18;
    if (plStack_18 == (longlong *)0x0) {
      return 0;
    }
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 != 0) {
      return 0;
    }
    (**(code **)*plStack_18)(plStack_18);
    LOCK();
    piVar2 = (int *)((longlong)plVar4 + 0xc);
    *piVar2 = *piVar2 + -1;
    iVar3 = *piVar2;
    UNLOCK();
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807ecec0,&UNK_1807ecf50,0x133,param_3);
    }
    plVar4 = plStack_18;
    if (plStack_18 == (longlong *)0x0) {
      return iVar6;
    }
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 != 0) {
      return iVar6;
    }
    (**(code **)*plStack_18)(plStack_18);
    LOCK();
    piVar2 = (int *)((longlong)plVar4 + 0xc);
    *piVar2 = *piVar2 + -1;
    iVar3 = *piVar2;
    UNLOCK();
  }
  if (iVar3 == 0) {
    (**(code **)(*plStack_18 + 8))();
  }
  return iVar6;
}

