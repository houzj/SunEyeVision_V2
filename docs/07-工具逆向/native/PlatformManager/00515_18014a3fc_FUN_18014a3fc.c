
undefined8 FUN_18014a3fc(longlong param_1)

{
  longlong lVar1;
  int iVar2;
  undefined4 uVar3;
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x10);
  FlushFileBuffers(*(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0xe0));
  iVar2 = PostQueuedCompletionStatus(*(undefined8 *)(lVar1 + 0x40),0,0,param_1 + 0x20);
  if (iVar2 == 0) {
    uVar3 = GetLastError();
    FUN_180149034(uVar3,&UNK_1807c4808);
  }
  return 0;
}

