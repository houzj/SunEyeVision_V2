
void FUN_1805bf9e0(undefined8 param_1,undefined8 *param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_1805bf520();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined8 *)(lVar1 + 0x1c) != (undefined8 *)0x0) {
    *(undefined8 *)(lVar1 + 0x1c) = *param_2;
  }
  return;
}

