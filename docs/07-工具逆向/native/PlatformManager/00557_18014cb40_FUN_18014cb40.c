
void FUN_18014cb40(longlong param_1,longlong param_2)

{
  int *piVar1;
  int iVar2;
  undefined4 uVar3;
  
  if (((*(byte *)(param_2 + 0x38) & 0x40) == 0) || ((*(byte *)(param_2 + 0x38) & 0x20) == 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + 1;
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xffffffbf | 1;
  if (*(longlong *)(param_2 + 0xb8) != -1) {
    iVar2 = UnregisterWaitEx(*(longlong *)(param_2 + 0xb8),0xffffffffffffffff);
    if (iVar2 == 0) {
      uVar3 = GetLastError();
      FUN_180149034(uVar3,&UNK_1807c4930);
    }
    *(undefined8 *)(param_2 + 0xb8) = 0xffffffffffffffff;
  }
  if ((*(char *)(param_2 + 200) == '\0') && ((*(uint *)(param_2 + 0x38) & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  return;
}

