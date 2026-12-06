
void FUN_18063baa0(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 *puVar3;
  undefined1 uVar4;
  
  lVar1 = param_1[4];
  if (lVar1 == param_1[3]) {
    *(undefined1 *)((longlong)param_1 + 0x3c) = 1;
    return;
  }
  if (*(ulonglong *)(lVar1 + -0x10) != 0) {
    lVar2 = *param_1;
    if (*(char *)(lVar1 + -8) != '\0') {
      if (*(longlong *)(lVar2 + 0x20) - *(longlong *)(lVar2 + 0x18) < 1) {
        FUN_1805fbdb0(lVar2,1);
      }
      puVar3 = *(undefined1 **)(lVar2 + 0x18);
      *(undefined1 **)(lVar2 + 0x18) = puVar3 + 1;
      *puVar3 = 0x2c;
      *(longlong *)(lVar1 + -0x10) = *(longlong *)(lVar1 + -0x10) + 1;
      return;
    }
    uVar4 = 0x3a;
    if ((*(ulonglong *)(lVar1 + -0x10) & 1) == 0) {
      uVar4 = 0x2c;
    }
    if (*(longlong *)(lVar2 + 0x20) - *(longlong *)(lVar2 + 0x18) < 1) {
      FUN_1805fbdb0(lVar2,1);
    }
    puVar3 = *(undefined1 **)(lVar2 + 0x18);
    *(undefined1 **)(lVar2 + 0x18) = puVar3 + 1;
    *puVar3 = uVar4;
  }
  *(longlong *)(lVar1 + -0x10) = *(longlong *)(lVar1 + -0x10) + 1;
  return;
}

