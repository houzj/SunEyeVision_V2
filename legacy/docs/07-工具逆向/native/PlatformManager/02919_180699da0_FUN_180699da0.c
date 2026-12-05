
void FUN_180699da0(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  longlong *plVar2;
  int *piVar3;
  char cVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong *plVar10;
  undefined4 uVar11;
  undefined4 extraout_XMM0_Da;
  undefined8 uVar12;
  longlong lStack_50;
  longlong *plStack_48;
  longlong *plStack_38;
  
  uVar12 = 0xfffffffffffffffe;
  uVar11 = 0;
  lStack_50 = 0;
  plStack_48 = (longlong *)0x0;
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    uVar11 = EnterCriticalSection(lVar1);
  }
  plVar10 = (longlong *)**(longlong **)(param_1 + 0x30);
  if (plVar10 != *(longlong **)(param_1 + 0x30)) {
    do {
      plVar8 = plStack_48;
      plVar5 = (longlong *)plVar10[6];
      lVar6 = plVar10[5];
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar5 + 1) = (int)plVar5[1] + 1;
        UNLOCK();
      }
      plStack_38 = plStack_48;
      lStack_50 = lVar6;
      if (plStack_48 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_48 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          puVar7 = (undefined8 *)*plStack_48;
          plStack_48 = plVar5;
          uVar11 = (*(code *)*puVar7)(plVar8);
          LOCK();
          piVar3 = (int *)((longlong)plVar8 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          plVar5 = plStack_48;
          if (*piVar3 == 0) {
            uVar11 = (**(code **)(*plStack_38 + 8))();
            plVar5 = plStack_48;
          }
        }
      }
      plStack_48 = plVar5;
      if (lVar6 != 0) {
        lVar6 = *param_2;
        lVar9 = FUN_1805a39d0(uVar11,lVar6,*(undefined8 *)(lVar6 + 8),&lStack_50,uVar12);
        if (param_2[1] == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_2[1] = param_2[1] + 1;
        *(longlong *)(lVar6 + 8) = lVar9;
        **(longlong **)(lVar9 + 8) = lVar9;
        uVar11 = extraout_XMM0_Da;
      }
      if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar10[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar5 + 0x19);
          plVar10 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar5 + 0x19);
            plVar10 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar4 = *(char *)(plVar10[1] + 0x19);
          plVar8 = (longlong *)plVar10[1];
          plVar5 = plVar10;
          while ((plVar10 = plVar8, cVar4 == '\0' && (plVar5 == (longlong *)plVar10[2]))) {
            cVar4 = *(char *)(plVar10[1] + 0x19);
            plVar8 = (longlong *)plVar10[1];
            plVar5 = plVar10;
          }
        }
      }
    } while (plVar10 != *(longlong **)(param_1 + 0x30));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  plVar10 = plStack_48;
  if (plStack_48 != (longlong *)0x0) {
    LOCK();
    plVar5 = plStack_48 + 1;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)*plVar5 == 0) {
      (**(code **)*plStack_48)(plStack_48);
      LOCK();
      piVar3 = (int *)((longlong)plVar10 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      if (*piVar3 == 0) {
        (**(code **)(*plStack_48 + 8))();
      }
    }
  }
  return;
}

