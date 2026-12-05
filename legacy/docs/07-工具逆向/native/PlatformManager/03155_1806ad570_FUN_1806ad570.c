
longlong FUN_1806ad570(longlong param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = __2_YAPEAX_K_Z(0x58);
  if (lVar1 == 0) {
    lVar1 = 0;
  }
  else {
    lVar1 = FUN_1806abdb0(lVar1);
  }
  if (lVar1 == 0) {
    lVar1 = 0;
  }
  else {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (*(char *)(*(longlong *)(param_1 + 0x38) + 0x10 + lVar2) != '\0');
    FUN_1806aba90(lVar1 + 0x38);
    *(undefined8 *)(lVar1 + 0x10) = *(undefined8 *)(param_1 + 0x10);
    *(undefined8 *)(lVar1 + 8) = *(undefined8 *)(param_1 + 8);
    *(undefined1 *)(lVar1 + 0x50) = *(undefined1 *)(param_1 + 0x50);
  }
  return lVar1;
}

