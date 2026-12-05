
undefined4 FUN_180043cd0(longlong param_1,int param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  BOOL BVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *local_50;
  undefined8 local_48;
  longlong local_40;
  longlong *local_38;
  longlong local_30;
  longlong *local_28;
  
  uVar7 = 0;
  cVar5 = FUN_1800441e0(param_1,3000);
  if (cVar5 == '\0') {
    uVar7 = 0xe000001e;
  }
  else {
    if ((*(HANDLE *)(param_1 + 0x550) != (HANDLE)0x0) &&
       (BVar6 = SetEvent(*(HANDLE *)(param_1 + 0x550)), BVar6 == 0)) {
      GetLastError();
    }
    if (param_2 == 10999) {
      local_48 = 0;
      local_50 = (longlong *)FUN_18001f150();
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      iVar8 = FUN_180115740(&DAT_1802b2890,&local_50);
      if ((iVar8 == 0) && (plVar10 = (longlong *)*local_50, plVar10 != local_50)) {
        do {
          plVar11 = (longlong *)plVar10[3];
          local_30 = plVar10[2];
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar11 + 1) = (int)plVar11[1] + 1;
            UNLOCK();
          }
          local_28 = plVar11;
          if (((local_30 != 0) && (*(int *)(local_30 + 0x50) != 10999)) &&
             (*(int *)(local_30 + 0x50) != 100000)) {
            FUN_1800dd3c0(local_30,0);
          }
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar11 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
          plVar10 = (longlong *)*plVar10;
        } while (plVar10 != local_50);
      }
      if ((*(int *)(param_1 + 0x540) != 0 && *(HANDLE *)(param_1 + 0x548) != (HANDLE)0x0) &&
         (BVar6 = SetEvent(*(HANDLE *)(param_1 + 0x548)), BVar6 == 0)) {
        GetLastError();
      }
      plVar10 = (longlong *)*local_50;
      *local_50 = (longlong)local_50;
      local_50[1] = (longlong)local_50;
      plVar11 = local_50;
      if (plVar10 != local_50) {
        do {
          plVar3 = (longlong *)*plVar10;
          plVar4 = (longlong *)plVar10[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar4 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar11 = local_50;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar11 = local_50;
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                plVar11 = local_50;
              }
            }
          }
          operator_delete(plVar10);
          plVar10 = plVar3;
        } while (plVar3 != plVar11);
      }
      operator_delete(plVar11);
    }
    else {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_180108f30(&DAT_1802b2890,&local_40,param_2);
      if (local_40 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar9 = FUN_18001db50();
          FUN_180015b40(uVar9,4,
                        "[%s@%d] Try to stop procedure, but did not find the procedure, id=%d",
                        "CControlDelegate::StopRunProcedure",0x40f,param_2);
        }
        uVar7 = 0xe0000316;
      }
      else {
        uVar7 = FUN_1800dd3c0(local_40,0);
      }
      plVar10 = local_38;
      if (local_38 != (longlong *)0x0) {
        LOCK();
        plVar11 = local_38 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*local_38)(local_38);
          LOCK();
          piVar1 = (int *)((longlong)plVar10 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_38 + 8))();
          }
        }
      }
    }
  }
  return uVar7;
}

