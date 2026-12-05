
void FUN_18014b06c(longlong param_1)

{
  int iVar1;
  undefined4 uVar2;
  
  iVar1 = PostQueuedCompletionStatus
                    (*(undefined8 *)(*(longlong *)(*(longlong *)(param_1 + 0x60) + 0x10) + 0x40),
                     *(undefined4 *)(param_1 + 0x28),0,param_1 + 0x20);
  if (iVar1 == 0) {
    uVar2 = GetLastError();
    FUN_180149034(uVar2,&UNK_1807c4808);
  }
  return;
}

