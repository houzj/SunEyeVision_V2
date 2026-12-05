
void FUN_1800a8f50(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  undefined4 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  if (0xf < *(ulonglong *)(param_2 + 0x30)) {
    operator_delete(*(void **)(param_2 + 0x18));
  }
  *(undefined8 *)(param_2 + 0x30) = 0xf;
  *(undefined8 *)(param_2 + 0x28) = 0;
  *(undefined1 *)(param_2 + 0x18) = 0;
  puVar1 = (undefined4 *)(param_2 + 0x10);
  if (puVar1 != (undefined4 *)0x0) {
    *puVar1 = *param_3;
    *(undefined4 *)(param_2 + 0x14) = param_3[1];
    *(undefined8 *)(param_2 + 0x30) = 0xf;
    *(undefined8 *)(param_2 + 0x28) = 0;
    *(undefined1 *)(param_2 + 0x18) = 0;
    FUN_180006470((undefined1 *)(param_2 + 0x18),param_3 + 2,0,0xffffffffffffffff,uVar2,puVar1);
  }
  return;
}

