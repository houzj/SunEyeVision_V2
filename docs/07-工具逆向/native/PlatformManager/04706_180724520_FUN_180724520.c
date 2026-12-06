
undefined1 * FUN_180724520(undefined8 param_1,undefined1 *param_2,char param_3)

{
  char *pcVar1;
  longlong lVar2;
  
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  pcVar1 = "false";
  *param_2 = 0;
  if (param_3 != '\0') {
    pcVar1 = "true";
  }
  if (*pcVar1 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180577de0(param_2);
  return param_2;
}

