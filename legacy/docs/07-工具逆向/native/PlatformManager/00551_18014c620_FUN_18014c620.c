
void FUN_18014c620(longlong param_1,longlong param_2)

{
  int *piVar1;
  uint uVar2;
  uint uVar3;
  
  *(undefined1 *)(param_2 + 0x13c) = 0;
  if (((*(byte *)(param_2 + 0x38) & 0x40) == 0) || ((*(byte *)(param_2 + 0x38) & 0x20) == 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  uVar2 = *(uint *)(param_2 + 0x38);
  uVar3 = uVar2 & 0xffffffbf;
  *(uint *)(param_2 + 0x38) = uVar3 | 1;
  if ((*(char *)(param_2 + 0x138) == '\0') && (*(char *)(param_2 + 0x139) == '\0')) {
    if ((uVar2 & 4) == 0) {
      *(uint *)(param_2 + 0x38) = uVar3 | 5;
      *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
      *(longlong *)(param_1 + 0x58) = param_2;
      return;
    }
  }
  else {
    FUN_18014c418();
  }
  return;
}

