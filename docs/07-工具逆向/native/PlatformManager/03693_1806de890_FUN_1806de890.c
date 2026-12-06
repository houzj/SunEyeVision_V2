
void FUN_1806de890(void)

{
  longlong lVar1;
  
  lVar1 = func_0x000180745d1e(0x48);
  if (lVar1 == 0) {
    lVar1 = __Xbad_alloc_std__YAXXZ();
  }
  *(longlong *)lVar1 = lVar1;
  if ((longlong *)(lVar1 + 8) != (longlong *)0x0) {
    *(longlong *)(lVar1 + 8) = lVar1;
  }
  if ((longlong *)(lVar1 + 0x10) != (longlong *)0x0) {
    *(longlong *)(lVar1 + 0x10) = lVar1;
  }
  *(undefined2 *)(lVar1 + 0x18) = 0x101;
  return;
}

