
int FUN_1805a5240(longlong *param_1,int param_2)

{
  int *piVar1;
  int iVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  int iVar9;
  undefined8 uVar10;
  longlong lStack_40;
  longlong *plStack_38;
  longlong lStack_30;
  longlong *plStack_28;
  undefined1 auStack_20 [8];
  longlong *plStack_18;
  
  uVar10 = 0xfffffffffffffffe;
  if (param_2 - 21000U < 999) {
    iVar9 = 0;
    uVar6 = (**(code **)(*param_1 + 0x60))();
    FUN_1806985d0(uVar6,&lStack_30,param_2);
    if (lStack_30 == 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807cd768,&UNK_1807cd700,0x3b,param_2,uVar10);
      }
    }
    else {
      do {
        iVar9 = iVar9 + 1;
        iVar2 = *(int *)(lStack_30 + 0x1ac);
        if (0x3e6 < iVar2 - 21000U) break;
        uVar10 = (**(code **)(*param_1 + 0x60))(param_1);
        plVar7 = (longlong *)FUN_1806985d0(uVar10,auStack_20,iVar2);
        plVar4 = plStack_28;
        lStack_40 = 0;
        if (&lStack_40 == plVar7) {
          plVar8 = (longlong *)0x0;
        }
        else {
          plVar8 = (longlong *)plVar7[1];
          plVar7[1] = 0;
          lStack_40 = *plVar7;
          *plVar7 = 0;
        }
        plStack_38 = plStack_28;
        lStack_30 = lStack_40;
        if (plStack_28 != (longlong *)0x0) {
          LOCK();
          plVar7 = plStack_28 + 1;
          *(int *)plVar7 = (int)*plVar7 + -1;
          UNLOCK();
          if ((int)*plVar7 == 0) {
            puVar3 = (undefined8 *)*plStack_28;
            plStack_28 = plVar8;
            (*(code *)*puVar3)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar8 = plStack_28;
            if (*piVar1 == 0) {
              (**(code **)(*plStack_38 + 8))();
              plVar8 = plStack_28;
            }
          }
        }
        plStack_28 = plVar8;
        plVar4 = plStack_18;
        if (plStack_18 != (longlong *)0x0) {
          LOCK();
          plVar7 = plStack_18 + 1;
          *(int *)plVar7 = (int)*plVar7 + -1;
          UNLOCK();
          if ((int)*plVar7 == 0) {
            (**(code **)*plStack_18)(plStack_18);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
      } while (lStack_40 != 0);
    }
    plVar4 = plStack_28;
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar7 = plStack_28 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_28 + 8))();
        }
      }
    }
  }
  else {
    iVar9 = 0;
  }
  return iVar9;
}

