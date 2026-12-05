
longlong FUN_1800284d0(longlong param_1)

{
  longlong lVar1;
  
  if ((*(ushort *)(param_1 + 0x50) & 0x8000) != 0) {
    *(undefined8 *)(param_1 + 0x28) = 4;
    return 4;
  }
  if ((*(byte *)(param_1 + 0x88) & 1) == 0) {
    lVar1 = *(longlong *)(param_1 + 0x78) - *(longlong *)(param_1 + 0x70);
  }
  else {
    lVar1 = (*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 1) * 2;
  }
  lVar1 = lVar1 + 3;
  if (*(short *)(param_1 + 0x8a) != 0) {
    lVar1 = lVar1 + (*(short *)(param_1 + 0x8a) * 4 + 2);
  }
  if (*(int *)(param_1 + 0x8c) != 0) {
    lVar1 = lVar1 + (*(int *)(param_1 + 0x8c) + 4);
  }
  *(longlong *)(param_1 + 0x28) = lVar1 + 2;
  return lVar1 + 2;
}

