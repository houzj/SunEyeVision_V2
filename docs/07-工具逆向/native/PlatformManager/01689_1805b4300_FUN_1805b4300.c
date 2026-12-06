
void FUN_1805b4300(undefined8 param_1,undefined4 *param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_1805b4330();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined4 *)(lVar1 + 0x1c) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x1c) = *param_2;
  }
  return;
}

