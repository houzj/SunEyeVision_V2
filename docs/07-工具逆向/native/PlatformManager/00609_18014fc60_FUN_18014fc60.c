
void FUN_18014fc60(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  undefined4 uVar4;
  
  lVar1 = *param_1;
  lVar2 = *(longlong *)(lVar1 + 0x10);
  UnregisterWait(*(undefined8 *)(lVar1 + 0xf8));
  *(undefined8 *)(lVar1 + 0xf8) = 0;
  param_1[4] = 0;
  iVar3 = PostQueuedCompletionStatus(*(undefined8 *)(lVar2 + 0x40),0,0);
  if (iVar3 == 0) {
    uVar4 = GetLastError();
    FUN_180149034(uVar4,&UNK_1807c4808);
  }
  return;
}

