
undefined1 * FUN_18001c540(longlong param_1,undefined1 *param_2)

{
  char *pcVar1;
  longlong lVar2;
  
  pcVar1 = *(char **)(param_1 + 0x20);
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  if (*pcVar1 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180006300(param_2);
  return param_2;
}

