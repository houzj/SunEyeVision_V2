
longlong FUN_18002db20(longlong param_1,longlong param_2)

{
  *(undefined2 *)(param_1 + 8) = *(undefined2 *)(param_2 + 8);
  FUN_180030f00(param_1 + 0x10,param_2 + 0x10);
  *(undefined8 *)(param_1 + 0x28) = *(undefined8 *)(param_2 + 0x28);
  *(undefined8 *)(param_1 + 0x30) = *(undefined8 *)(param_2 + 0x30);
  FUN_180032250(param_1 + 0x38,param_2 + 0x38);
  *(undefined2 *)(param_1 + 0x50) = *(undefined2 *)(param_2 + 0x50);
  FUN_180031dc0(param_1 + 0x58,param_2 + 0x58);
  FUN_180032d30(param_1 + 0x70,param_2 + 0x70);
  FUN_180032d30(param_1 + 0x88,param_2 + 0x88);
  return param_1;
}

