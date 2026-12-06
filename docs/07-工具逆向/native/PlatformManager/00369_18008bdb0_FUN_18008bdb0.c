
void FUN_18008bdb0(undefined4 *param_1,longlong param_2)

{
  *(short *)(param_2 + 0x2a) = (short)param_1[0xb];
  *(undefined4 *)(param_2 + 0x20) = param_1[10];
  *(undefined4 *)(param_2 + 0x10) = param_1[0xd];
  *(undefined2 *)(param_2 + 1) = *(undefined2 *)(param_1 + 9);
  *(undefined1 *)(param_2 + 3) = *(undefined1 *)((longlong)param_1 + 0x26);
  *(undefined4 *)(param_2 + 4) = *param_1;
  *(undefined4 *)(param_2 + 0x14) = param_1[0xe];
  *(undefined2 *)(param_2 + 0x28) = 0;
  *(undefined4 *)(param_2 + 0x1c) = param_1[0xf];
  *(undefined4 *)(param_2 + 0xc) = param_1[0xc];
  *(undefined4 *)(param_2 + 0x24) = 0;
  *(undefined4 *)(param_2 + 8) = param_1[0x11];
  *(undefined4 *)(param_2 + 0x18) = param_1[0x10];
  return;
}

