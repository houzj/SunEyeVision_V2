
undefined8 FUN_18014d1d8(int param_1)

{
  int iVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 auStack_d8 [16];
  undefined8 uStack_c8;
  int iStack_90;
  undefined *puStack_30;
  
  if (param_1 == 0) {
    iVar3 = 2;
  }
  else {
    if (param_1 != 1) {
      if (param_1 == 2) {
        puStack_30 = &UNK_18014d1f2;
        iVar3 = FUN_18014d11c(1);
        if (iVar3 != 0) {
          puStack_30 = &UNK_18014d1ff;
          Sleep(0xffffffff);
          return 1;
        }
      }
      return 0;
    }
    iVar3 = 0x15;
  }
  uVar5 = 0;
  EnterCriticalSection(0x18085ddc0);
  uStack_c8 = 0;
  iStack_90 = iVar3;
  for (lVar4 = FUN_18014d098(0x18085dde8,auStack_d8);
      (lVar4 != 0 && (*(int *)(lVar4 + 0x48) == iVar3)); lVar4 = func_0x00018014d0d4(lVar4)) {
    LOCK();
    iVar1 = *(int *)(lVar4 + 0xc0);
    *(int *)(lVar4 + 0xc0) = iVar3;
    UNLOCK();
    if (iVar1 == 0) {
      iVar1 = PostQueuedCompletionStatus
                        (*(undefined8 *)(*(longlong *)(lVar4 + 0x10) + 0x40),0,0,lVar4 + 0x90);
      if (iVar1 == 0) {
        uVar2 = GetLastError();
        FUN_180149034(uVar2);
      }
    }
    uVar5 = 1;
  }
  LeaveCriticalSection(0x18085ddc0);
  return uVar5;
}

