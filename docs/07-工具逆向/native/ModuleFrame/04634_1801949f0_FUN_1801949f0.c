
longlong FUN_1801949f0(longlong param_1,longlong param_2)

{
  if (*(longlong *)(param_2 + 0x58) != 0) {
    if (*(char *)(param_2 + 0x44) == '\0') {
      param_2 = param_2 - *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x30);
    }
    else if (*(longlong *)(param_2 + 0x60) == 0) {
      param_2 = param_2 - *(longlong *)(*(longlong *)(param_2 + 0x30) + 0x88);
    }
    else {
      param_2 = param_2 - *(longlong *)(*(longlong *)(param_2 + 0x60) + 0x80);
    }
    return (longlong)*(int *)(*(longlong *)(param_1 + 0x20) + (longlong)(int)(param_2 / 0x90) * 4) +
           *(longlong *)(param_1 + 0x18);
  }
  if (*(char *)(param_2 + 0x44) == '\0') {
    param_2 = param_2 - *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x30);
  }
  else if (*(longlong *)(param_2 + 0x60) == 0) {
    param_2 = param_2 - *(longlong *)(*(longlong *)(param_2 + 0x30) + 0x88);
  }
  else {
    param_2 = param_2 - *(longlong *)(*(longlong *)(param_2 + 0x60) + 0x80);
  }
  return (longlong)*(int *)(*(longlong *)(param_1 + 0x20) + (longlong)(int)(param_2 / 0x90) * 4) +
         *(longlong *)(param_1 + 0x10);
}

