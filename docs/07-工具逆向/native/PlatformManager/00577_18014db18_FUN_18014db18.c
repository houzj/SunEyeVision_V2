
void FUN_18014db18(longlong *param_1)

{
  int iVar1;
  undefined4 uVar2;
  
  iVar1 = PostQueuedCompletionStatus
                    (*(undefined8 *)(*(longlong *)(*param_1 + 0x10) + 0x40),(int)param_1[5],0,
                     param_1 + 4);
  if (iVar1 == 0) {
    uVar2 = GetLastError();
    FUN_180149034(uVar2,&UNK_1807c4808);
  }
  return;
}

