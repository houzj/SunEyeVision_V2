
longlong FUN_1806eb100(longlong param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  char cVar2;
  
  cVar2 = func_0x0001806e3890(param_3);
  if (cVar2 == '\0') {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180769268,&UNK_180769020);
  }
  lVar1 = *(longlong *)(param_3 + 0x58);
  if (lVar1 != 0) {
    return *(int *)(*(longlong *)(param_1 + 0x20) +
                   (longlong)
                   ((int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30) +
                   *(int *)(*(longlong *)(param_1 + 8) + 0x2c)) * 4) + param_2;
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
  }
  else if (*(longlong *)(param_3 + 0x60) == 0) {
    param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
  }
  else {
    param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
  }
  return *(int *)(*(longlong *)(param_1 + 0x20) + (longlong)(int)(param_3 / 0x90) * 4) + param_2;
}

