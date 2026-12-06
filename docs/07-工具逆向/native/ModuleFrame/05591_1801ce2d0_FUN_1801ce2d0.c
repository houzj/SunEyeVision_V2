
bool FUN_1801ce2d0(undefined8 param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  int iVar2;
  
  if (*(char *)(param_2 + 0x44) == '\0') {
    param_2 = param_2 - *(longlong *)(*(longlong *)(param_2 + 0x50) + 0x30);
    lVar1 = param_2 / 0x12 + (param_2 >> 0x3f);
    iVar2 = (int)(lVar1 >> 3) - (int)(lVar1 >> 0x3f);
  }
  else {
    if (*(longlong *)(param_2 + 0x60) == 0) {
      lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x30) + 0x88);
    }
    else {
      lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x60) + 0x80);
    }
    iVar2 = (int)((param_2 - lVar1) / 0x90);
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
  return iVar2 < (int)(param_3 / 0x90);
}

