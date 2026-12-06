
void FUN_18014c2c0(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  ushort uVar2;
  int iVar3;
  uint uVar4;
  undefined8 *puVar5;
  undefined8 *puStackX_10;
  
  if (*(char *)(param_2 + 0x138) == '\0') {
    puStackX_10 = (undefined8 *)(param_2 + 0x58);
    *(undefined1 *)(param_2 + 0x138) = *(undefined1 *)(param_2 + 0x13c);
    *(undefined1 *)(param_2 + 0x13b) = *(undefined1 *)(param_2 + 0x13c);
    *(undefined1 *)(param_2 + 0x13a) = 0;
    puVar5 = (undefined8 *)(param_2 + 0x98);
  }
  else {
    puVar5 = puStackX_10;
    if (*(char *)(param_2 + 0x139) == '\0') {
      puStackX_10 = (undefined8 *)(param_2 + 0x78);
      *(undefined1 *)(param_2 + 0x139) = *(undefined1 *)(param_2 + 0x13c);
      *(undefined1 *)(param_2 + 0x13a) = *(undefined1 *)(param_2 + 0x13c);
      *(undefined1 *)(param_2 + 0x13b) = 0;
      puVar5 = (undefined8 *)(param_2 + 0xe8);
    }
  }
  *(undefined4 *)((longlong)puStackX_10 + 0xc) = 1;
  *(undefined4 *)(puStackX_10 + 1) = 1;
  *puStackX_10 = 0x7fffffffffffffff;
  uVar1 = *(undefined8 *)(param_2 + 0x48);
  *(undefined4 *)((longlong)puStackX_10 + 0x1c) = 0;
  *(undefined4 *)(puStackX_10 + 3) = 0;
  puStackX_10[2] = uVar1;
  if ((*(byte *)(param_2 + 0x13c) & 1) != 0) {
    *(undefined4 *)(puStackX_10 + 3) = 0x99;
  }
  if ((*(byte *)(param_2 + 0x13c) & 2) != 0) {
    *(uint *)(puStackX_10 + 3) = *(uint *)(puStackX_10 + 3) | 0x104;
  }
  func_0x000180746610(puVar5 + 4,0,0x20);
  iVar3 = FUN_180153264(*(undefined8 *)(param_2 + 0x50),puStackX_10,puVar5 + 4);
  if ((iVar3 != 0) && (iVar3 = WSAGetLastError(), iVar3 != 0x3e5)) {
    iVar3 = WSAGetLastError();
    if (iVar3 < 1) {
      uVar4 = WSAGetLastError();
    }
    else {
      uVar2 = WSAGetLastError();
      uVar4 = uVar2 | 0x80070000;
    }
    puVar5[9] = 0;
    puVar5[4] = (longlong)(int)uVar4;
    if (*(longlong *)(param_1 + 0x50) == 0) {
      puVar5[9] = puVar5;
    }
    else {
      puVar5[9] = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
      *(undefined8 **)(*(longlong *)(param_1 + 0x50) + 0x48) = puVar5;
    }
    *(undefined8 **)(param_1 + 0x50) = puVar5;
  }
  return;
}

