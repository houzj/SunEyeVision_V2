
int FUN_1806b1f30(ulonglong param_1,longlong param_2,longlong param_3,ulonglong param_4,
                 ulonglong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  ulonglong auStackX_8 [2];
  undefined8 in_stack_ffffffffffffffb0;
  undefined4 uVar10;
  longlong *plStack_28;
  longlong *plStack_20;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  auStackX_8[0] = param_1;
  if ((param_2 == 0) || (param_3 == 0)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807cae80,&UNK_1807ed0f0,0x16f);
    }
    return -0x1fffffff;
  }
  uVar5 = atoi(param_2);
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar8 = FUN_18057a310();
    FUN_18057a4b0(uVar8,2,&UNK_1807ed138,&UNK_1807ed0f0,0x174,CONCAT44(uVar10,uVar5));
  }
  auStackX_8[0] = auStackX_8[0] & 0xffffffffffffff00;
  plVar9 = (longlong *)0x0;
  plStack_28 = (longlong *)0x0;
  plStack_20 = (longlong *)0x0;
  iVar6 = FUN_1806b0ec0(0,uVar5,&plStack_28);
  if (iVar6 == 0) {
    plVar9 = (longlong *)(**(code **)(*plStack_28 + 0x30))(plStack_28,auStackX_8);
    if (plVar9 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar8 = FUN_18057a310();
        FUN_18057a4b0(uVar8,4,&UNK_1807ed118,&UNK_1807ed0f0,0x185);
      }
      iVar6 = -0x1fffffff;
    }
    else {
      iVar7 = (**(code **)(*plVar9 + 0x58))(plVar9);
      *param_5 = (longlong)iVar7;
      if (param_4 < (ulonglong)(longlong)iVar7) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar8 = FUN_18057a310();
          FUN_18057a4b0(uVar8,4,&UNK_1807e6628,&UNK_1807ed0f0,0x18d,param_4,*param_5);
        }
        iVar6 = -0x1fffffee;
      }
      else {
        cVar4 = FUN_1806f61e0(plVar9,param_3,iVar7);
        if (cVar4 == '\0') {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar8 = FUN_18057a310();
            FUN_18057a4b0(uVar8,4,&UNK_1807ed0d0,&UNK_1807ed0f0,0x196);
          }
          plVar3 = plStack_20;
          iVar6 = -0x1fffff01;
          if (plStack_20 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_20 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plStack_20)(plStack_20);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_20 + 8))();
              }
            }
          }
          goto code_r0x0001806b21c9;
        }
      }
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807d1428,&UNK_1807ed0f0,0x17e);
    }
  }
  plVar3 = plStack_20;
  if (plStack_20 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_20 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_20)(plStack_20);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_20 + 8))();
      }
    }
  }
code_r0x0001806b21c9:
  if (((char)auStackX_8[0] != '\0') && (plVar9 != (longlong *)0x0)) {
    (**(code **)*plVar9)(plVar9,1);
  }
  return iVar6;
}

