
void FUN_1801d8cb0(longlong param_1)

{
  int iVar1;
  char cVar2;
  undefined1 *local_res8;
  
  if (*(char *)(param_1 + 0x98) != '\0') {
    *(undefined1 *)(param_1 + 0x80) = 0;
    return;
  }
  if (*(longlong *)(param_1 + 0xa8) != 0) {
    iVar1 = *(int *)(param_1 + 0xb0);
    if (iVar1 < *(int *)(param_1 + 0x90)) {
      FUN_18001f5e0(*(longlong *)(param_1 + 0xa8),(longlong)iVar1 + *(longlong *)(param_1 + 0x88),
                    (longlong)(*(int *)(param_1 + 0x90) - iVar1));
      *(undefined4 *)(param_1 + 0xb0) = 0;
    }
  }
  local_res8 = (undefined1 *)0x0;
  *(undefined8 *)(param_1 + 0x88) = 0;
  *(undefined4 *)(param_1 + 0x94) = 0;
  do {
    cVar2 = (**(code **)(**(longlong **)(param_1 + 0x70) + 8))
                      (*(longlong **)(param_1 + 0x70),&local_res8,param_1 + 0x90);
    if (cVar2 == '\0') {
      *(undefined4 *)(param_1 + 0x90) = 0;
      *(undefined1 *)(param_1 + 0x80) = 0;
      *(undefined1 *)(param_1 + 0x98) = 1;
      return;
    }
  } while (*(int *)(param_1 + 0x90) == 0);
  *(undefined1 **)(param_1 + 0x88) = local_res8;
  *(undefined1 *)(param_1 + 0x80) = *local_res8;
  return;
}

