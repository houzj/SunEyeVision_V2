
void FUN_180196ec0(longlong param_1,longlong param_2,longlong param_3)

{
  uint *puVar1;
  int iVar2;
  longlong lVar3;
  
  if (*(int *)(param_1 + 0x28) != -1) {
    if (*(char *)(param_3 + 0x44) == '\0') {
      lVar3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
    }
    else if (*(longlong *)(param_3 + 0x60) == 0) {
      lVar3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
    }
    else {
      lVar3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
    }
    iVar2 = (int)(lVar3 / 0x90);
    puVar1 = (uint *)(param_2 + *(int *)(param_1 + 0x28) +
                     (longlong)((int)(iVar2 + (iVar2 >> 0x1f & 0x1fU)) >> 5) * 4);
    if (*(char *)(param_3 + 0x44) == '\0') {
      param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x50) + 0x30);
    }
    else if (*(longlong *)(param_3 + 0x60) == 0) {
      param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x30) + 0x88);
    }
    else {
      param_3 = param_3 - *(longlong *)(*(longlong *)(param_3 + 0x60) + 0x80);
    }
    *puVar1 = *puVar1 & ~(1 << ((byte)(param_3 / 0x90) & 0x1f));
  }
  return;
}

