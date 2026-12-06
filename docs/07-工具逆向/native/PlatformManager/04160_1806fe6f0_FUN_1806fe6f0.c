
void FUN_1806fe6f0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  
  if (*(longlong *)(param_1 + 0x10) == 0) {
    lVar1 = malloc(0x28);
  }
  else {
    lVar1 = FUN_1806f8e70(*(longlong *)(param_1 + 0x10),0x28,param_3,param_4,0xfffffffffffffffe);
  }
  if (lVar1 != 0) {
    *(longlong *)lVar1 = lVar1;
  }
  if ((longlong *)(lVar1 + 8) != (longlong *)0x0) {
    *(longlong *)(lVar1 + 8) = lVar1;
  }
  if ((longlong *)(lVar1 + 0x10) != (longlong *)0x0) {
    *(longlong *)(lVar1 + 0x10) = lVar1;
  }
  *(undefined2 *)(lVar1 + 0x18) = 0x101;
  return;
}

