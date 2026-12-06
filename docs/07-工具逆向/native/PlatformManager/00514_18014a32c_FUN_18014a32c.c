
undefined8 FUN_18014a32c(longlong param_1,longlong param_2,undefined8 param_3,uint param_4)

{
  int iVar1;
  longlong lVar2;
  byte abStack_28 [4];
  undefined4 uStack_24;
  undefined1 auStack_20 [24];
  
  uStack_24 = 0;
  iVar1 = SetNamedPipeHandleState(param_3,&uStack_24,0,0);
  if (iVar1 == 0) {
    iVar1 = GetLastError();
    if (iVar1 == 0x57) {
      SetLastError(0x2736);
    }
  }
  else {
    iVar1 = FUN_180152d80(param_3,auStack_20,abStack_28,4,0x10);
    if (iVar1 == 0) {
      if (((abStack_28[0] & 0x10) == 0) && ((abStack_28[0] & 0x20) == 0)) {
        lVar2 = CreateIoCompletionPort(param_3,*(undefined8 *)(param_1 + 0x40),param_2,0);
        if (lVar2 == 0) {
          *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x100000;
        }
      }
      else {
        *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x1000000;
      }
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | param_4;
      *(undefined8 *)(param_2 + 0xe0) = param_3;
      return 0;
    }
  }
  return 0xffffffff;
}

