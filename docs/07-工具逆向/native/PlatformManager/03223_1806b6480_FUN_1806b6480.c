
void FUN_1806b6480(longlong param_1,undefined8 *param_2)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  longlong lStackX_8;
  longlong lStackX_18;
  longlong lStackX_20;
  undefined1 auStack_40 [16];
  longlong *plStack_30;
  
  lStackX_20 = param_1;
  if (param_1 != 0) {
    *(undefined1 *)(param_1 + 0x48) = 1;
    EnterCriticalSection(param_1 + 0x20);
  }
  lVar5 = FUN_1805b2d70(param_1 + 0x10,param_2);
  if ((lVar5 == *(longlong *)(param_1 + 0x10)) ||
     (iVar4 = FUN_1805b2b90(param_2,lVar5 + 0x20), iVar4 < 0)) {
    lStackX_18 = *(longlong *)(param_1 + 0x10);
    plVar7 = &lStackX_18;
  }
  else {
    lStackX_8 = lVar5;
    plVar7 = &lStackX_8;
  }
  lVar5 = *plVar7;
  if (lVar5 != *(longlong *)(param_1 + 0x10)) {
    plVar7 = *(longlong **)(lVar5 + 0x48);
    *(undefined8 *)(lVar5 + 0x48) = 0;
    *(undefined8 *)(lVar5 + 0x40) = 0;
    plStack_30 = plVar7;
    if (plVar7 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar7 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar7)(plVar7);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_30 + 8))();
        }
      }
    }
    FUN_1806b8690(param_1 + 0x10,auStack_40,lVar5);
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      puVar8 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar8 = (undefined8 *)*param_2;
      }
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,2,&UNK_1807ed988,&UNK_1807ed9b0,0x16f,puVar8);
    }
  }
  FUN_1806b5520(param_1,param_2);
  LeaveCriticalSection(param_1 + 0x20);
  *(undefined1 *)(param_1 + 0x48) = 0;
  return;
}

