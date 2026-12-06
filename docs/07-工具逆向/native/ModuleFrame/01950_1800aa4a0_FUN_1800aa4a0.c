
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800aa4a0(undefined8 *param_1,undefined1 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  HANDLE pvVar7;
  undefined8 uVar8;
  undefined1 local_res8 [8];
  
  *(undefined1 *)(param_1 + 9) = param_2;
  pvVar7 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
  *param_1 = pvVar7;
  if (pvVar7 == (HANDLE)0x0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Create event failed","CLogLevelWatcher::Start",0x34);
    }
    return 0xe0000002;
  }
  FUN_1801e3930(local_res8);
  FUN_1801e3990(local_res8,0);
  iVar6 = FUN_1801e3f50(param_1 + 1,local_res8,FUN_1800a9c60,param_1);
  FUN_1801e38e0(local_res8);
  if (iVar6 != 0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Create thread failed, return code:%d","CLogLevelWatcher::Start"
                    ,0x3c,iVar6);
    }
    return 0xe0000016;
  }
  if ((DAT_1802b2218 & 1) == 0) {
    DAT_1802b2218 = DAT_1802b2218 | 1;
    _DAT_1802b2230 = 1;
    DAT_1802b2238 = 0;
    DAT_1802b2240 = (longlong *)0x0;
    uRam00000001802b2248 = 0;
    DAT_1802b2250 = 0;
    uRam00000001802b2258 = 0;
    DAT_1802b2260 = 0;
    uRam00000001802b2268 = 0;
    _DAT_1802b2270 = 0;
    atexit(thunk_FUN_18001da80);
  }
  plVar4 = DAT_1802b2240;
  lVar3 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar3 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
          return 0;
        }
      }
    }
  }
  else {
    iVar6 = *(int *)(lVar3 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    if (iVar6 < 2) {
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Watch log level thread is running",
                    "CLogLevelWatcher::Start",0x41);
    }
  }
  return 0;
}

