
int FUN_1805d55f0(longlong param_1,longlong param_2,int param_3,uint param_4,undefined4 param_5)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined *puVar10;
  longlong *plVar11;
  undefined4 uVar12;
  undefined8 in_stack_ffffffffffffff80;
  longlong *plStack_58;
  longlong *plStack_50;
  longlong lStack_48;
  longlong *plStack_40;
  longlong *plStack_38;
  longlong *plStack_30;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff80 >> 0x20);
  if (0x7fffffff < param_4) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807d59a8,&UNK_1807d58a8,0x3ce,CONCAT44(uVar12,param_4));
    }
    return -0x1fffffff;
  }
  lVar4 = param_1 + 0x7d490;
  cVar5 = FUN_1806982f0(lVar4,param_4);
  if (cVar5 != '\0') {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807d5960,&UNK_1807d58a8,0x3d4,CONCAT44(uVar12,param_4));
    }
    return -0x1ffffcfd;
  }
  lVar8 = FUN_1806979e0(lVar4,param_5,param_4);
  if (lVar8 == 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807d5910,&UNK_1807d58a8,0x3de,*(undefined8 *)(param_2 + 8),param_4
                   );
    }
    iVar6 = -0x1ffffffd;
    goto code_r0x0001805d5938;
  }
  plStack_38 = (longlong *)0x0;
  plStack_30 = (longlong *)0x0;
  plStack_58 = (longlong *)0x0;
  plStack_50 = (longlong *)0x0;
  FUN_1805fbe80(&plStack_58,lVar8);
  plVar9 = plStack_50;
  plVar11 = plStack_58;
  plStack_30 = plStack_50;
  plStack_38 = plStack_58;
  iVar6 = FUN_180698380(lVar4,param_4,&plStack_38);
  if (iVar6 == 0) {
    iVar6 = (**(code **)(*plVar11 + 0x40))(plVar11,param_4,0);
    if (iVar6 == 0) {
      FUN_180652e70(plVar11,param_2,param_4);
      if (param_3 - 10000U < 999) {
        FUN_1805dd580(param_1,&lStack_48,param_3);
        if (lStack_48 == 0) {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            uVar7 = FUN_18057a310();
            FUN_18057a4b0(uVar7,4,&UNK_1807d5a20,&UNK_1807d58a8,0x3fd,CONCAT44(uVar12,param_3));
          }
          plVar11 = plStack_40;
          iVar6 = -0x1fffffff;
          if (plStack_40 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_40 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar9 = plStack_50;
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_40)(plStack_40);
              LOCK();
              piVar3 = (int *)((longlong)plVar11 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              plVar9 = plStack_50;
              if (*piVar3 == 0) {
                (**(code **)(*plStack_40 + 8))();
                plVar9 = plStack_50;
              }
            }
          }
          goto code_r0x0001805d5911;
        }
        FUN_1806a3820(lStack_48,param_4);
        plVar1 = plStack_40;
        if (plStack_40 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_40 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          plVar9 = plStack_50;
          plVar11 = plStack_58;
          if ((int)*plVar2 == 0) {
            (**(code **)*plStack_40)(plStack_40);
            LOCK();
            piVar3 = (int *)((longlong)plVar1 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            plVar9 = plStack_50;
            plVar11 = plStack_58;
            if (*piVar3 == 0) {
              (**(code **)(*plStack_40 + 8))();
              plVar9 = plStack_50;
              plVar11 = plStack_58;
            }
          }
        }
      }
      iVar6 = (**(code **)(*plVar11 + 0xe8))(plVar11,param_3);
      plVar11 = plStack_50;
      if (iVar6 == 0) {
        if (plVar9 == (longlong *)0x0) {
          return 0;
        }
        LOCK();
        plVar9 = plVar9 + 1;
        *(int *)plVar9 = (int)*plVar9 + -1;
        UNLOCK();
        if ((int)*plVar9 != 0) {
          return 0;
        }
        (**(code **)*plStack_50)(plStack_50);
        LOCK();
        piVar3 = (int *)((longlong)plVar11 + 0xc);
        *piVar3 = *piVar3 + -1;
        UNLOCK();
        if (*piVar3 != 0) {
          return 0;
        }
        (**(code **)(*plStack_50 + 8))();
        return 0;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        uVar12 = 0x40a;
        puVar10 = &UNK_1807d59e8;
code_r0x0001805d58fc:
        FUN_18057a4b0(uVar7,4,puVar10,&UNK_1807d58a8,uVar12);
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        uVar12 = 0x3f1;
        puVar10 = &UNK_1807d5a68;
        goto code_r0x0001805d58fc;
      }
    }
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      uVar12 = 0x3ea;
      puVar10 = &UNK_1807d58f0;
      goto code_r0x0001805d58fc;
    }
  }
code_r0x0001805d5911:
  plVar11 = plStack_50;
  if (plVar9 != (longlong *)0x0) {
    LOCK();
    plVar9 = plVar9 + 1;
    *(int *)plVar9 = (int)*plVar9 + -1;
    UNLOCK();
    if ((int)*plVar9 == 0) {
      (**(code **)*plStack_50)(plStack_50);
      LOCK();
      piVar3 = (int *)((longlong)plVar11 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      if (*piVar3 == 0) {
        (**(code **)(*plStack_50 + 8))();
      }
    }
  }
code_r0x0001805d5938:
  FUN_180698490(lVar4,param_4);
  return iVar6;
}

