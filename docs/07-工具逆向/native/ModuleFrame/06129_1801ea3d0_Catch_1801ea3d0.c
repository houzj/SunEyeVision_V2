
undefined8 Catch_1801ea3d0(undefined8 param_1,longlong param_2)

{
  char *pcVar1;
  longlong lVar2;
  
  pcVar1 = (char *)(**(code **)(**(longlong **)(param_2 + 0x70) + 8))();
  *(undefined8 *)(param_2 + 0xf8) = 0xf;
  *(undefined8 *)(param_2 + 0xf0) = 0;
  *(undefined1 *)(param_2 + 0xe0) = 0;
  if (*pcVar1 == '\0') {
    lVar2 = 0;
  }
  else {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180006300(param_2 + 0xe0,pcVar1,lVar2);
  FUN_18001d750(*(undefined8 *)(param_2 + 0x20),param_2 + 0xe0);
  if (0xf < *(ulonglong *)(param_2 + 0xf8)) {
    operator_delete(*(void **)(param_2 + 0xe0));
  }
  return 0x180015b19;
}

