
longlong FUN_18002da80(longlong param_1,longlong param_2)

{
  *(undefined2 *)(param_1 + 8) = *(undefined2 *)(param_2 + 8);
  FUN_180030f00(param_1 + 0x10,param_2 + 0x10);
  *(undefined8 *)(param_1 + 0x28) = *(undefined8 *)(param_2 + 0x28);
  *(undefined8 *)(param_1 + 0x30) = *(undefined8 *)(param_2 + 0x30);
  FUN_180032250(param_1 + 0x38,param_2 + 0x38);
  *(undefined2 *)(param_1 + 0x50) = *(undefined2 *)(param_2 + 0x50);
  *(undefined2 *)(param_1 + 0x52) = *(undefined2 *)(param_2 + 0x52);
  *(undefined2 *)(param_1 + 0x54) = *(undefined2 *)(param_2 + 0x54);
  *(undefined2 *)(param_1 + 0x56) = *(undefined2 *)(param_2 + 0x56);
  *(undefined2 *)(param_1 + 0x58) = *(undefined2 *)(param_2 + 0x58);
  *(undefined2 *)(param_1 + 0x5a) = *(undefined2 *)(param_2 + 0x5a);
  *(undefined2 *)(param_1 + 0x5c) = *(undefined2 *)(param_2 + 0x5c);
  *(undefined2 *)(param_1 + 0x5e) = *(undefined2 *)(param_2 + 0x5e);
  *(undefined2 *)(param_1 + 0x60) = *(undefined2 *)(param_2 + 0x60);
  return param_1;
}

