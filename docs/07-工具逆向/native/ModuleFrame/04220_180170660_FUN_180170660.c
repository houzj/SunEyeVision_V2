
void FUN_180170660(undefined8 param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_18018ca90();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined8 *)(lVar2 + 0x20) != (undefined8 *)0x0) {
    uVar1 = param_2[1];
    *(undefined8 *)(lVar2 + 0x20) = *param_2;
    *(undefined8 *)(lVar2 + 0x28) = uVar1;
    *(undefined8 *)(lVar2 + 0x30) = param_2[2];
  }
  return;
}

