
void FUN_18011c730(undefined8 param_1,undefined4 *param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_180073400();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined4 *)(lVar1 + 0x1c) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x1c) = *param_2;
    *(undefined4 *)(lVar1 + 0x20) = param_2[1];
    *(undefined1 *)(lVar1 + 0x24) = *(undefined1 *)(param_2 + 2);
  }
  return;
}

