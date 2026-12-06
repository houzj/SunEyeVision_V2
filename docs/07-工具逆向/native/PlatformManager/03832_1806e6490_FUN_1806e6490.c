
longlong FUN_1806e6490(longlong param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  int iVar2;
  
  lVar1 = *(longlong *)(param_3 + 0x58);
  if (lVar1 != 0) {
    if (*(int *)(*(int *)(param_1 + 0x2c) + param_2 +
                (longlong)(int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30)
                * 4) != *(int *)(param_3 + 0x38)) {
      if (*(longlong *)(param_3 + 0x58) != 0) {
        if (*(char *)(param_3 + 0x44) == '\0') {
          param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
        }
        else if (*(longlong *)(param_3 + 0x60) == 0) {
          param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
        }
        else {
          param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
        }
        return (longlong)
               *(int *)(*(longlong *)(param_1 + 0x20) + (longlong)(int)(param_3 / 0x90) * 4) +
               *(longlong *)(param_1 + 0x18);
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
      return (longlong)*(int *)(*(longlong *)(param_1 + 0x20) + (longlong)(int)(param_3 / 0x90) * 4)
             + *(longlong *)(param_1 + 0x10);
    }
    if (lVar1 != 0) {
      iVar2 = (int)((lVar1 - *(longlong *)(*(longlong *)(lVar1 + 0x10) + 0x40)) / 0x30) +
              *(int *)(*(longlong *)(param_1 + 8) + 0x2c);
      goto code_r0x0001806e656d;
    }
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
  iVar2 = (int)(param_3 / 0x90);
code_r0x0001806e656d:
  return *(int *)(*(longlong *)(param_1 + 0x20) + (longlong)iVar2 * 4) + param_2;
}

