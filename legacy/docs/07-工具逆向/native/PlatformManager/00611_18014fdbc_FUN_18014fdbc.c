
undefined8 FUN_18014fdbc(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  ushort uVar3;
  int iVar4;
  uint uVar5;
  undefined4 uVar6;
  uint auStackX_8 [2];
  
  lVar1 = *param_1;
  lVar2 = *(longlong *)(lVar1 + 0x10);
  uVar5 = 0x2000;
  if (*(uint *)(lVar1 + 0xe8) < 0x2000) {
    uVar5 = *(uint *)(lVar1 + 0xe8);
  }
  iVar4 = ReadConsoleA(*(undefined8 *)(lVar1 + 0xe0),*(undefined8 *)(lVar1 + 0xf0),uVar5,auStackX_8,
                       0);
  if (iVar4 == 0) {
    iVar4 = GetLastError();
    if (iVar4 < 1) {
      uVar5 = GetLastError();
    }
    else {
      uVar3 = GetLastError();
      uVar5 = uVar3 | 0x80070000;
    }
    param_1[4] = (longlong)(int)uVar5;
  }
  else {
    param_1[4] = 0;
    param_1[5] = (ulonglong)auStackX_8[0];
  }
  iVar4 = PostQueuedCompletionStatus(*(undefined8 *)(lVar2 + 0x40),0,0);
  if (iVar4 == 0) {
    uVar6 = GetLastError();
    FUN_180149034(uVar6,&UNK_1807c4808);
  }
  return 0;
}

