
void FUN_18014c7dc(longlong param_1,longlong param_2)

{
  ushort uVar1;
  int iVar2;
  uint uVar3;
  longlong lStackX_10;
  
  if (*(char *)(param_2 + 0x138) == '\0') {
    lStackX_10 = param_2 + 0x98;
    *(undefined1 *)(param_2 + 0x13a) = 0;
    *(undefined1 *)(param_2 + 0x138) = *(undefined1 *)(param_2 + 0x13c);
    *(undefined1 *)(param_2 + 0x13b) = *(undefined1 *)(param_2 + 0x13c);
  }
  else if (*(char *)(param_2 + 0x139) == '\0') {
    lStackX_10 = param_2 + 0xe8;
    *(undefined1 *)(param_2 + 0x13b) = 0;
    *(undefined1 *)(param_2 + 0x139) = *(undefined1 *)(param_2 + 0x13c);
    *(undefined1 *)(param_2 + 0x13a) = *(undefined1 *)(param_2 + 0x13c);
  }
  iVar2 = QueueUserWorkItem(FUN_18014c684,lStackX_10,0x10);
  if (iVar2 == 0) {
    iVar2 = GetLastError();
    if (iVar2 < 1) {
      uVar3 = GetLastError();
    }
    else {
      uVar1 = GetLastError();
      uVar3 = uVar1 | 0x80070000;
    }
    *(undefined8 *)(lStackX_10 + 0x48) = 0;
    *(longlong *)(lStackX_10 + 0x20) = (longlong)(int)uVar3;
    if (*(longlong *)(param_1 + 0x50) == 0) {
      *(longlong *)(lStackX_10 + 0x48) = lStackX_10;
    }
    else {
      *(undefined8 *)(lStackX_10 + 0x48) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
      *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lStackX_10;
    }
    *(longlong *)(param_1 + 0x50) = lStackX_10;
  }
  return;
}

