
void FUN_180148ccc(longlong param_1,int param_2)

{
  undefined4 uVar1;
  int iVar2;
  longlong lVar3;
  longlong lStackX_8;
  undefined1 auStackX_10 [8];
  undefined1 auStackX_18 [16];
  
  if (param_2 == 0) {
    uVar1 = 0;
  }
  else {
    uVar1 = FUN_18014fb24();
  }
  GetQueuedCompletionStatus
            (*(undefined8 *)(param_1 + 0x40),auStackX_10,auStackX_18,&lStackX_8,uVar1);
  if (lStackX_8 == 0) {
    iVar2 = GetLastError();
    if (iVar2 != 0x102) {
      uVar1 = GetLastError();
      FUN_180149034(uVar1,&UNK_1807c4848);
    }
  }
  else {
    *(undefined8 *)(lStackX_8 + 0x28) = 0;
    lVar3 = lStackX_8 + -0x20;
    if (*(longlong *)(param_1 + 0x50) == 0) {
      *(longlong *)(lStackX_8 + 0x28) = lVar3;
    }
    else {
      *(undefined8 *)(lStackX_8 + 0x28) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
      *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar3;
    }
    *(longlong *)(param_1 + 0x50) = lVar3;
  }
  return;
}

