
undefined8 FUN_18014afd4(longlong param_1)

{
  longlong lVar1;
  ushort uVar2;
  int iVar3;
  uint uVar4;
  undefined4 uVar5;
  undefined1 auStackX_8 [8];
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x60) + 0x10);
  iVar3 = WriteFile(*(undefined8 *)(*(longlong *)(param_1 + 0x60) + 0xe0),
                    *(undefined8 *)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x70),auStackX_8,0);
  if (iVar3 == 0) {
    iVar3 = GetLastError();
    if (iVar3 < 1) {
      uVar4 = GetLastError();
    }
    else {
      uVar2 = GetLastError();
      uVar4 = uVar2 | 0x80070000;
    }
    *(longlong *)(param_1 + 0x20) = (longlong)(int)uVar4;
  }
  iVar3 = PostQueuedCompletionStatus(*(undefined8 *)(lVar1 + 0x40),0,0,param_1 + 0x20);
  if (iVar3 == 0) {
    uVar5 = GetLastError();
    FUN_180149034(uVar5,&UNK_1807c4808);
  }
  return 0;
}

