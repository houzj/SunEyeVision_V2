
void FUN_1801e7210(longlong *param_1,undefined8 *param_2)

{
  longlong *plVar1;
  longlong lVar2;
  HANDLE pvVar3;
  bool bVar4;
  
  *param_2 = param_1;
  param_2[3] = 0;
  param_2[2] = 0;
  param_2[1] = 0;
  LOCK();
  lVar2 = *param_1;
  *param_1 = (longlong)param_2;
  UNLOCK();
  if (lVar2 != 0) {
    *(undefined8 **)(lVar2 + 8) = param_2;
    LOCK();
    pvVar3 = *(HANDLE *)(lVar2 + 0x18);
    bVar4 = pvVar3 == (HANDLE)0x0;
    if (bVar4) {
      *(longlong *)(lVar2 + 0x18) = -1;
      pvVar3 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar4) {
      SetEvent(pvVar3);
    }
    LOCK();
    plVar1 = param_2 + 2;
    lVar2 = *plVar1;
    *plVar1 = *plVar1;
    UNLOCK();
    if (lVar2 == 0) {
      pvVar3 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar4 = param_2[2] == 0;
      if (bVar4) {
        param_2[2] = pvVar3;
      }
      UNLOCK();
      if (bVar4) {
        WaitForSingleObject(pvVar3,0xffffffff);
      }
      CloseHandle(pvVar3);
    }
  }
  return;
}

