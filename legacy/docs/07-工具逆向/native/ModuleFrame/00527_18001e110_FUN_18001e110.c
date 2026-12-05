
void FUN_18001e110(longlong param_1,longlong *param_2)

{
  int *piVar1;
  undefined4 uVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong *plVar8;
  
  iVar6 = _Mtx_lock(param_1 + 0x38);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  if (*param_2 != 0) {
    plVar3 = *(longlong **)(param_1 + 0x48);
    for (plVar4 = (longlong *)*plVar3;
        (plVar8 = plVar3, plVar4 != plVar3 && (plVar8 = plVar4, plVar4[2] != *param_2));
        plVar4 = (longlong *)*plVar4) {
    }
    if (plVar8 != plVar3) {
      *(longlong *)plVar8[1] = *plVar8;
      *(longlong *)(*plVar8 + 8) = plVar8[1];
      *(longlong *)(param_1 + 0x50) = *(longlong *)(param_1 + 0x50) + -1;
      plVar3 = (longlong *)plVar8[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar3 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      operator_delete(plVar8);
      *(int *)(*param_2 + 0x20) = *(int *)(*param_2 + 0x20) + -1;
      *(int *)(*param_2 + 0x24) = *(int *)(*param_2 + 0x24) + -1;
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 != '\0') {
        uVar2 = *(undefined4 *)(*param_2 + 0x2c);
        uVar7 = FUN_18001db50();
        FUN_180015b40(uVar7,1,"[%s@%d] #DisConnect: procedureId=%d#, %d ---> %d",
                      "CAbstractModuleNode::UnPrecede",0x55,*(undefined4 *)(param_1 + 0x28),
                      *(undefined4 *)(param_1 + 0x2c),uVar2);
      }
      if (*(int *)(*param_2 + 0x20) < 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          FUN_180015b40(uVar7,4,"[%s@%d] Dependent count error","CAbstractModuleNode::UnPrecede",
                        0x5a);
        }
        *(undefined4 *)(*param_2 + 0x20) = 0;
      }
      if (*(int *)(*param_2 + 0x24) < 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          FUN_180015b40(uVar7,4,"[%s@%d] Original dependent count error",
                        "CAbstractModuleNode::UnPrecede",0x61);
        }
        *(undefined4 *)(*param_2 + 0x24) = 0;
      }
    }
  }
  iVar6 = _Mtx_unlock(param_1 + 0x38);
  if (iVar6 != 0) {
    std::_Throw_C_error(iVar6);
  }
  plVar3 = (longlong *)param_2[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar4 = plVar3 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar1 = (int *)((longlong)plVar3 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  return;
}

