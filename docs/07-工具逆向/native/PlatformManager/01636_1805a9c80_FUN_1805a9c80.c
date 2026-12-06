
void FUN_1805a9c80(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  undefined4 *puVar1;
  
  if (0xf < *(ulonglong *)(param_2 + 0x30)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x18));
  }
  *(undefined8 *)(param_2 + 0x30) = 0xf;
  *(undefined8 *)(param_2 + 0x28) = 0;
  *(undefined1 *)(param_2 + 0x18) = 0;
  puVar1 = (undefined4 *)(param_2 + 0x10);
  if (puVar1 != (undefined4 *)0x0) {
    *(undefined8 *)(param_2 + 0x30) = 0xf;
    *(undefined8 *)(param_2 + 0x28) = 0;
    *(undefined1 *)(param_2 + 0x18) = 0;
    if (param_3 != puVar1) {
      *puVar1 = *param_3;
      *(undefined4 *)(param_2 + 0x14) = param_3[1];
      if ((undefined4 *)(param_2 + 0x18) != param_3 + 2) {
        FUN_180577f30();
      }
    }
  }
  return;
}

