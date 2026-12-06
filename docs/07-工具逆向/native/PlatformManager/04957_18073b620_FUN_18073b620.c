
undefined8 FUN_18073b620(longlong param_1)

{
  longlong lVar1;
  int iVar2;
  longlong lVar3;
  
  iVar2 = func_0x00018073b790();
  if (iVar2 != 0) {
    return 0xfffffffe;
  }
  lVar3 = *(longlong *)(param_1 + 0x28);
  *(undefined8 *)(lVar3 + 0x34) = 0;
  *(undefined4 *)(lVar3 + 0x3c) = 0;
  lVar3 = param_1;
  iVar2 = func_0x00018073b790();
  if (iVar2 != 0) {
    return 0xfffffffe;
  }
  lVar1 = *(longlong *)(param_1 + 0x28);
  *(undefined4 *)(lVar1 + 0x24) = 0;
  *(undefined4 *)(lVar3 + 0x1c) = 0;
  *(undefined4 *)(lVar3 + 0xc) = 0;
  *(undefined8 *)(lVar3 + 0x20) = 0;
  if (*(uint *)(lVar1 + 0x10) != 0) {
    *(uint *)(lVar3 + 0x4c) = *(uint *)(lVar1 + 0x10) & 1;
  }
  lVar3 = lVar1 + 0x550;
  *(undefined8 *)(lVar1 + 8) = 0x3f34;
  *(undefined4 *)(lVar1 + 0x14) = 0;
  *(longlong *)(lVar1 + 0x88) = lVar3;
  *(longlong *)(lVar1 + 0x68) = lVar3;
  *(longlong *)(lVar1 + 0x60) = lVar3;
  *(undefined4 *)(lVar1 + 0x1c) = 0x8000;
  *(undefined8 *)(lVar1 + 0x28) = 0;
  *(undefined8 *)(lVar1 + 0x48) = 0;
  *(undefined4 *)(lVar1 + 0x1be0) = 1;
  *(undefined4 *)(lVar1 + 0x1be4) = 0xffffffff;
  return 0;
}

