
undefined8 FUN_1800d3d60(ulonglong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  HANDLE pvVar7;
  undefined8 uVar8;
  void *pvVar9;
  undefined1 local_res10 [8];
  undefined8 local_20;
  longlong *plStack_18;
  
  pvVar7 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  *(HANDLE *)(param_1 + 8) = pvVar7;
  if (pvVar7 == (HANDLE)0x0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Create exit event failed","CModuleRstDispatcher::Start",0x9e);
    }
  }
  else {
    pvVar7 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    *(HANDLE *)(param_1 + 0x10) = pvVar7;
    if (pvVar7 == (HANDLE)0x0) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18001db50();
        FUN_180015b40(uVar8,4,"[%s@%d] Create process event failed","CModuleRstDispatcher::Start",
                      0xa6);
      }
    }
    else {
      pvVar7 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCWSTR)0x0);
      *(HANDLE *)(param_1 + 0x18) = pvVar7;
      if (pvVar7 == (HANDLE)0x0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18001db50();
          FUN_180015b40(uVar8,4,"[%s@%d] Create procedure event failed",
                        "CModuleRstDispatcher::Start",0xad);
        }
      }
      else {
        FUN_1801e3930(local_res10);
        FUN_1801e3990(local_res10,0);
        iVar6 = FUN_1801e3f50(param_1 + 0x40,local_res10,FUN_1800d3390,param_1);
        FUN_1801e38e0(local_res10);
        if (iVar6 == 0) {
          if (DAT_1802b22a0 == 1) {
            *(undefined4 *)(param_1 + 0xe0) = 0x40;
          }
          else {
            *(undefined4 *)(param_1 + 0xe0) = 0x500000;
          }
          pvVar9 = operator_new((longlong)*(int *)(param_1 + 0xe0));
          local_20 = 0;
          plStack_18 = (longlong *)0x0;
          FUN_180071f20(&local_20,pvVar9,param_1 & 0xff);
          FUN_18001d870(param_1 + 0xd0,&local_20);
          plVar4 = plStack_18;
          if (plStack_18 != (longlong *)0x0) {
            LOCK();
            plVar1 = plStack_18 + 1;
            lVar3 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar3 == 1) {
              (**(code **)*plStack_18)(plStack_18);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_18 + 8))();
              }
            }
          }
          FUN_1800d5de0(param_1);
          return 1;
        }
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18001db50();
          FUN_180015b40(uVar8,4,"[%s@%d] Create thread failed, return code:%d",
                        "CModuleRstDispatcher::Start",0xb4,iVar6);
        }
      }
    }
  }
  return 0;
}

