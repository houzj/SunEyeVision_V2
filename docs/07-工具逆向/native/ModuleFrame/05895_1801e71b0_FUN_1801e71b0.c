
void FUN_1801e71b0(longlong *param_1)

{
  longlong lVar1;
  HANDLE hHandle;
  
  LOCK();
  lVar1 = *param_1;
  *param_1 = *param_1;
  UNLOCK();
  if (lVar1 == 0) {
    hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
    LOCK();
    lVar1 = *param_1;
    if (lVar1 == 0) {
      *param_1 = (longlong)hHandle;
    }
    UNLOCK();
    if (lVar1 == 0) {
      WaitForSingleObject(hHandle,0xffffffff);
    }
    CloseHandle(hHandle);
  }
  return;
}

