
void FUN_1805d8420(undefined8 param_1,undefined4 param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined *puVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  longlong lStack_20;
  longlong *plStack_18;
  
  uVar9 = 0xfffffffffffffffe;
  FUN_1805dd580(param_1,&lStack_20,param_2);
  if (lStack_20 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 == '\0') goto code_r0x0001805d84c0;
    uVar6 = FUN_18057a310();
    uVar8 = 0x631;
    puVar7 = &UNK_1807d6278;
  }
  else {
    iVar5 = FUN_1806a3a60(lStack_20,param_3);
    if (iVar5 == 0) goto code_r0x0001805d84c0;
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 == '\0') goto code_r0x0001805d84c0;
    uVar6 = FUN_18057a310();
    uVar8 = 0x638;
    puVar7 = &UNK_1807d6240;
  }
  FUN_18057a4b0(uVar6,4,puVar7,&UNK_1807d62b0,uVar8,param_2,uVar9);
code_r0x0001805d84c0:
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
  return;
}

