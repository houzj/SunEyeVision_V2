
uint FUN_18059bce0(longlong *param_1,int param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong **pplVar8;
  longlong *plVar9;
  uint uVar10;
  longlong *plStack_60;
  longlong *plStack_58;
  longlong *plStack_50;
  longlong *plStack_48;
  undefined1 auStack_40 [8];
  longlong *plStack_38;
  
  if (param_2 == param_3) {
    cVar5 = FUN_18057a5b0(2);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,2,&UNK_1807ccff8,&UNK_1807cd018,0x2ed,param_3);
    }
    uVar10 = 1;
  }
  else {
    uVar10 = 0;
    uVar7 = (**(code **)(*param_1 + 0x60))();
    FUN_1806985d0(uVar7,&plStack_60,param_2);
    if (plStack_60 == (longlong *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        FUN_18057a4b0(uVar7,4,&UNK_1807cd068,&UNK_1807cd018,0x2f4,param_2);
      }
    }
    else {
      iVar6 = (**(code **)(*plStack_60 + 0x68))();
      uVar10 = (uint)(iVar6 == 0x14);
      do {
        uVar10 = uVar10 + 1;
        iVar6 = *(int *)((longlong)plStack_60 + 0x1ac);
        if (iVar6 == param_3) break;
        uVar7 = (**(code **)(*param_1 + 0x60))(param_1);
        pplVar8 = (longlong **)FUN_1806985d0(uVar7,auStack_40,iVar6);
        plVar4 = plStack_58;
        plStack_50 = (longlong *)0x0;
        if (&plStack_50 == pplVar8) {
          plVar9 = (longlong *)0x0;
        }
        else {
          plVar9 = pplVar8[1];
          pplVar8[1] = (longlong *)0x0;
          plStack_50 = *pplVar8;
          *pplVar8 = (longlong *)0x0;
        }
        plStack_48 = plStack_58;
        plStack_60 = plStack_50;
        if (plStack_58 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_58 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            puVar3 = (undefined8 *)*plStack_58;
            plStack_58 = plVar9;
            (*(code *)*puVar3)(plVar4);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar9 = plStack_58;
            if (*piVar2 == 0) {
              (**(code **)(*plStack_48 + 8))();
              plVar9 = plStack_58;
            }
          }
        }
        plStack_58 = plVar9;
        plVar4 = plStack_38;
        if (plStack_38 != (longlong *)0x0) {
          LOCK();
          plVar9 = plStack_38 + 1;
          *(int *)plVar9 = (int)*plVar9 + -1;
          UNLOCK();
          if ((int)*plVar9 == 0) {
            (**(code **)*plStack_38)(plStack_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
      } while (plStack_50 != (longlong *)0x0);
      cVar5 = FUN_18057a5b0(1);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        FUN_18057a4b0(uVar7,1,&UNK_1807cd048,&UNK_1807cd018,0x308,param_2,uVar10);
      }
    }
    plVar4 = plStack_58;
    if (plStack_58 != (longlong *)0x0) {
      LOCK();
      plVar9 = plStack_58 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)*plVar9 == 0) {
        (**(code **)*plStack_58)(plStack_58);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_58 + 8))();
        }
      }
    }
  }
  return uVar10;
}

