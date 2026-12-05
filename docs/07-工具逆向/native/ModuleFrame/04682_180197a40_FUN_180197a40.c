
longlong FUN_180197a40(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  if (*(int *)(param_1 + 0x34) != -1) {
    lVar1 = FUN_180183570(*(undefined8 *)(param_1 + 0x48));
    if ((lVar1 != 0) && (*(longlong *)(lVar1 + 0x50) == *(longlong *)(param_1 + 8))) {
      return lVar1;
    }
    if (((*(char *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x20) + 0x48) != '\0') &&
        (lVar1 = FUN_180183b10(*(undefined8 *)(param_1 + 0x48),param_2), lVar1 != 0)) &&
       (0 < *(int *)(lVar1 + 0x78))) {
      lVar2 = *(longlong *)(lVar1 + 0x80);
      lVar3 = 0;
      do {
        if (((*(longlong *)(lVar2 + 0x50) == *(longlong *)(param_1 + 8)) &&
            (*(int *)(lVar2 + 0x3c) == 0xb)) &&
           ((*(int *)(lVar2 + 0x40) == 1 && (*(longlong *)(lVar2 + 0x68) == lVar1)))) {
          return lVar2;
        }
        lVar3 = lVar3 + 1;
        lVar2 = lVar2 + 0x90;
      } while (lVar3 < *(int *)(lVar1 + 0x78));
    }
  }
  return 0;
}

