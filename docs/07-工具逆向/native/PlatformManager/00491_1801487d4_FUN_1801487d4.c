
undefined8 FUN_1801487d4(longlong param_1)

{
  byte bVar1;
  byte bVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  bool bVar6;
  
  if (*(int *)(param_1 + 0x18) == 1) {
    bVar2 = *(byte *)(param_1 + 0x98);
    do {
      LOCK();
      bVar1 = *(byte *)(param_1 + 0x98);
      bVar6 = bVar2 == bVar1;
      if (bVar6) {
        *(byte *)(param_1 + 0x98) = bVar2 | 1;
        bVar1 = bVar2;
      }
      bVar2 = bVar1;
      UNLOCK();
    } while (!bVar6);
    if ((bVar2 == 0) &&
       (iVar3 = PostQueuedCompletionStatus
                          (*(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x40),0,0,param_1 + 0x60)
       , iVar3 == 0)) {
      uVar4 = GetLastError();
      FUN_180149034(uVar4,&UNK_1807c4808);
    }
    uVar5 = 0;
  }
  else {
    uVar5 = 0xffffffff;
  }
  return uVar5;
}

