
undefined8 FUN_18014a9c8(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  ushort uVar3;
  int iVar4;
  uint uVar5;
  undefined4 uVar6;
  longlong lVar7;
  undefined4 auStackX_8 [2];
  
  lVar1 = *(longlong *)(param_1 + 0x58);
  lVar2 = *(longlong *)(lVar1 + 0x10);
  do {
    iVar4 = WaitNamedPipeW(*(undefined8 *)(lVar1 + 0xe8),30000);
    if (iVar4 == 0) {
code_r0x00018014aa17:
      iVar4 = GetLastError();
      if (iVar4 < 1) {
        uVar5 = GetLastError();
      }
      else {
        uVar3 = GetLastError();
        uVar5 = uVar3 | 0x80070000;
      }
      *(longlong *)(param_1 + 0x20) = (longlong)(int)uVar5;
code_r0x00018014aa61:
      iVar4 = PostQueuedCompletionStatus(*(undefined8 *)(lVar2 + 0x40),0,0);
      if (iVar4 == 0) {
        uVar6 = GetLastError();
        FUN_180149034(uVar6,&UNK_1807c4808);
      }
      return 0;
    }
    lVar7 = FUN_18014a250(*(undefined8 *)(lVar1 + 0xe8),auStackX_8);
    if (lVar7 != -1) {
      iVar4 = FUN_18014a32c(lVar2,lVar1,lVar7,auStackX_8[0]);
      if (iVar4 == 0) {
        *(undefined8 *)(param_1 + 0x20) = 0;
        goto code_r0x00018014aa61;
      }
      goto code_r0x00018014aa17;
    }
    SwitchToThread();
  } while( true );
}

