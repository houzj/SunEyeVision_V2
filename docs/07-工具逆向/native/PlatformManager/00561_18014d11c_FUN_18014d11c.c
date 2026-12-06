
undefined8 FUN_18014d11c(int param_1)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined1 auStack_d8 [16];
  undefined8 uStack_c8;
  int iStack_90;
  
  uVar4 = 0;
  EnterCriticalSection(0x18085ddc0);
  uStack_c8 = 0;
  iStack_90 = param_1;
  for (lVar3 = FUN_18014d098(0x18085dde8,auStack_d8);
      (lVar3 != 0 && (*(int *)(lVar3 + 0x48) == param_1)); lVar3 = func_0x00018014d0d4(lVar3)) {
    LOCK();
    iVar1 = *(int *)(lVar3 + 0xc0);
    *(int *)(lVar3 + 0xc0) = param_1;
    UNLOCK();
    if (iVar1 == 0) {
      iVar1 = PostQueuedCompletionStatus
                        (*(undefined8 *)(*(longlong *)(lVar3 + 0x10) + 0x40),0,0,lVar3 + 0x90);
      if (iVar1 == 0) {
        uVar2 = GetLastError();
        FUN_180149034(uVar2);
      }
    }
    uVar4 = 1;
  }
  LeaveCriticalSection(0x18085ddc0);
  return uVar4;
}

