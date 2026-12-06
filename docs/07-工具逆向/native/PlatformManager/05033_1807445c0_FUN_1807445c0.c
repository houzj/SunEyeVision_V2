
void FUN_1807445c0(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  LOCK();
  lVar1 = *param_1;
  *param_1 = *param_1;
  UNLOCK();
  if (lVar1 == 0) {
    lVar2 = CreateEventA(0,0,0,0);
    LOCK();
    lVar1 = *param_1;
    if (lVar1 == 0) {
      *param_1 = lVar2;
    }
    UNLOCK();
    if (lVar1 == 0) {
      WaitForSingleObject(lVar2,0xffffffff);
    }
    CloseHandle(lVar2);
  }
  return;
}

