
int FUN_18014ef00(longlong param_1)

{
  int iVar1;
  undefined1 auStackX_8 [8];
  undefined8 auStackX_10 [3];
  
  auStackX_10[0] = *(undefined8 *)(param_1 + 0xd8);
  if ((*(uint *)(param_1 + 0x38) & 0x1000000) == 0) {
    iVar1 = func_0x000180152de0();
  }
  else {
    iVar1 = func_0x000180152de8();
  }
  if ((iVar1 != 0) &&
     (iVar1 = WSAIoctl(auStackX_10[0],0x48000022,0,0,auStackX_10,8,auStackX_8,0,0), iVar1 != 0)) {
    return -1;
  }
  iVar1 = CancelIo(auStackX_10[0]);
  return (iVar1 != 0) - 1;
}

