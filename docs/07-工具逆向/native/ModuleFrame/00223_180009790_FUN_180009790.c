
undefined1 * FUN_180009790(longlong param_1,undefined8 param_2,undefined1 *param_3)

{
  undefined4 uVar1;
  undefined1 *puVar2;
  undefined1 *puVar3;
  
  puVar3 = param_3;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar1 = *(undefined4 *)(param_1 + 0x18);
    *param_3 = 0xd;
    puVar3 = param_3 + 5;
    *(undefined4 *)(param_3 + 1) = uVar1;
  }
  puVar2 = puVar3;
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar1 = *(undefined4 *)(param_1 + 0x1c);
    *puVar3 = 0x15;
    puVar2 = puVar3 + 5;
    *(undefined4 *)(puVar3 + 1) = uVar1;
  }
  puVar3 = puVar2;
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar1 = *(undefined4 *)(param_1 + 0x20);
    *puVar2 = 0x1d;
    puVar3 = puVar2 + 5;
    *(undefined4 *)(puVar2 + 1) = uVar1;
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    puVar3 = (undefined1 *)FUN_1801a2420(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,puVar3);
    return puVar3;
  }
  return puVar3;
}

