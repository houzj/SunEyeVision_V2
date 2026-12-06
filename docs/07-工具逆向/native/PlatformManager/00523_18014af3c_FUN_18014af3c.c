
undefined8 FUN_18014af3c(longlong *param_1)

{
  longlong lVar1;
  ushort uVar2;
  int iVar3;
  uint uVar4;
  undefined4 uVar5;
  undefined1 auStackX_8 [8];
  
  lVar1 = *(longlong *)(*param_1 + 0x10);
  iVar3 = ReadFile(*(undefined8 *)(*param_1 + 0xe0),0x18085dd70,0,auStackX_8,0);
  if (iVar3 == 0) {
    iVar3 = GetLastError();
    if (iVar3 < 1) {
      uVar4 = GetLastError();
    }
    else {
      uVar2 = GetLastError();
      uVar4 = uVar2 | 0x80070000;
    }
    param_1[4] = (longlong)(int)uVar4;
  }
  iVar3 = PostQueuedCompletionStatus(*(undefined8 *)(lVar1 + 0x40),0,0,param_1 + 4);
  if (iVar3 == 0) {
    uVar5 = GetLastError();
    FUN_180149034(uVar5,&UNK_1807c4808);
  }
  return 0;
}

