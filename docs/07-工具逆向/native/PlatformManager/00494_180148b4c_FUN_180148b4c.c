
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180148b4c(longlong param_1)

{
  longlong lVar1;
  undefined4 uVar2;
  longlong lVar3;
  
  lVar3 = CreateIoCompletionPort(0xffffffffffffffff,0,0,0);
  *(longlong *)(param_1 + 0x40) = lVar3;
  if (lVar3 == 0) {
    uVar2 = GetLastError();
    FUN_180149034(uVar2,&UNK_1807c4828);
  }
  *(undefined8 *)(param_1 + 0x48) = 0;
  FUN_18014f2b8(param_1);
  lVar3 = param_1 + 0x18;
  lVar1 = param_1 + 0x28;
  *(longlong *)(param_1 + 0x20) = lVar3;
  *(longlong *)lVar3 = lVar3;
  *(longlong *)lVar1 = lVar1;
  *(longlong *)(param_1 + 0x30) = lVar1;
  *(undefined4 *)(param_1 + 0x10) = 0;
  *(undefined8 *)(param_1 + 0x50) = 0;
  *(undefined8 *)(param_1 + 0x58) = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  *(undefined8 *)(param_1 + 0x70) = 0;
  *(undefined8 *)(param_1 + 0x68) = 0;
  *(undefined8 *)(param_1 + 0x78) = 0;
  *(undefined8 *)(param_1 + 0x80) = 0;
  *(undefined8 *)(param_1 + 0x88) = 0;
  *(undefined8 *)(param_1 + 0x90) = 0;
  func_0x000180746610(param_1 + 0x98,0,0x18);
  *(undefined8 *)(param_1 + 0xb0) = 0;
  *(undefined8 *)(param_1 + 0xb8) = 0;
  *(undefined4 *)(param_1 + 0x38) = 0;
  *(undefined8 *)(param_1 + 8) = _UNK_1807c4800;
  return;
}

