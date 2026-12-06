
undefined8 FUN_180184580(undefined4 *param_1)

{
  switch(*param_1) {
  default:
    return 0;
  case 1:
  case 4:
  case 6:
    return *(undefined8 *)(*(longlong *)(param_1 + 2) + 0x10);
  case 2:
    return *(undefined8 *)(*(longlong *)(param_1 + 2) + 0x30);
  case 3:
  case 7:
    return *(undefined8 *)(*(longlong *)(*(longlong *)(param_1 + 2) + 0x10) + 0x10);
  case 5:
    return *(undefined8 *)(*(longlong *)(*(longlong *)(param_1 + 2) + 0x18) + 0x10);
  case 8:
    return *(undefined8 *)(param_1 + 2);
  }
}

