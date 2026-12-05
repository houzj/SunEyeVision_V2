
void FUN_18014f118(undefined1 *param_1,code *param_2)

{
  undefined4 uVar1;
  longlong lVar2;
  longlong lVar3;
  bool bVar4;
  
  lVar2 = CreateEventA(0,1,0);
  if (lVar2 == 0) {
    uVar1 = GetLastError();
    FUN_180149034(uVar1,&UNK_1807c48f0);
  }
  LOCK();
  lVar3 = *(longlong *)(param_1 + 8);
  bVar4 = lVar3 == 0;
  if (bVar4) {
    *(longlong *)(param_1 + 8) = lVar2;
    lVar3 = 0;
  }
  UNLOCK();
  if (bVar4) {
    (*param_2)();
    SetEvent(lVar2);
    *param_1 = 1;
  }
  else {
    CloseHandle(lVar2);
    WaitForSingleObject(lVar3,0xffffffff);
  }
  return;
}

