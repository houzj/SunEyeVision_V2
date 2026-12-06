
void FUN_180744620(longlong *param_1,undefined8 *param_2)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  bool bVar4;
  
  *param_2 = param_1;
  param_2[3] = 0;
  param_2[2] = 0;
  param_2[1] = 0;
  LOCK();
  lVar3 = *param_1;
  *param_1 = (longlong)param_2;
  UNLOCK();
  if (lVar3 != 0) {
    *(undefined8 **)(lVar3 + 8) = param_2;
    LOCK();
    lVar2 = *(longlong *)(lVar3 + 0x18);
    bVar4 = lVar2 == 0;
    if (bVar4) {
      *(longlong *)(lVar3 + 0x18) = -1;
      lVar2 = 0;
    }
    UNLOCK();
    if (!bVar4) {
      SetEvent(lVar2);
    }
    LOCK();
    plVar1 = param_2 + 2;
    lVar3 = *plVar1;
    *plVar1 = *plVar1;
    UNLOCK();
    if (lVar3 == 0) {
      lVar3 = CreateEventA(0,0,0,0);
      LOCK();
      bVar4 = param_2[2] == 0;
      if (bVar4) {
        param_2[2] = lVar3;
      }
      UNLOCK();
      if (bVar4) {
        WaitForSingleObject(lVar3,0xffffffff);
      }
      CloseHandle(lVar3);
    }
  }
  return;
}

