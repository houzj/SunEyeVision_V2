
undefined1 * FUN_1807258d0(undefined8 param_1,undefined1 *param_2)

{
  char *pcVar1;
  longlong lVar2;
  char in_stack_00000030;
  
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  pcVar1 = " {\n";
  *param_2 = 0;
  if (in_stack_00000030 != '\0') {
    pcVar1 = " { ";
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

